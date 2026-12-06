"""The post-release binding check for a release family: fails when, once the release is out, a package it publishes and
another Compze package the public feeds serve would fail at runtime against each other, as a TypeLoadException,
MissingMethodException or MemberAccessException.

Usage: python3 binding_check.py <folder of the release's packages> <a checkout of mlidbom/Compze> <record to write>

Compze's tool does the checking: .github/scripts/PostReleaseBindingCheck, whose README says what it checks and what to do
when it fails. It checks the release's packages together with the newest published version of every other Compze package
that isn't retired: the newest that nuget.org or the shared feed serves, of each package id that nuget.org lists for the
package owner. A family of this repository is used by Compze's packages, DbPool's and the other families', none of which
release with it. Without this check, a release that removes or changes what one of them uses breaks consumers that upgrade
it.

A retired id is one that nuget.org no longer lists, or whose newest version on nuget.org is marked deprecated: it is
discontinued, so it is left out of the check, and the ids left out as deprecated are reported.

A release checks what it changes: it fails only on breaks between a package it publishes and another package. The tool also
finds breaks between two published packages, which a release of another family neither causes nor fixes: those are reported
in a section of their own, and don't fail the release.

Once the check passes, it writes the record of the versions it checked, which publish.yml attaches to the release's GitHub
release: a JSON object whose `thisRelease` maps each package of the release to its version, and whose `published` maps each
other package it checked them beside to the version it checked. Compze's upgrade report, C-Get-CompzeUpgradeReport, reads it
to tell which of a consumer's packages the release checked beside its own, though they are no newest version any more.
"""
import dataclasses
import gzip
import json
import pathlib
import re
import subprocess
import sys
import tempfile
import urllib.error
import urllib.parse
import urllib.request
import zipfile

OWNER = "MagnusLidbom"
NUGET_ORG_SERVICE_INDEX = "https://api.nuget.org/v3/index.json"
FEEDS = ["https://api.nuget.org/v3-flatcontainer/", "https://nuget.deskmancer.com/flatcontainer/"]
TOOL = ".github/scripts/PostReleaseBindingCheck"


def read_json(url: str) -> dict:
    """nuget.org serves its registrations gzipped, whatever the request asks for."""
    with urllib.request.urlopen(url, timeout=60) as response:
        content = response.read()
        if response.headers.get("Content-Encoding") == "gzip":
            content = gzip.decompress(content)
        return json.loads(content)


def nuget_org_resource(resource_type: str) -> str:
    return next(it["@id"] for it in read_json(NUGET_ORG_SERVICE_INDEX)["resources"] if it["@type"].startswith(resource_type))


def compze_package_ids() -> set[str]:
    """The ids nuget.org lists for the owner that start with Compze.: an unlisted id is retired, and so not among them."""
    query = urllib.parse.urlencode({"q": f"owner:{OWNER}", "prerelease": "true", "semVerLevel": "2.0.0", "take": "1000"})
    return {it["id"] for it in read_json(f"{nuget_org_resource('SearchQueryService')}?{query}")["data"] if it["id"].startswith("Compze.")}


def is_deprecated_on_nuget_org(package_id: str, registrations: str) -> bool:
    """Whether nuget.org marks the package's newest version deprecated. A registration lists its versions oldest first, in
    pages, and holds a page's versions inline only when the page has few enough of them."""
    newest_page = read_json(f"{registrations}{package_id.lower()}/index.json")["items"][-1]
    versions = newest_page["items"] if "items" in newest_page else read_json(newest_page["@id"])["items"]
    return "deprecation" in versions[-1]["catalogEntry"]


def precedence(version: str) -> tuple:
    """SemVer 2 precedence: a release sorts after its prereleases, numeric identifiers numerically, before alphanumeric ones."""
    core, _, prerelease = version.split("+")[0].partition("-")
    numbers = tuple(int(it) for it in core.split("."))
    if not prerelease:
        return numbers, (1,)
    identifiers = tuple((0, int(it), "") if it.isdigit() else (1, 0, it) for it in prerelease.split("."))
    return numbers, (0, identifiers)


def newest_served(package_id: str) -> tuple[str, str] | None:
    """The newest version either feed serves, and the feed that serves it."""
    served: list[tuple[str, str]] = []
    for feed in FEEDS:
        try:
            served += [(version, feed) for version in read_json(f"{feed}{package_id.lower()}/index.json")["versions"]]
        except urllib.error.HTTPError as error:
            if error.code != 404:
                raise
    return max(served, key=lambda it: precedence(it[0])) if served else None


def id_and_version_of(nupkg: pathlib.Path) -> tuple[str, str]:
    with zipfile.ZipFile(nupkg) as archive:
        nuspec = archive.read(next(it for it in archive.namelist() if it.endswith(".nuspec") and "/" not in it)).decode("utf-8")
    return re.search(r"<id>([^<]+)</id>", nuspec)[1], re.search(r"<version>([^<]+)</version>", nuspec)[1]


@dataclasses.dataclass
class PackagePairBreaks:
    """The breaks the tool reports between two packages: the line naming the pair, as `<referencing package> against
    <referenced package>:`, each package with its version and its origin, and a line for each break."""
    pair: str
    involves_this_release: bool
    breaks: list[str] = dataclasses.field(default_factory=list)

    def __str__(self) -> str:
        return "\n".join([self.pair, *self.breaks])


# hack: reads the text the tool prints, its BindingFailureReport, at the commit of Compze that publish.yml pins: an opening
#   sentence, then for each pair of packages a line naming them, each as `<id> <version> (this release)` or `(published)`,
#   and a line for each break, indented by two spaces. A pin to a commit whose report reads otherwise fails the check here.
# todo:compze: once the tool fails only on breaks that involve a package of the release, and reports the others apart, this
#   script passes its exit code on again, and the parsing goes.
PAIR = re.compile(r"\S+ \S+ \((this release|published)\) against \S+ \S+ \((this release|published)\):")
OPENING_SENTENCE = "Post-release binding check:"


def breaks_in(report: str) -> list[PackagePairBreaks]:
    pairs: list[PackagePairBreaks] = []
    for line in report.splitlines():
        if not line or line.startswith(OPENING_SENTENCE):
            continue
        if pair := PAIR.fullmatch(line):
            pairs.append(PackagePairBreaks(line, "this release" in pair.groups()))
        elif line.startswith("  ") and pairs:
            pairs[-1].breaks.append(line)
        else:
            sys.exit(f"The binding check printed a line this script can't read: {line!r}. All it printed:\n{report}")
    return pairs


def check(this_release: list[pathlib.Path], published: list[str], compze: pathlib.Path) -> None:
    tool = str(compze / TOOL)
    subprocess.run(["dotnet", "build", tool, "--configuration", "Release", "--verbosity", "quiet"], check=True)
    result = subprocess.run(["dotnet", "run", "--project", tool, "--configuration", "Release", "--no-build", "--",
                             "--this-release", *map(str, this_release), "--published", *published],
                            stdout=subprocess.PIPE, text=True)
    if result.returncode == 0:
        print("They bind.")
        return
    pairs = breaks_in(result.stdout)
    if not pairs:
        sys.exit(f"The binding check failed, with exit code {result.returncode}, and reported no breaks. All it printed:\n{result.stdout}")
    between_published = [it for it in pairs if not it.involves_this_release]
    of_this_release = [it for it in pairs if it.involves_this_release]
    if between_published:
        print("\nBreaks between published packages, which this release neither causes nor fixes: reported, not failing it.\n")
        print("\n\n".join(map(str, between_published)))
    if of_this_release:
        print("\nBreaks of this release: once it is out, these packages would fail at runtime against each other.\n")
        print("\n\n".join(map(str, of_this_release)))
        sys.exit(1)
    print("\nNo break involves a package of this release.")


def write_record(record: pathlib.Path, this_release: dict[str, str], published: dict[str, str]) -> None:
    """The record of the versions the check checked, as the module's doc comment describes it."""
    record.write_text(json.dumps({"thisRelease": this_release, "published": published}, indent=2, sort_keys=True) + "\n", encoding="utf-8")


def main(release_folder: pathlib.Path, compze: pathlib.Path, record: pathlib.Path) -> None:
    this_release = sorted(release_folder.glob("*.nupkg"))
    if not this_release:
        sys.exit(f"{release_folder} holds no packages.")
    released_versions = dict(id_and_version_of(it) for it in this_release)
    registrations = nuget_org_resource("RegistrationsBaseUrl/3.6.0")
    listed = compze_package_ids() - released_versions.keys()
    deprecated = {it for it in listed if is_deprecated_on_nuget_org(it, registrations)}
    with tempfile.TemporaryDirectory() as download_folder:
        published: list[str] = []
        published_versions: dict[str, str] = {}
        for package_id in sorted(listed - deprecated):
            newest = newest_served(package_id)
            if newest is None:
                continue
            version, feed = newest
            nupkg = pathlib.Path(download_folder) / f"{package_id}.{version}.nupkg"
            urllib.request.urlretrieve(f"{feed}{package_id.lower()}/{version}/{package_id.lower()}.{version}.nupkg", nupkg)
            published.append(str(nupkg))
            published_versions[package_id] = version
        print(f"Checking {', '.join(sorted(released_versions))} against the newest published versions of {len(published)} other Compze packages.")
        if deprecated:
            print(f"Left out as retired, nuget.org marking the newest version of each deprecated: {', '.join(sorted(deprecated))}.")
        sys.stdout.flush()
        check(this_release, published, compze)
    write_record(record, released_versions, published_versions)


if __name__ == "__main__":
    if len(sys.argv) != 4:
        sys.exit(__doc__)
    main(pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2]), pathlib.Path(sys.argv[3]))

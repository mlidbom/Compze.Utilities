"""The post-release binding check for a release family: fails when, once the release is out, the Compze packages the public
feeds serve would fail at runtime against each other, as a TypeLoadException, MissingMethodException or MemberAccessException.

Usage: python3 binding_check.py <folder of the release's packages> <a checkout of mlidbom/Compze>

Compze's tool does the checking: .github/scripts/PostReleaseBindingCheck, whose README says what it checks and what to do
when it fails. It checks the release's packages together with the newest published version of every other Compze package:
the newest that nuget.org or the shared feed serves, of each package id that nuget.org lists for the package owner. A family
of this repository is used by Compze's packages, DbPool's and the other families', none of which release with it. Without
this check, a release that removes or changes what one of them uses breaks consumers that upgrade it.
"""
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


def read_json(url: str) -> dict:
    with urllib.request.urlopen(url, timeout=60) as response:
        return json.load(response)


def compze_package_ids() -> set[str]:
    """The ids nuget.org lists for the owner that start with Compze.: a retired id is unlisted, and so not among them."""
    search = next(it["@id"] for it in read_json(NUGET_ORG_SERVICE_INDEX)["resources"] if it["@type"].startswith("SearchQueryService"))
    query = urllib.parse.urlencode({"q": f"owner:{OWNER}", "prerelease": "true", "semVerLevel": "2.0.0", "take": "1000"})
    return {it["id"] for it in read_json(f"{search}?{query}")["data"] if it["id"].startswith("Compze.")}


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


def id_of(nupkg: pathlib.Path) -> str:
    with zipfile.ZipFile(nupkg) as archive:
        nuspec = archive.read(next(it for it in archive.namelist() if it.endswith(".nuspec") and "/" not in it)).decode("utf-8")
    return re.search(r"<id>([^<]+)</id>", nuspec)[1]


def main(release_folder: pathlib.Path, compze: pathlib.Path) -> None:
    this_release = sorted(release_folder.glob("*.nupkg"))
    if not this_release:
        sys.exit(f"{release_folder} holds no packages.")
    released_ids = {id_of(it) for it in this_release}
    with tempfile.TemporaryDirectory() as download_folder:
        published: list[str] = []
        for package_id in sorted(compze_package_ids() - released_ids):
            newest = newest_served(package_id)
            if newest is None:
                continue
            version, feed = newest
            nupkg = pathlib.Path(download_folder) / f"{package_id}.{version}.nupkg"
            urllib.request.urlretrieve(f"{feed}{package_id.lower()}/{version}/{package_id.lower()}.{version}.nupkg", nupkg)
            published.append(str(nupkg))
        print(f"Checking {', '.join(sorted(released_ids))} against the newest published versions of {len(published)} other Compze packages.", flush=True)
        result = subprocess.run(["dotnet", "run", "--project", str(compze / ".github/scripts/PostReleaseBindingCheck"),
                                 "--configuration", "Release", "--verbosity", "quiet", "--",
                                 "--this-release", *map(str, this_release), "--published", *published])
    sys.exit(result.returncode)


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    main(pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2]))

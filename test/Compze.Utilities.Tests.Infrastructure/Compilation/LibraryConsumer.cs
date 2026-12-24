using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Compze.Utilities.Tests.Infrastructure.Compilation;

/// <summary>
/// A consumer of a library: compiles code that uses it the way a consuming project does, with nullable reference types enabled,<br/>
/// against the library's assembly under specification and the .NET libraries this process runs on.
/// </summary>
/// <remarks>
/// A library's signatures decide which of a consumer's calls compile, and which compile without warnings. A signature that decides<br/>
/// wrongly shows only in the consumer's build: the specifications of what the library does at run time can't see it.<br/>
/// Compiling consumer code here is how a specification observes it.
/// </remarks>
public sealed class LibraryConsumer
{
   readonly string _usingDirectives;
   readonly Lazy<IReadOnlyList<MetadataReference>> _references;

   /// <param name="library">The library's assembly.</param>
   /// <param name="usingDirectives">What the consumer's file imports of the library, such as <c>using Compze.Must;</c>.</param>
   public LibraryConsumer(Assembly library, string usingDirectives)
   {
      _usingDirectives = usingDirectives;
      _references = new Lazy<IReadOnlyList<MetadataReference>>(() => ReferencesToTheDotNetLibrariesAnd(library));
   }

   /// <summary>
   /// Compiles <paramref name="statements"/> as the body of a method that takes <paramref name="parameters"/>, such as<br/>
   /// <c>string? subject</c>. A parameter, unlike a local, starts out as possibly null whenever its type says so.
   /// </summary>
   public ConsumerCode Compiling(string parameters, string statements)
   {
      var source = $$"""
                     using System;
                     using System.Collections.Generic;
                     using System.Collections.ObjectModel;
                     {{_usingDirectives}}

                     static class Consumer
                     {
                        static void Consuming({{parameters}})
                        {
                           {{statements}}
                        }
                     }
                     """;

      var compilation = CSharpCompilation.Create(assemblyName: "Consumer",
                                                 [CSharpSyntaxTree.ParseText(source, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Latest))],
                                                 _references.Value,
                                                 new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

      return new ConsumerCode([..compilation.GetDiagnostics().Where(it => it.Severity >= DiagnosticSeverity.Warning)]);
   }

   /// <summary>The library, the assemblies it references, and the managed assemblies the runtime trusts from its own directory.</summary>
   static IReadOnlyList<MetadataReference> ReferencesToTheDotNetLibrariesAnd(Assembly library)
   {
      var runtimeDirectory = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
      var dotNetLibraries = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
                                                                                      .Where(path => string.Equals(Path.GetDirectoryName(path), runtimeDirectory, StringComparison.OrdinalIgnoreCase));
      var libraryAndTheAssembliesItReferences = library.GetReferencedAssemblies()
                                                       .Select(Assembly.Load)
                                                       .Append(library)
                                                       .Select(it => it.Location);

      return [..dotNetLibraries.Concat(libraryAndTheAssembliesItReferences)
                               .Distinct(StringComparer.OrdinalIgnoreCase)
                               .Select(path => MetadataReference.CreateFromFile(path))];
   }
}

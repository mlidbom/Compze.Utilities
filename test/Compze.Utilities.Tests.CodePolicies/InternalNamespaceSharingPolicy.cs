using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using Compze.Must;
using Compze.Utilities.Tests.CodePolicies.Infrastructure;
using Compze.xUnitBDD;

namespace Compze.Utilities.Tests.CodePolicies;

///<summary>Enforces the part of the airule <c>Fproj - Compze - Shared/highlight-public-vs-internal-parts-of-projects</c> that<br/>
/// Compze.CodePolicies.Analyzers can't: an <c>_internal</c> namespace holds only types that another <em>library</em> uses, through<br/>
/// <see cref="InternalsVisibleToAttribute"/>. A type that no other library uses belongs in a <c>_private</c> namespace.</summary>
///<remarks>An analyzer sees one project at a time, and this takes all of them. The analyzers enforce the rest of the airule in every<br/>
/// project of this repository, among it the converse: a type that another assembly uses can't be in a <c>_private</c> namespace.</remarks>
public static class InternalNamespaceSharingPolicy
{
   ///<remarks>Test projects, those that test internals among them, aren't counted as users. That a specification uses a type says nothing of<br/>
   /// whether shipped code depends on it: counting it would let a type be in <c>_internal</c> on the strength of a test alone.</remarks>
   [XF] public static void Every_type_in_an__internal_namespace_is_referenced_by_another_library()
   {
      AssemblyLoader.EnsureTheAssembliesOfThisRepositoryAreLoaded();

      var foreignReferencedTypes = AppDomain.CurrentDomain.AllLibraryAssembliesOfThisRepository()
                                  .SelectMany(ForeignCompzeTypeReferencesOf)
                                  .ToHashSet();

      var violations = AppDomain.CurrentDomain.AllLibraryTypesOfThisRepository()
                      .Where(type => type is { IsNested: false }
                                  && !type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)
                                  && type.Namespace?.Split('.').Contains("_internal") == true
                                  && !foreignReferencedTypes.Contains((type.Assembly.GetName().Name!, type.Namespace!, type.Name)))
                      .Select(type => type.FullName!)
                      .Order(StringComparer.Ordinal)
                      .ToList();

      violations.Must().SequenceEqual(Array.Empty<string>());
   }

   ///<summary>Every type this assembly's compiled metadata references that a different Compze assembly declares: the declaring<br/>
   /// assembly, the namespace, and the type name — nested types resolved to their outermost declaring type, which is what the<br/>
   /// namespace sections classify.</summary>
   static IEnumerable<(string DeclaringAssembly, string Namespace, string Name)> ForeignCompzeTypeReferencesOf(Assembly assembly)
   {
      using var peReader = new PEReader(File.OpenRead(assembly.Location));
      var metadata = peReader.GetMetadataReader();
      foreach(var handle in metadata.TypeReferences)
      {
         var typeReference = metadata.GetTypeReference(handle);
         while(typeReference.ResolutionScope.Kind == HandleKind.TypeReference) // a nested type's namespace lives on its outermost declaring type
            typeReference = metadata.GetTypeReference((TypeReferenceHandle)typeReference.ResolutionScope);
         if(typeReference.ResolutionScope.Kind != HandleKind.AssemblyReference) continue;

         var declaringAssembly = metadata.GetString(metadata.GetAssemblyReference((AssemblyReferenceHandle)typeReference.ResolutionScope).Name);
         if(!declaringAssembly.StartsWith("Compze", StringComparison.Ordinal)) continue;

         yield return (declaringAssembly, metadata.GetString(typeReference.Namespace), metadata.GetString(typeReference.Name));
      }
   }
}

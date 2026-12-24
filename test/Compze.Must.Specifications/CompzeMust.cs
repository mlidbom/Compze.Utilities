using Compze.Utilities.Tests.Infrastructure.Compilation;

namespace Compze.Must.Specifications;

static class CompzeMust
{
   /// <summary>A consumer of Compze.Must, whose signatures decide which assertions compile without warnings.</summary>
   public static readonly LibraryConsumer Consumer = new(typeof(MustExtensions).Assembly, "using Compze.Must;");
}

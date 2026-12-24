using Compze.Utilities.Tests.Infrastructure.Compilation;

namespace Compze.Internals.Contracts.Specifications;

static class CompzeInternalsContracts
{
   /// <summary>A consumer of Compze.Internals.Contracts, whose signatures decide which assertions compile.</summary>
   public static readonly LibraryConsumer Consumer = new(typeof(Contract).Assembly,
                                                         """
                                                         using Compze.Internals.Contracts;
                                                         using static Compze.Internals.Contracts.Contract;
                                                         """);
}

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

/// <summary>
/// The <see cref="ExecutionContext"/> of the code that creates it, as a timer, a thread or a pooled database connection keeps it<br/>
/// from the code that started it. Created in a class of facts, it leads to xUnit's context of the fact that ran then.
/// </summary>
sealed class CapturedExecutionContext
{
   readonly ExecutionContext _context = ExecutionContext.Capture() ?? throw new InvalidOperationException("The flow of the execution context is suppressed.");

   /// <summary>Runs <paramref name="action"/> in the context, as a timer runs its callback.</summary>
   public void Run(Action action) => ExecutionContext.Run(_context, _ => action(), state: null);
}

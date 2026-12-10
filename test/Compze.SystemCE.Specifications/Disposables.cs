namespace Compze.SystemCE.Specifications;

public class Disposables
{
   readonly List<string> _whatHappened = [];

   public class A_Disposable : Disposables
   {
      [XF] public void runs_its_action_when_disposed()
      {
         new Disposable(() => _whatHappened.Add("disposed")).Dispose();
         _whatHappened.Must().SequenceEqual(["disposed"]);
      }

      [XF] public void runs_its_action_only_once_when_disposed_again()
      {
         var disposable = new Disposable(() => _whatHappened.Add("disposed"));
         disposable.Dispose();
         disposable.Dispose();
         _whatHappened.Must().SequenceEqual(["disposed"]);
      }

      [XF] public void runs_nothing_before_it_is_disposed()
      {
         using var disposable = new Disposable(() => _whatHappened.Add("disposed"));
         _whatHappened.Must().SequenceEqual([]);
      }
   }

   public class A_ScopedChange : Disposables
   {
      [XF] public void makes_its_change_on_entering_and_undoes_it_on_disposal()
      {
         using(ScopedChange.Enter(onEnter: () => _whatHappened.Add("entered"), onDispose: () => _whatHappened.Add("undone")))
         {
            _whatHappened.Add("inside");
         }

         _whatHappened.Must().SequenceEqual(["entered", "inside", "undone"]);
      }
   }
}

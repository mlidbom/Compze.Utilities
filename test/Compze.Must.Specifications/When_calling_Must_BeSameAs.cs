namespace Compze.Must.Specifications;

public class When_calling_Must_BeSameAs : UniversalTestBase
{
   public class with_two_different_objects_with_the_same_value : When_calling_Must_BeSameAs
   {
      [XF] public void it_throws() =>
         Invoking(() => new Version(1, 2).Must().ReferenceEqual(new Version(1, 2)))
           .Must()
           .Throw<AssertionFailedException>();
   }

   public class with_two_references_to_the_same_object : When_calling_Must_BeSameAs
   {
      readonly Version _actual = new(1, 2);

      [XF] public void it_does_not_throw() => _actual
                                                   .Must()
                                                   .ReferenceEqual(_actual);
   }
}

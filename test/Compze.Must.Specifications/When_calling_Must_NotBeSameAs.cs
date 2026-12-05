namespace Compze.Must.Specifications;

public class When_calling_Must_NotBeSameAs : UniversalTestBase
{
   public class with_two_different_objects_with_the_same_value : When_calling_Must_NotBeSameAs
   {
      [XF] public void it_does_not_throw() => new Version(1, 2).Must().NotReferenceEqual(new Version(1, 2));
   }

   public class with_two_references_to_the_same_object : When_calling_Must_NotBeSameAs
   {
      readonly Version _actual = new(1, 2);

      [XF] public void it_throws() => Invoking(() => _actual.Must().NotReferenceEqual(_actual))
                                     .Must()
                                     .Throw<AssertionFailedException>();
   }
}

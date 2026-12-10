using Compze.SystemCE.CollectionsCE.GenericCE;


// ReSharper disable PreferConcreteValueOverDefault

namespace Compze.SystemCE.Specifications.CollectionsCE.GenericCE;

public static class DictionaryExtensionsGetOrAddWhenKey
{
   const int ExistingValue = 1;
   const int InsertedValue = 2;
   static readonly Func<int> Constructor = () => InsertedValue;
   const string Key = "key";
   const int ResultOfDefaultConstructor = new();


   public class DictionaryExtensions_GetOrAdd_When_Key_Is_Not_Present
   {
      [XF]
      public void ShouldReturnResulOfConstructor()
      {
         var empty = new Dictionary<string, int>();
         empty.GetOrAdd(Key, Constructor).Must().Be(InsertedValue);
      }

      [XF]
      public void ShouldAddResultOfConstructor()
      {
         var empty = new Dictionary<string, int>();
         empty.GetOrAdd(Key, Constructor);

         empty[Key].Must().Be(InsertedValue);
      }
   }


   public class DictionaryExtensions_GetOrAdd_When_Key_Is_Present
   {
      [XF]
      public void ShouldReturnExistingValue()
      {
         var empty = new Dictionary<string, int> { { Key, ExistingValue } };

         empty.GetOrAdd(Key, Constructor).Must().Be(ExistingValue);
      }

      [XF]
      public void ShouldLeaveValue()
      {
         var empty = new Dictionary<string, int> { { Key, ExistingValue } };
         empty.GetOrAdd(Key, Constructor);

         empty[Key].Must().Be(ExistingValue);
      }
   }



   public class DictionaryExtensions_GetOrAddNewValue_When_Key_Is_Not_Present
   {
      [XF]
      public void ShouldReturnResulOfConstructor()
      {
         var empty = new Dictionary<string, int>();
         empty.GetOrAddNewValue(Key).Must().Be(ResultOfDefaultConstructor);
      }

      [XF]
      public void ShouldAddResultOfConstructor()
      {
         var empty = new Dictionary<string, int>();
         empty.GetOrAddNewValue(Key);

         empty[Key].Must().Be(ResultOfDefaultConstructor);
      }
   }


   public class DictionaryExtensions_GetOrAddNewValue_When_Key_Is_Present
   {
      [XF]
      public void ShouldReturnExistingValue()
      {
         var empty = new Dictionary<string, int> { { Key, ExistingValue } };

         empty.GetOrAddNewValue(Key).Must().Be(ExistingValue);
      }

      [XF]
      public void ShouldLeaveValue()
      {
         var empty = new Dictionary<string, int> { { Key, ExistingValue } };
         empty.GetOrAddNewValue(Key);

         empty[Key].Must().Be(ExistingValue);
      }
   }
}

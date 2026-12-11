namespace Compze.Must.Specifications;

/// <summary>
/// A value that reads differently each time it is read, as one whose getter makes a new value each time does: each read of<br/>
/// <see cref="Reading"/> gives the next number, and <see cref="TimesRead"/> counts them. Serializing it reads <see cref="Reading"/>,<br/>
/// so each serialization of it gives other JSON.
/// </summary>
sealed class ValueThatReadsDifferentlyEachTime
{
   readonly int _firstReading;

   public ValueThatReadsDifferentlyEachTime(int firstReading) => _firstReading = firstReading;

   public int Reading => _firstReading + TimesRead++;

   public int TimesRead { get; private set; }
}

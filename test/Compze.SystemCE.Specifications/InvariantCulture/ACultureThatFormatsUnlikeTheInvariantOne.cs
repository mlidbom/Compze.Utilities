using System.Globalization;

namespace Compze.SystemCE.Specifications.InvariantCulture;

///<summary>A current culture whose formats differ from the <see cref="CultureInfo.InvariantCulture">invariant culture</see>'s where real<br/>
/// cultures' most often do, so that a call that formats or reads by the current culture, where it should by the invariant one, fails.<br/>
/// Made from the invariant culture, so that it is the same on every machine, whatever culture data its .NET has.</summary>
static class ACultureThatFormatsUnlikeTheInvariantOne
{
   ///<summary>The minus sign, U+2212, which Swedish and others write where the invariant culture writes the ASCII hyphen-minus.<br/>
   /// .NET reads the hyphen-minus too where a culture's minus sign is this one, so text with the hyphen-minus reads the same by either culture:<br/>
   /// it is text with this minus sign that only the current culture reads.</summary>
   internal const string MinusSign = "−";

   ///<summary>The 10th of December 2026 at 14:30: <c>12/10/2026 14:30:00</c> in the invariant culture, month first,<br/>
   /// and <c>10/12/2026 14:30:00</c> in <see cref="InACultureThatFormatsUnlikeTheInvariantOne{TResult}"/>, day first.</summary>
   internal static readonly DateTime TheTenthOfDecember = new(2026, 12, 10, 14, 30, 0, DateTimeKind.Unspecified);

   ///<summary>The months' abbreviations in German, as a <see cref="DateTimeFormatInfo"/> takes them: thirteen, the last empty, for the calendars that have<br/>
   /// a thirteenth month. Set as the genitive ones too, which a date's parse reads as well: the invariant culture's English ones otherwise.</summary>
   static readonly string[] GermanAbbreviationsOfTheMonths = ["Jan", "Feb", "Mär", "Apr", "Mai", "Jun", "Jul", "Aug", "Sep", "Okt", "Nov", "Dez", ""];

   ///<summary>The result of <paramref name="operation"/>, run with a current culture that writes a decimal comma, as Swedish does,<br/>
   /// <see cref="MinusSign"/> for the minus sign, a space between each three digits, the day before the month, as British English does,<br/>
   /// the months' abbreviations in German, such as Dez for December, and fm and em for AM and PM, as Swedish does.</summary>
   internal static TResult InACultureThatFormatsUnlikeTheInvariantOne<TResult>(Func<TResult> operation)
   {
      var originalCulture = CultureInfo.CurrentCulture;
      CultureInfo.CurrentCulture = Culture();
      try
      {
         return operation();
      }
      finally
      {
         CultureInfo.CurrentCulture = originalCulture;
      }

      static CultureInfo Culture()
      {
         var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
         culture.NumberFormat.NumberDecimalSeparator = ",";
         culture.NumberFormat.NumberGroupSeparator = " ";
         culture.NumberFormat.NegativeSign = MinusSign;
         culture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
         culture.DateTimeFormat.AbbreviatedMonthNames = GermanAbbreviationsOfTheMonths;
         culture.DateTimeFormat.AbbreviatedMonthGenitiveNames = GermanAbbreviationsOfTheMonths;
         culture.DateTimeFormat.AMDesignator = "fm";
         culture.DateTimeFormat.PMDesignator = "em";
         return culture;
      }
   }
}

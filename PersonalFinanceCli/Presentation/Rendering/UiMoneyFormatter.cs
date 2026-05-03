namespace PersonalFinanceCli.Presentation.Rendering;

using System.Globalization;

public static class UiMoneyFormatter
{
    public static string FormatMoneyShort(decimal amount)
    {
        if (amount == Math.Truncate(amount))
        {
            return amount.ToString("F0", CultureInfo.InvariantCulture);
        }

        return amount.ToString("F2", CultureInfo.InvariantCulture);
    }
}

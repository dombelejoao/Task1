namespace PersonalFinanceCli.Domain.ValueObjects;

using System.Globalization;

public readonly record struct Money(decimal Amount, Currency Currency)
{
    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{Amount:F2} {Currency}");
    }
}

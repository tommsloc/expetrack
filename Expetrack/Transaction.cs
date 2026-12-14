using CsvHelper;

[CsvRecord]
public partial class Transaction
{
    [CsvColumn("Data waluty")]
    public DateOnly CurrencyDate { get; set; }

    [CsvColumn("Kwota")]
    public decimal Amount { get; set; }

    [CsvColumn("Waluta")]
    public required string Currency { get; set; }

    [CsvColumn("Typ transakcji")]
    public required string TransactionType { get; set; }
}
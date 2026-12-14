using CsvHelper;
using System.Globalization;
using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var csvPath = Path.Combine(
    AppContext.BaseDirectory,
    "transactions.csv");

var options = new CsvReaderOptions
{
    Encoding = Encoding.GetEncoding(1250),
    FormatProvider = CultureInfo.InvariantCulture
};

using var stream = File.OpenRead(csvPath);

using var reader = CsvReader.Create(
    new StreamReader(stream, Encoding.GetEncoding(1250)),
    options);

var transactions = reader.GetRecords<Transaction>().ToList();

Console.WriteLine($"Wczytano {transactions.Count} transakcji.");



 void showTransactions()
{
    Console.WriteLine($"Data waluty\tKwota\t\tWaluta\tTyp transakcji");
    foreach (var transaction in transactions)
    {
    
    Console.WriteLine($"{transaction.CurrencyDate}\t{transaction.Amount}\t{transaction.Currency}\t{transaction.TransactionType}");
    
    }
}
void showWplaty()
{
    decimal sumaWplat=0;
    foreach(var transaction in transactions)
    {
        if (transaction.Amount > 0)
        {
            sumaWplat+=transaction.Amount;
        }
    }
    Console.WriteLine($"Przyszło: {sumaWplat} zł");
}
void showWyplaty()
{
    decimal sumaWyplat=0;
    foreach(var transaction in transactions)
    {
        if (transaction.Amount < 0)
        {
            sumaWyplat+=transaction.Amount;
        }
    }
    Console.WriteLine($"Poszło: {sumaWyplat} zł");
}
decimal currentAmount()
{
    decimal currentAccountValue=0;
    foreach(var transaction in transactions)
    {
        currentAccountValue+= transaction.Amount;

    }
    return currentAccountValue;
}
showWplaty();
showWyplaty();
Console.WriteLine($"Bilans:{currentAmount()}");

void showFiveSpendings()
{
    var wydatki = transactions
    .Where(t => t.Amount <0)
    .OrderBy(t=>t.Amount)
    .Take(5)
    .ToList();

Console.WriteLine("Top 5 wydatków:");

foreach(var transactions in wydatki)
    {
        
        Console.WriteLine(transactions.Amount);
    }
}

showFiveSpendings();

void showGroupedSpendings()
{
    var wydatki = transactions
    .Where(t => t.Amount <0)
    .OrderBy(t=>t.Amount)
    .GroupBy(t=> t.TransactionType)
    .Select(g => new 
    {
      Typ = g.Key,
      Suma = g.Sum(t=>t.Amount)  
    })
    .ToList();

    Console.WriteLine("Pogrupowane Wydatki:");

foreach (var wydatek in wydatki)
{
    Console.WriteLine($"{wydatek.Typ}: {wydatek.Suma:N2} zł");
}
}
showGroupedSpendings();

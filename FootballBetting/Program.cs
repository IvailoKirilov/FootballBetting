internal static class Program
{
    private static void Main(string[] args)
    {
        using var dbContext = new AppDbContextFactory().CreateDbContext(args);

        Console.WriteLine("EF Core SQL Server DbContext is initialized.");
        Console.WriteLine("Database: FootballBettingDb");
        Console.WriteLine("Workflow: Code First");
        Console.WriteLine("The application does not connect to or modify the database on startup.");
    }
}

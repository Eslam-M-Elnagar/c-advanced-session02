using CAdvancedSession02.Data;
using CAdvancedSession02.Models;
using CAdvancedSession02.Services;

namespace CAdvancedSession02;

internal class Program
{
    static void Main()
    {
        List<Product> catalog = ProductCatalog.GetProducts();

        #region Task 01 - Smart Product Search
        PrintSearchResult("Electronics",
            ProductSearch.SearchProducts(catalog, p => p.Category == "Electronics"));

        PrintSearchResult("Under $50",
            ProductSearch.SearchProducts(catalog, p => p.Price < 50));

        PrintSearchResult("In Stock",
            ProductSearch.SearchProducts(catalog, p => p.Stock > 0));

        PrintSearchResult("Clothing Under $100",
            ProductSearch.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));
        #endregion

        #region Task 03 - Custom Report Generator

        #region 3.1 - Print Reports
        // Scenario 1: Short Report
        Console.WriteLine("--- Short Report ---");
        ReportGenerator.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
        Console.WriteLine();

        // Scenario 2: Detailed Report
        Console.WriteLine("--- Detailed Report ---");
        ReportGenerator.PrintReport(catalog, p =>
            Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
        Console.WriteLine();
        #endregion

        #region 3.2 - Transform Products
        // Scenario 3: Summary List
        Console.WriteLine("--- Summary List ---");
        List<string> summaries = ReportGenerator.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");

        foreach (string summary in summaries)
            Console.WriteLine(summary);
        Console.WriteLine();

        // Scenario 4: Price Labels
        Console.WriteLine("--- Price Labels ---");
        List<string> labels = ReportGenerator.TransformProducts(catalog,
            p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");

        foreach (string label in labels)
            Console.WriteLine(label);
        Console.WriteLine();
        #endregion

        #region 3.3 - Filter Products
        // Scenario 5: Low-Stock Alert
        Console.WriteLine("--- Low-Stock Alert ---");
        List<Product> lowStock = ReportGenerator.FilterProducts(catalog, p => p.Stock < 20);

        foreach (Product product in lowStock)
            Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
        #endregion

        #endregion
    }

    static void PrintSearchResult(string title, List<Product> products)
    {
        Console.WriteLine($"--- {title} ---");

        foreach (Product p in products)
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine();
    }
}

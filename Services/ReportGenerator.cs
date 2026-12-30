using CAdvancedSession02.Models;

namespace CAdvancedSession02.Services;

public static class ReportGenerator
{
    #region 3.1 - Print Reports
    // Action<Product>: takes a product and returns nothing,
    // because the caller only decides how each product is printed.
    public static void PrintReport(List<Product> products, Action<Product> print)
    {
        foreach (Product product in products)
            print(product);
    }
    #endregion

    #region 3.2 - Transform Products
    // Func<Product, TResult>: takes a product and returns a value,
    // so the caller decides what each product is turned into.
    public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
    {
        List<TResult> result = new();

        foreach (Product product in products)
            result.Add(transform(product));

        return result;
    }
    #endregion

    #region 3.3 - Filter Products
    // Predicate<Product>: the built-in delegate for conditions,
    // it takes a product and always returns bool.
    public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
    {
        List<Product> result = new();

        foreach (Product product in products)
        {
            if (condition(product))
                result.Add(product);
        }

        return result;
    }
    #endregion
}

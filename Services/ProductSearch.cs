using CAdvancedSession02.Models;

namespace CAdvancedSession02.Services;

public static class ProductSearch
{
    #region Task 01 - Smart Product Search
    // Func<Product, bool>: takes a product and returns true/false,
    // so the caller can pass any filter without changing this method.
    public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new();

        foreach (Product product in products)
        {
            if (filter(product))
                result.Add(product);
        }

        return result;
    }
    #endregion
}

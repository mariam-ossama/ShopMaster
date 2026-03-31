using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShopMaster.Models;

namespace ShopMaster.Services
{
    internal class ProductService
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> productDelegate)
        {
            List<Product> result = new();
            foreach (var product in products)
            {
                if (productDelegate(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
        #region Why Func is Used with SearchProduct ?
        /// We Used Func delegate here because we want to pass a filter condition flexibly up to 16 parameters (filter condition).
        /// Func is a built-in delegate that defines delegate with a return value.
        /// it makes the code follows the OCP Principle (Open-Closed Principle)
        #endregion


        // 3.1  Print Reports 
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach(var product in products)
            {
                action(product);
            }
        }
        #region Why Action Delegate is used in PrintReport ?
        // Because we want to customize the print behavior
        // meaning that i want to pass a function that that controls how the output will look like
        // so I don't want to return a value so Action delegate suits this use case
        // Action Delgate is a built-in delegate that mateched any function with void
        // and can accept either a parameterless method or a parameter method up to 16 parameters
        #endregion
        // 3.2  Transform Products
        public static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> func)
        {
            List<T> res = new List<T>();
            foreach (var product in products)
            {
                res.Add(func(product));
            }
            return res;
        }
        #region Why Func Delegate is Used with TransformProducts ?
        // We used Func here because we want to convert(transform) each product into another type.
        // Func always returns a value, so it is perfect for transformation.

        // It also makes the method flexible because we can change the output shape
        // without modifying the method itself.
        #endregion
        // 3.3. Filter Products 
        public static List<Product> FilterProducts(List<Product> products,  Predicate<Product> filter)
        {
            List<Product> res = new();
            foreach (var product in products)
            {
                if(filter(product))
                {
                    res.Add(product);
                }
            }
            return res;
        }
        #region Why Predicate Delegate is Used with FilterProducts ?
         // We used Predicate here because it is designed for filtering.
         // Predicate always returns true or false, which makes it perfect
         // for checking conditions like:
         //    - Stock< 20
         //    - Price> 100

         //It makes the code clean and readable, and clearly shows that
        //this method is only used for filtering.
        #endregion
    }
}

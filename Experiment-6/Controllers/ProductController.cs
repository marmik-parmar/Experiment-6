using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Experiment_6.Models;

namespace Experiment_6.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            List<Product> products = GetProducts();

            return View(products);
        }


        public ActionResult Details(int id)
        {
            List<Product> PALL = GetProducts();

            Product P1 = PALL.FirstOrDefault(p => p.ProductId == id);

            return View("Details", P1);

        }
        private List<Product> GetProducts()
        {
            List<Product> products = new List<Product>();

            Product p1 = new Product
            {
                ProductId = 3,
                ProductName = "Headphones",
                Description = "Wireless Headphones",
                Category = "Electronics",
                Price = 2000,
                Quantity = 30,
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e"
            };

            Product p2 = new Product
            {
                ProductId = 4,
                ProductName = "Keyboard",
                Description = "Wireless Keyboard",
                Category = "Electronics",
                Price = 1500,
                Quantity = 40,
                ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3"
            };

            Product p3 = new Product
            {
                ProductId = 5,
                ProductName = "Mobile",
                Description = "Samsung Mobile",
                Category = "Electronics",
                Price = 15000,
                Quantity = 50,
                ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9"
            };

            products.Add(p1);
            products.Add(p2);
            products.Add(p3);

            return products;
        }
    }
}
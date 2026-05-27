using Microsoft.AspNetCore.Mvc;
using BasaBooksReplica.Models;
using System.Collections.Generic;
using System.Linq;

namespace BasaBooksReplica.Controllers
{
    public class HomeController : Controller
    {
        // STATIC CART
        public static List<CartItem> Cart = new List<CartItem>();

        // HOME
        public IActionResult Index() => View();

        // LOGIN
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("User", "admin");
                return RedirectToAction("Index");
            }
            if (username == "user" && password == "user123")
            {
                HttpContext.Session.SetString("User", "user");
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // CATEGORIES LIST
        public IActionResult Categories() => View();

        // ==================== CATEGORY PAGE ====================
        public IActionResult Category(string category)
        {
            // DEBUG FIX: Kapag walang category na dumating
            if (string.IsNullOrWhiteSpace(category))
            {
                category = "Fiction"; // Pansamantala para makita mo ang books
            }

            ViewBag.CategoryName = category;

            // Sample Books
            var allBooks = new List<Book>
            {
                new Book { Id = 1, Title = "Dune", Author = "Frank Herbert", Price = 450, Category = "Fiction", ImageUrl = "https://picsum.photos/id/1015/300/400" },
                new Book { Id = 2, Title = "The Hobbit", Author = "J.R.R. Tolkien", Price = 399, Category = "Fiction", ImageUrl = "https://picsum.photos/id/201/300/400" },
                new Book { Id = 3, Title = "It", Author = "Stephen King", Price = 520, Category = "Horror", ImageUrl = "https://picsum.photos/id/870/300/400" },
                new Book { Id = 4, Title = "The Shining", Author = "Stephen King", Price = 480, Category = "Horror", ImageUrl = "https://picsum.photos/id/133/300/400" },
                new Book { Id = 5, Title = "Pride and Prejudice", Author = "Jane Austen", Price = 320, Category = "Romance", ImageUrl = "https://picsum.photos/id/1016/300/400" },
                new Book { Id = 6, Title = "The Notebook", Author = "Nicholas Sparks", Price = 350, Category = "Romance", ImageUrl = "https://picsum.photos/id/201/300/400" },
                new Book { Id = 7, Title = "Atomic Habits", Author = "James Clear", Price = 599, Category = "Self Help", ImageUrl = "https://m.media-amazon.com/images/I/91bYsX41DVL.jpg" },
                new Book { Id = 8, Title = "How to Win Friends", Author = "Dale Carnegie", Price = 420, Category = "Self Help", ImageUrl = "https://picsum.photos/id/133/300/400" }
            };

            var filteredBooks = allBooks
                .Where(b => b.Category != null &&
                            b.Category.Trim().ToLower() == category.Trim().ToLower())
                .ToList();

            ViewBag.BookCount = filteredBooks.Count;

            return View(filteredBooks);
        }

        // BEST SELLERS
        public IActionResult BestSellers() => View();

        // BOOK DETAILS
        public IActionResult BookDetails(int id = 0) => View();

        // CART
        public IActionResult CartPage() => View(Cart);

        public IActionResult AddToCart()
        {
            Cart.Add(new CartItem
            {
                Title = "Atomic Habits",
                Price = 599,
                Quantity = 1,
                ImageUrl = "https://m.media-amazon.com/images/I/91bYsX41DVL.jpg"
            });
            return RedirectToAction("CartPage");
        }

        public IActionResult RemoveItem(int id)
        {
            if (id >= 0 && id < Cart.Count)
            {
                Cart.RemoveAt(id);
            }
            return RedirectToAction("CartPage");
        }
    }
}
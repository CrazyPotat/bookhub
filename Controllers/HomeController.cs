using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using BasaBooksReplica.Models;
using System.Collections.Generic;
using System.Linq;

namespace BasaBooksReplica.Controllers
{
    public class HomeController : Controller
    {
        // BOOK LIST
        public static List<Book> AllBooks = new List<Book>
        {
            new Book {
                Id = 1, Title = "Dune", Author = "Frank Herbert", Price = 450, Category = "Fiction",
                ImageUrl = "/images/book-covers/Dune.jpg"
            },
            new Book {
                Id = 2, Title = "The Hobbit", Author = "J.R.R. Tolkien", Price = 399, Category = "Fiction",
                ImageUrl = "/images/book-covers/Hobbit.jpg"
            },
            new Book {
                Id = 3, Title = "It", Author = "Stephen King", Price = 520, Category = "Horror",
                ImageUrl = "/images/book-covers/IT.jpg"
            },
            new Book {
                Id = 4, Title = "The Shining", Author = "Stephen King", Price = 480, Category = "Horror",
                ImageUrl = "/images/book-covers/Shining.jpg"
            },
            new Book {
                Id = 5, Title = "Pride and Prejudice", Author = "Jane Austen", Price = 320, Category = "Romance",
                ImageUrl = "/images/book-covers/Pride.png"
            },
            new Book {
                Id = 6, Title = "The Notebook", Author = "Nicholas Sparks", Price = 350, Category = "Romance",
                ImageUrl = "/images/book-covers/Notebook.png"
            },
            new Book {
                Id = 7, Title = "Atomic Habits", Author = "James Clear", Price = 599, Category = "Self Help",
                ImageUrl = "https://m.media-amazon.com/images/I/91bYsX41DVL.jpg"
            },
            new Book {
                Id = 8, Title = "How to Win Friends", Author = "Dale Carnegie", Price = 420, Category = "Self Help",
                ImageUrl = "/images/book-covers/Friends.png"
            }
        };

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

        // CATEGORIES
        public IActionResult Categories() => View();

        public IActionResult Category(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                category = "Fiction";

            ViewBag.CategoryName = category;

            var filteredBooks = AllBooks
                .Where(b => b.Category != null &&
                            b.Category.Trim().ToLower() == category.Trim().ToLower())
                .ToList();

            ViewBag.BookCount = filteredBooks.Count;

            return View(filteredBooks);
        }

        // BEST SELLERS
        public IActionResult BestSellers()
        {
            return View(HomeController.AllBooks);
        }

        // BOOK DETAILS - FIXED
        public IActionResult BookDetails(int id)
        {
            var book = AllBooks.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return RedirectToAction("BestSellers");

            return View(book);
        }

        // ==================== CART ====================
        public IActionResult CartPage()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            return View(cart);
        }

        public IActionResult AddToCart(int id)
        {
            var book = AllBooks.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return RedirectToAction("BestSellers");

            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();

            var existingItem = cart.FirstOrDefault(c => c.Id == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Id = book.Id,
                    Title = book.Title,
                    Price = book.Price,
                    Quantity = 1,
                    ImageUrl = book.ImageUrl
                });
            }

            HttpContext.Session.Set("Cart", cart);
            return RedirectToAction("CartPage");
        }

        public IActionResult RemoveItem(int id)
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.Id == id);

            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.Set("Cart", cart);
            }

            return RedirectToAction("CartPage");
        }
    }
}
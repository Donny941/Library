using Library.Models.Entity;
using Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    public class BackOfficeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BookService _bookService;


        public BackOfficeController(
            ILogger<HomeController> logger,
            BookService bookService
            )
        {
            _logger = logger;
            _bookService = bookService;
        }

        public IActionResult Index()
        {


            return View();
        }

        [HttpPost]
        public IActionResult Save(Book book)
        {
            bool result = _bookService.Create(book);

            return RedirectToAction("Index");
        }
    }
}

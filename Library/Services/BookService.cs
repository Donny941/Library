using Library.Models.Entity;

namespace Library.Services
{
    public class BookService
    {
        private readonly AppDbContext _context;


        public BookService(AppDbContext context)
        {
            _context = context;
        }


        public bool Create(Book book)
        {
            _context.Books.Add(book);

            if (_context.SaveChanges() > 0)
            {
                return true;
            }
            return false;
        }
    }
}

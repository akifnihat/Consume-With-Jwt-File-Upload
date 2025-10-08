using JWTFileUpload.Models;

namespace JWTFileUpload.Services
{
    public class InMemoryDataStore
    {
        private readonly List<Category> _categories = new();
        private readonly List<Book> _books = new();
        private int _catId = 1;
        private int _bookId = 1;

        public InMemoryDataStore()
        {
            // Seed
            AddCategory(new Category { Name = "Fiction" });
            AddCategory(new Category { Name = "Programming" });
        }

        // Categories
        public IEnumerable<Category> GetCategories() => _categories;
        public Category? GetCategory(int id) => _categories.FirstOrDefault(c => c.Id == id);
        public Category AddCategory(Category c)
        {
            c.Id = _catId++;
            _categories.Add(c);
            return c;
        }
        public bool UpdateCategory(Category c)
        {
            var existing = GetCategory(c.Id);
            if (existing == null) return false;
            existing.Name = c.Name;
            return true;
        }
        public bool DeleteCategory(int id)
        {
            var cat = GetCategory(id);
            if (cat == null) return false;
            if (_books.Any(b => b.CategoryId == id)) return false; // prevent delete if used
            _categories.Remove(cat);
            return true;
        }

        // Books
        public IEnumerable<Book> GetBooks() => _books.Select(b => Attach(b));
        public Book? GetBook(int id) => Attach(_books.FirstOrDefault(b => b.Id == id));
        public Book AddBook(Book b)
        {
            b.Id = _bookId++;
            _books.Add(b);
            return Attach(b);
        }
        public bool UpdateBook(Book b)
        {
            var existing = _books.FirstOrDefault(x => x.Id == b.Id);
            if (existing == null) return false;
            existing.Title = b.Title;
            existing.Author = b.Author;
            existing.CategoryId = b.CategoryId;
            if (b.ImageFileName != null)
                existing.ImageFileName = b.ImageFileName;
            return true;
        }
        public bool DeleteBook(int id)
        {
            var b = _books.FirstOrDefault(x => x.Id == id);
            if (b == null) return false;
            _books.Remove(b);
            return true;
        }

        private Book Attach(Book? b)
        {
            if (b == null) return null!;
            b.Category = _categories.FirstOrDefault(c => c.Id == b.CategoryId);
            return b;
        }
    }
}

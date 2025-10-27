using GraphQLDemo.Models;

namespace GraphQLDemo.Data
{
    public class FakeRepository
    {
        private  List<Author> _authors;
        private  List<Book> _books;

        public FakeRepository()
        {
            _authors = new List<Author>
            {
                new Author { Id = 1, Name = "George Orwell" },
                new Author { Id = 2, Name = "J.K. Rowling" }
            };
            _books = new List<Book>
            {
                new Book { Id = 1, Title = "1984", AuthorId = 1 },
                new Book { Id = 2, Title = "Animal Farm", AuthorId = 1 },
                new Book { Id = 3, Title = "Harry Potter", AuthorId = 2 }
            };
            foreach (var book in _books)
                book.Author = _authors.First(a => a.Id == book.AuthorId);

            foreach (var author in _authors)
                author.Books = _books.Where(b => b.AuthorId == author.Id).ToList();
        }

        public IQueryable<Book> GetBooks() => _books.AsQueryable();
        
        public IQueryable<Author> GetAuthors() => _authors.AsQueryable();
        public void UpdateBooks(List<Book> books) => _books = books;
        public void UpdateAuthors(List<Author> authors) => _authors = authors;
    }
}

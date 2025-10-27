using GraphQLDemo.Data;
using GraphQLDemo.Models;

namespace GraphQLDemo.GraphQL
{
    public class Mutation
    {
        private readonly FakeRepository _repository;

        public Mutation(FakeRepository repository)
        {
            _repository = repository;
        }

        public Author AddAuthor(string name) { 
            var authors = _repository.GetAuthors().ToList();
            var newAuthor = new Author
            {
                Id = authors.Max(a => a.Id) + 1,
                Name = name,
            };
            authors.Add(newAuthor);

            _repository.UpdateAuthors(authors);
            return newAuthor;
        }

        public Book AddBook(string title, int authorId)
        {
            var books = _repository.GetBooks().ToList();
            var authors = _repository.GetAuthors().ToList();

            var author = authors.FirstOrDefault(a => a.Id == authorId);
            if(author == null)
            {
                throw new Exception("Author not found");
            }
            var newBook = new Book
            {
                Id = books.Max(a => a.Id) + 1,
                Title = title,
                AuthorId = authorId,
                Author = author
            };

            books.Add(newBook) ;
            _repository.UpdateBooks(books);
            return newBook;
        }
    }   
}

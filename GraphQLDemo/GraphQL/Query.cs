using GraphQLDemo.Data;
using GraphQLDemo.Models;

namespace GraphQLDemo.GraphQL
{
    public class Query
    {
        private readonly FakeRepository _repository;

        public Query(FakeRepository repository)
        {
            _repository = repository;
        }
        [UseFiltering]
        [UseSorting]
        public IQueryable<Book> GetBooks() => _repository.GetBooks();
        [UseFiltering]
        [UseSorting]
        public IQueryable<Author> GetAuthors() => _repository.GetAuthors();
        public Book? GetBookById(int id)
        {
            return _repository.GetBooks().FirstOrDefault(b => b.Id == id);
        }
    }
}

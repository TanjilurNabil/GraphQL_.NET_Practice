using GraphQLDemo.Models;

namespace GraphQLDemo.Type
{
    public class BookType:ObjectType<Book>
    {
        protected override void Configure(IObjectTypeDescriptor<Book> descriptor)
        {
            descriptor.Description("Represents a book in the library");

            descriptor
                .Field(b => b.Id)
                .Description("The unique ID of the book");
            descriptor
            .Field(b => b.Title)
            .Description("The title of the book");

            descriptor
                .Field(b => b.Author)
                .Description("The name of the author");
            
        }
    }
}

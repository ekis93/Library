using Microsoft.EntityFrameworkCore;
namespace Library.Models;

//Each book and author ID combo can only appear once.
[PrimaryKey(nameof(BookId), nameof(AuthorId))]
public class BookAuthor
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
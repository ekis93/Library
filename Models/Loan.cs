using Microsoft.EntityFrameworkCore;
namespace Library.Models;

//Only one row in Loan per BookId
[Index(nameof(BookId), IsUnique = true)]
public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int? CardId { get; set; }
    public LibraryCard? Card { get; set; }
    public bool CheckedOut {get; set;}
    public DateOnly? CheckoutDate { get; set; }
    public DateOnly? DueDate { get; set; }
}
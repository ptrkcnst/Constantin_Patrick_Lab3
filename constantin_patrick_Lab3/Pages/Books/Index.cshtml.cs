using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using constantin_patrick_Lab3.Data;
using constantin_patrick_Lab3.Models;

namespace constantin_patrick_Lab3.Pages.Books;

public class IndexModel : PageModel
{
    private readonly constantin_patrick_Lab3Context _context;

    public IndexModel(constantin_patrick_Lab3Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; private set; } = new List<Book>();

    public async Task OnGetAsync()
    {
        Book = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .AsNoTracking()
            .ToListAsync();
    }
}

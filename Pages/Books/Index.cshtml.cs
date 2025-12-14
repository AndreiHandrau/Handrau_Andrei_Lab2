using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Handrau_Andrei_Lab2.Data;
using Handrau_Andrei_Lab2.Models;

namespace Handrau_Andrei_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Handrau_Andrei_Lab2.Data.Handrau_Andrei_Lab2Context _context;

        public IndexModel(Handrau_Andrei_Lab2.Data.Handrau_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }
        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }
        public string CurrentFilter { get; set; }

        public async Task OnGetAsync(string sortOrder, string searchString)
        {

            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";
            CurrentFilter = searchString;

            BookD = new BookData();

            BookD.Books = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
                .AsNoTracking()
                .ToListAsync();

            if (!String.IsNullOrEmpty(searchString))
            {
                BookD.Books = BookD.Books.Where(b =>
                    b.Title.Contains(searchString) ||
                    b.Author.FirstName.Contains(searchString) ||
                    b.Author.LastName.Contains(searchString));
            }

            BookD.Books = sortOrder switch
            {
                "title_desc" => BookD.Books.OrderByDescending(b => b.Title),
                "author" => BookD.Books.OrderBy(b => b.Author.FullName),
                "author_desc" => BookD.Books.OrderByDescending(b => b.Author.FullName),
                _ => BookD.Books.OrderBy(b => b.Title)
            };


        }
    }
}

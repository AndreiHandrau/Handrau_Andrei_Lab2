using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Handrau_Andrei_Lab2.Data;
using Handrau_Andrei_Lab2.Models;
using Handrau_Andrei_Lab2.Models.ViewModels;

namespace Handrau_Andrei_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Handrau_Andrei_Lab2.Data.Handrau_Andrei_Lab2Context _context;

        public IndexModel(Handrau_Andrei_Lab2.Data.Handrau_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;

                CategoryData.Books = await _context.Book
                    .Include(b => b.Author)
                    .Include(b => b.BookCategories)
                        .ThenInclude(bc => bc.Category)
                    .Where(b => b.BookCategories.Any(bc => bc.CategoryID == id))
                    .ToListAsync();
            }
        }
    }
}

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
using System.Security.Policy;

namespace Handrau_Andrei_Lab2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly Handrau_Andrei_Lab2.Data.Handrau_Andrei_Lab2Context _context;

        public IndexModel(Handrau_Andrei_Lab2.Data.Handrau_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public PublisherIndexData PublisherData { get; set; }
        public int PublisherID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            PublisherData = new PublisherIndexData();

            PublisherData.Publishers = await _context.Publisher
                .Include(p => p.Books)
                .ThenInclude(b => b.Author)
                .OrderBy(p => p.PublisherName)
            .ToListAsync();

            if (id != null)
            {
                PublisherID = id.Value;
                PublisherData.Books = PublisherData.Publishers
                    .Single(p => p.ID == id)
                    .Books;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyPortfolio.Data;
using MyPortfolio.Models;

namespace MyPortfolio.Pages.PortfolioItems
{
    public class IndexModel : PageModel
    {
        private readonly MyPortfolio.Data.PortfolioContext _context;

        public IndexModel(MyPortfolio.Data.PortfolioContext context)
        {
            _context = context;
        }

        public IList<PortfolioItem> PortfolioItem { get;set; } = default!;

        public async Task OnGetAsync()
        {
            PortfolioItem = await _context.PortfolioItems.ToListAsync();
        }
    }
}

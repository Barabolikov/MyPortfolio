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
    public class DetailsModel : PageModel
    {
        private readonly MyPortfolio.Data.PortfolioContext _context;

        public DetailsModel(MyPortfolio.Data.PortfolioContext context)
        {
            _context = context;
        }

        public PortfolioItem PortfolioItem { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var portfolioitem = await _context.PortfolioItems.FirstOrDefaultAsync(m => m.Id == id);

            if (portfolioitem is not null)
            {
                PortfolioItem = portfolioitem;

                return Page();
            }

            return NotFound();
        }
    }
}

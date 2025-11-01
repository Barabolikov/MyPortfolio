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
    public class DeleteModel : PageModel
    {
        private readonly MyPortfolio.Data.PortfolioContext _context;

        public DeleteModel(MyPortfolio.Data.PortfolioContext context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var portfolioitem = await _context.PortfolioItems.FindAsync(id);
            if (portfolioitem != null)
            {
                PortfolioItem = portfolioitem;
                _context.PortfolioItems.Remove(PortfolioItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

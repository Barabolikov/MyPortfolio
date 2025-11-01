using Microsoft.EntityFrameworkCore;
using MyPortfolio.Models;
namespace MyPortfolio.Data
{
    public class PortfolioContext: DbContext
    {
        public PortfolioContext(DbContextOptions<PortfolioContext> options) 
            : base(options)
        {
        }
        public DbSet<PortfolioItem> PortfolioItems { get; set; }
    }
}

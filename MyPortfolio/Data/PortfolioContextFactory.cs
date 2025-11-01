// Шлях: MyPortfolio/Data/PortfolioContextFactory.cs

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MyPortfolio.Data // <-- 1. Перевірте namespace (має бути той самий)
{
    // 2. Назва класу тут <PortfolioContext> має ТОЧНО збігатися з назвою вашого DbContext
    public class PortfolioContextFactory : IDesignTimeDbContextFactory<PortfolioContext>
    {
        public PortfolioContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PortfolioContext>();

            optionsBuilder.UseSqlite("Data Source=MyPortfolio.db");

            // 3. Тут також <PortfolioContext>
            return new PortfolioContext(optionsBuilder.Options);
        }
    }
}
// Повністю замініть вміст файлу Create.cshtml.cs на цей:

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyPortfolio.Data;
using MyPortfolio.Models;
using Microsoft.AspNetCore.Hosting; // Додаємо це!
using System.IO; // Додаємо це!

namespace MyPortfolio.Pages.PortfolioItems
{
    public class CreateModel : PageModel
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _hostEnvironment; // Додаємо це!

        public CreateModel(PortfolioContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment; // Ініціалізуємо
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public PortfolioItem PortfolioItem { get; set; } = default!;

        // Додаємо властивість для прийому файлу з форми
        [BindProperty]
        public IFormFile? UploadedImage { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            // ModelState.IsValid перевіряє [Required] з вашої моделі
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // --- Логіка завантаження файлу ПОЧАТОК ---
            if (UploadedImage != null)
            {
                // 1. Отримуємо wwwroot шлях
                string wwwRootPath = _hostEnvironment.WebRootPath;
                string uploadPath = Path.Combine(wwwRootPath, "uploads");

                // 2. Генеруємо унікальне ім'я файлу
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(UploadedImage.FileName);
                string filePath = Path.Combine(uploadPath, fileName);

                // 3. Зберігаємо файл на сервері
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await UploadedImage.CopyToAsync(fileStream);
                }

                // 4. Зберігаємо шлях до файлу в нашій моделі
                // Ми зберігаємо відносний шлях, який буде працювати в HTML
                PortfolioItem.ImagePath = "/uploads/" + fileName;
            }
            // --- Логіка завантаження файлу КІНЕЦЬ ---

            _context.PortfolioItems.Add(PortfolioItem);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
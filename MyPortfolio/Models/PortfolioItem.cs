// Шлях: MyPortfolio/Models/PortfolioItem.cs
// (Переконайтеся, що файл перейменовано!)

using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models
{
    public class PortfolioItem
    {
        public int Id { get; set; }

        // [Required] каже C# та валідатору, що це поле 
        // не може бути null. Це виправляє попередження.
        [Required]
        public string Title { get; set; } = string.Empty; // Ініціалізуємо

        // Знак '?' каже, що Description може бути null.
        public string? Description { get; set; }

        public int YearCreated { get; set; }

        // Знак '?' каже, що ImagePath може бути null.
        public string? ImagePath { get; set; }
    }
}
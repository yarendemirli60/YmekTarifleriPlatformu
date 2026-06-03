namespace YemekTarifPaylasimSistemi.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public int ServingCount { get; set; }

        public int PrepTime { get; set; }

        public int CookTime { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string Ingredients { get; set; } = string.Empty;

        public string Instructions { get; set; } = string.Empty;

        public int UserId { get; set; }
    }
}
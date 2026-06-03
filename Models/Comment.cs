namespace YemekTarifPaylasimSistemi.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string Content { get; set; } = string.Empty;

        public int UserId { get; set; }

        public int RecipeId { get; set; }
    }
}
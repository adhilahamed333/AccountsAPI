using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountsAPI.Models.DAO
{
    public class Entry
    {
        [Key]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public float Amount { get; set; }
        public string? Remarks { get; set; }
        public required Category Category { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public required Card Card { get; set; }
        [ForeignKey("Card")]
        public int CardId { get; set; }

    }
}

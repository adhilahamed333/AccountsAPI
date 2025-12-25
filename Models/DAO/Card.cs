using System.ComponentModel.DataAnnotations;

namespace AccountsAPI.Models.DAO
{
    public class Card
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Bank { get; set; }
    }
}

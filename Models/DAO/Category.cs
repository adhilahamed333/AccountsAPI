using System.ComponentModel.DataAnnotations;

namespace AccountsAPI.Models.DAO
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}

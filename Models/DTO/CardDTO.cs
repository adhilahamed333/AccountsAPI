namespace AccountsAPI.Models
{
    public class CardDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Bank { get; set; }
    }
}

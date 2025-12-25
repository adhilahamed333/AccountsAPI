namespace AccountsAPI.Models
{
    public class EntryRequestDTO
    {
        public DateTime Date { get; set; }
        public float Amount { get; set; }
        public string? Remarks { get; set; }
        public int CategoryId { get; set; }
        public int CardId { get; set; }
    }
}

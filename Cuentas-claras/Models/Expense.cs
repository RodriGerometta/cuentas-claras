namespace CuentasClaras.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public Group? Group { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public int PaidByUserId { get; set; }
        public User? PaidByUser { get; set; }
        public DateTime Date { get; set; }
    }
}

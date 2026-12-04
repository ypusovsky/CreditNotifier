namespace CreditNotifier.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string CreditNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }
}

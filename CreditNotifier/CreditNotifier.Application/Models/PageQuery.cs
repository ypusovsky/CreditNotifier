namespace CreditNotifier.Application.Models
{
    public class PageQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}

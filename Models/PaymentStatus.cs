namespace veebipood.Models
{
    public class PaymentStatus
    {
        public int Id { get; set; }
        public bool IsPaid { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}

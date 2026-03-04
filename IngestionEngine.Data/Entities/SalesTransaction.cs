namespace IngestionEngine.Data.Entities
{
    public class SalesTransaction
    {
        public int Id { get; set; }
        public int SagingSaleId { get; set; }
        public string TransactionId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
    }
}

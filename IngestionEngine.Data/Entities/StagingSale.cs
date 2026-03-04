namespace IngestionEngine.Data.Entities
{
    public class StagingSale
    {
        public int Id { get; set; }
        public int? FileMetadataId { get; set; }
        public string SaleNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime SaleDate { get; set; }
        public string Status { get; set; }
    }
}

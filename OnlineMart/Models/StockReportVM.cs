namespace OnlineMart.Models
{
    public class StockReportVM
    {
        public string ProductName { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal AvgPrice { get; set; }
    }
}

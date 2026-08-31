namespace TransportSystemMVP.Models;

public class Invoice
{
    public int Id { get; set; }
    public string InvoiceNo { get; set; } = string.Empty;
    public int ContractId { get; set; }
    public Contract Contract { get; set; } = null!;
    public decimal Amount { get; set; }
    public decimal Vat { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public string PaymentStatus { get; set; } = "Pending";
    public string Notes { get; set; } = string.Empty;
}

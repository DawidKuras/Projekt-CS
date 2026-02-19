using System.Collections.Generic;
using System.Linq;

public class Invoice : BaseEntity
{
    public Customer Customer { get; set; }
    public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();

    // Całkowita kwota netto faktury
    public decimal TotalNetto => Items.Sum(item => item.TotalNetto);

    // Całkowita kwota VAT faktury
    public decimal TotalVat => Items.Sum(item => item.VatAmount);

    // Całkowita kwota brutto faktury
    public decimal TotalBrutto => Items.Sum(item => item.TotalBrutto);
}

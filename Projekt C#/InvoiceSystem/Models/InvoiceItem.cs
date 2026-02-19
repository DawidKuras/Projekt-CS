public class InvoiceItem
{
    public Product Product { get; set; }
    public int Quantity { get; set; }

    // Obliczenie ceny netto
    public decimal TotalNetto => Product.Price * Quantity;

    // Obliczenie VAT 23%
    public decimal VatAmount => TotalNetto * 0.23m;

    // Obliczenie ceny brutto
    public decimal TotalBrutto => TotalNetto + VatAmount;
}

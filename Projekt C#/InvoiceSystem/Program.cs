using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        var customerRepo = new Repository<Customer>("customers.json");
        var productRepo = new Repository<Product>("products.json");
        var invoiceRepo = new Repository<Invoice>("invoices.json");

       while (true)
{
    Console.Clear();
    Console.WriteLine("=== SYSTEM FAKTUROWANIA ===");
    Console.WriteLine("1. Dodaj klienta");
    Console.WriteLine("2. Dodaj produkt");
    Console.WriteLine("3. Wystaw fakturę");
    Console.WriteLine("4. Wyświetl faktury");
    Console.WriteLine("5. Wyświetl klientów");  // Nowa opcja
    Console.WriteLine("0. Zakończ");
    Console.Write("Wybierz opcję: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddCustomer(customerRepo);
            break;
        case "2":
            AddProduct(productRepo);
            break;
        case "3":
            CreateInvoice(customerRepo, productRepo, invoiceRepo);
            break;
        case "4":
            ShowInvoices(invoiceRepo);
            break;
        case "5":
            ShowCustomers(customerRepo);  // Nowa opcja
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Nieprawidłowa opcja. Naciśnij dowolny klawisz...");
            Console.ReadKey();
            break;
    }
}

 }

    static void AddCustomer(Repository<Customer> repo)
{
    Console.Clear();
    Console.WriteLine("=== DODAJ KLIENTA ===");

    // Pobierz dane klienta
    Console.Write("Podaj nazwę klienta: ");
    string name = Console.ReadLine();

    string nip;
    do
    {
        Console.Write("Podaj NIP klienta (10 cyfr): ");
        nip = Console.ReadLine();
    }
    while (!ValidateNIP(nip));  // Powtarzaj, dopóki NIP nie będzie poprawny

    // Dodaj klienta do repozytorium
    var customer = new Customer { Name = name, NIP = nip };
    repo.Add(customer);

    Console.WriteLine("Klient dodany. Naciśnij klawisz...");
    Console.ReadKey();
}


    static bool ValidateNIP(string nip)
{
    // Sprawdzenie, czy NIP zawiera tylko cyfry i ma długość 10 znaków
    if (nip.Length == 10 && nip.All(char.IsDigit))
    {
        return true;
    }
    else
    {
        Console.WriteLine("NIP musi składać się z 10 cyfr.");
        return false;
    }
}


    static void AddProduct(Repository<Product> repo)
    {
        Console.Clear();
        Console.WriteLine("=== DODAJ PRODUKT ===");
        Console.Write("Podaj nazwę produktu: ");
        string name = Console.ReadLine();
        Console.Write("Podaj cenę produktu: ");
        decimal price = decimal.Parse(Console.ReadLine());

        var product = new Product { Name = name, Price = price };
        repo.Add(product);

        Console.WriteLine("Produkt dodany. Naciśnij klawisz...");
        Console.ReadKey();
    }

    static void CreateInvoice(Repository<Customer> customerRepo, Repository<Product> productRepo, Repository<Invoice> invoiceRepo)
    {
        Console.Clear();
        Console.WriteLine("=== WYSTAW FAKTURĘ ===");

        var customers = customerRepo.GetAll();
        var products = productRepo.GetAll();

        if (customers.Count == 0 || products.Count == 0)
        {
            Console.WriteLine("Brak danych do wystawienia faktury.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Wybierz klienta:");
        foreach (var c in customers)
        {
            Console.WriteLine($"{c.Id}. {c.Name}");
        }
        var customerId = int.Parse(Console.ReadLine());
        var customer = customers.Find(c => c.Id == customerId);

        var invoice = new Invoice { Customer = customer };

        while (true)
        {
            Console.WriteLine("Wybierz produkt:");
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id}. {p.Name} - {p.Price} PLN");
            }
            var productId = int.Parse(Console.ReadLine());
            var product = products.Find(p => p.Id == productId);

            Console.Write("Podaj ilość: ");
            var quantity = int.Parse(Console.ReadLine());

            invoice.Items.Add(new InvoiceItem { Product = product, Quantity = quantity });

            Console.Write("Czy chcesz dodać kolejny produkt? (T/N): ");
            var addMore = Console.ReadLine().ToUpper();
            if (addMore != "T") break;
        }

        invoiceRepo.Add(invoice);
        Console.WriteLine("Faktura wystawiona. Naciśnij klawisz...");
        Console.ReadKey();
    }

    static void ShowInvoices(Repository<Invoice> invoiceRepo)
{
    Console.Clear();
    Console.WriteLine("=== FAKTURY ===");
    var invoices = invoiceRepo.GetAll();
    if (invoices.Count == 0)
    {
        Console.WriteLine("Brak faktur.");
    }
    else
    {
        foreach (var invoice in invoices)
        {
            Console.WriteLine($"Faktura {invoice.Id} - Klient: {invoice.Customer.Name} - Łączna kwota netto: {invoice.TotalNetto} PLN - VAT: {invoice.TotalVat} PLN - Łączna kwota brutto: {invoice.TotalBrutto} PLN");
        }
    }
    Console.ReadKey();
}

static void ShowProducts(Repository<Product> productRepo)
{
    Console.Clear();
    Console.WriteLine("=== LISTA PRODUKTÓW ===");
    var products = productRepo.GetAll();
    if (products.Count == 0)
    {
        Console.WriteLine("Brak produktów.");
    }
    else
    {
        foreach (var product in products)
        {
            Console.WriteLine($"ID: {product.Id} | Nazwa: {product.Name} | Cena netto: {product.Price} PLN");
        }
    }
    Console.ReadKey();
}

static void ShowCustomers(Repository<Customer> repo)
{
    Console.Clear();
    Console.WriteLine("=== LISTA KLIENTÓW ===");
    var customers = repo.GetAll();
    if (customers.Count == 0)
    {
        Console.WriteLine("Brak klientów.");
    }
    else
    {
        foreach (var customer in customers)
        {
            Console.WriteLine($"ID: {customer.Id} | Nazwa: {customer.Name} | NIP: {customer.NIP}");
        }
    }
    Console.ReadKey();
}

}

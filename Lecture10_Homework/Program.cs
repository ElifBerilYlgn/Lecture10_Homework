using System;
using System.Globalization;
using System.Text;

class Loan : IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public DateTime LoanDate { get; set; }

    public DateTime DueDate => LoanDate.AddDays(14);

    public Loan(string title, string member, DateTime loanDate)
    {
        Title = title;
        Member = member;
        LoanDate = loanDate;
    }

    
    public int CompareTo(Loan? other)
    {
        if (other == null)
            return 1;

        return DueDate.CompareTo(other.DueDate);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Üye adı: ");
        string member = (Console.ReadLine() ?? "").Trim();

        Console.Write("Kitap adı: ");
        string title = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(member) ||
            string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Üye ve kitap adı boş bırakılamaz.");
            return;
        }

        Console.Write("Kitap kodu (LIB-2026-0042): ");
        string bookCode = (Console.ReadLine() ?? "").Trim();

        string[] parts = bookCode.Split('-');

        if (!bookCode.StartsWith("LIB-", StringComparison.Ordinal) ||
            parts.Length != 3)
        {
            Console.WriteLine(
                "Kod LIB- ile başlamalı ve 3 bölümden oluşmalı.");
            return;
        }

        if (parts[1].Length != 4 || parts[2].Length != 4)
        {
            Console.WriteLine("Örnek kitap kodu: LIB-2026-0042");
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            if (!"0123456789".Contains(parts[1][i]) ||
                !"0123456789".Contains(parts[2][i]))
            {
                Console.WriteLine(
                    "Kodun son iki bölümü rakamlardan oluşmalı.");
                return;
            }
        }

        
        Loan loan = new Loan(title, member, DateTime.Today);

        Console.Write("İade tarihi (dd.MM.yyyy): ");
        string text = (Console.ReadLine() ?? "").Trim();

        if (!DateTime.TryParseExact(
            text,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime returnDate))
        {
            Console.WriteLine("Geçersiz tarih! Örnek: 25.12.2026");
            return;
        }

        if (returnDate < loan.LoanDate)
        {
            Console.WriteLine(
                "İade tarihi, ödünç alma tarihinden önce olamaz.");
            return;
        }

        int lateDays = (returnDate - loan.DueDate).Days;

        if (lateDays < 0)
            lateDays = 0;

        int lateFee = lateDays * 5;

        StringBuilder receipt = new StringBuilder();

        receipt.AppendLine("\n--- KÜTÜPHANE MAKBUZU ---");
        receipt.AppendLine($"Üye: {loan.Member}");
        receipt.AppendLine($"Kitap: {loan.Title}");
        receipt.AppendLine($"Kitap kodu: {bookCode}");
        receipt.AppendLine($"Ödünç alma: {loan.LoanDate:dd.MM.yyyy}");
        receipt.AppendLine($"Son teslim: {loan.DueDate:dd.MM.yyyy}");
        receipt.AppendLine($"İade tarihi: {returnDate:dd.MM.yyyy}");
        receipt.AppendLine($"Gecikme: {lateDays} gün");
        receipt.AppendLine($"Gecikme ücreti: {lateFee} TL");

        Console.WriteLine(receipt.ToString());

        
        Loan[] loans =
        {
            loan,
            new Loan("Nutuk", "Ece", loan.LoanDate.AddDays(-7)),
            new Loan("Küçük Prens", "Ali", loan.LoanDate.AddDays(-3))
        };

        Array.Sort(loans);

        Console.WriteLine("--- SON TESLİM TARİHİNE GÖRE SIRALAMA ---");

        foreach (Loan item in loans)
        {
            Console.WriteLine(
                $"{item.DueDate:dd.MM.yyyy} - {item.Title}");
        }
    }
}

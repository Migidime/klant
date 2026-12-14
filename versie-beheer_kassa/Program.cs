namespace versie_beheer_kassa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Kassa ===");

            Console.Write("Productnaam: "); //a
            string productnaam = Console.ReadLine() ?? "";

            Console.Write("Prijs per stuk: "); //b
            decimal prijsperstuk = decimal.Parse(Console.ReadLine() ?? "");

            Console.Write("Aantal: "); //c
            int aantal = int.Parse(Console.ReadLine() ?? "");
            // bedrag is d 
            decimal producttotaal = prijsperstuk * aantal;
            decimal Korting = 0;

            if (producttotaal >= 100)
            {
                Korting = producttotaal * 0.10m;
            }
            else if (producttotaal >= 50)
            {
                Korting = producttotaal * 0.05m;
            }

            decimal productkoring = producttotaal - Korting;
            decimal BTW = productkoring * 0.21m;
            decimal tebetalen = productkoring + BTW;

            Console.WriteLine();
            Console.WriteLine("==========================");
            Console.WriteLine("         KASSABON");
            Console.WriteLine("==========================");
            Console.WriteLine("Product: " + productnaam);
            Console.WriteLine("Prijs per stuk: " + prijsperstuk.ToString("C"));
            Console.WriteLine("Aantal: " + aantal);
            Console.WriteLine("Subtotaal: " + producttotaal.ToString("C"));
            Console.WriteLine("Korting: " + productkoring.ToString("C"));
            Console.WriteLine("BTW: " + BTW.ToString("C"));
            Console.WriteLine("--------------------------");
            Console.WriteLine("Te betalen: " + tebetalen.ToString("C"));
            Console.WriteLine("==========================");

        }
    }
}

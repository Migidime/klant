Console.WriteLine("=== Jaydens Kassa ===");

Console.Write("Productnaam: ");
string prdnaam = Console.ReadLine() ?? "";

Console.Write("Prijs per stuk: ");
decimal prdprijs = decimal.Parse(Console.ReadLine() ?? "");

Console.Write("Aantal: ");
int prdaantal = int.Parse(Console.ReadLine() ?? "");

decimal prdtotaal = prdprijs * prdaantal;
decimal prdkorting = 0;

if (prdtotaal >= 100)
{
    prdkorting = prdtotaal * 0.10m;
}
else if (prdtotaal >= 50)
{
    prdkorting = prdtotaal * 0.05m;
}

decimal prdnakorting = prdtotaal - prdkorting;
decimal prdbtw = prdnakorting * 0.21m;
decimal prdtebetalen = prdnakorting + prdbtw;
decimal subtotaal = prdaantal + prdprijs;
Console.WriteLine();
Console.WriteLine("==========================");
Console.WriteLine("         KASSABON");
Console.WriteLine("==========================");
Console.WriteLine("Product: " + prdnaam);
Console.WriteLine("Prijs per stuk: " + prdprijs.ToString("C"));
Console.WriteLine("Aantal: " + prdaantal);
Console.WriteLine("Subtotaal: " + prdtotaal.ToString("C"));
Console.WriteLine("Korting: " + prdkorting.ToString("C"));
Console.WriteLine("BTW: " + prdbtw.ToString("C"));
Console.WriteLine("--------------------------");
Console.WriteLine("Te betalen: " + prdtebetalen.ToString("C"));
Console.WriteLine("==========================");
Console.WriteLine($"jouw subtotaal is {subtotaal}");
Console.WriteLine();
Console.ReadLine();


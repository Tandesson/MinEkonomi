Console.WriteLine("==================================================================");
Console.WriteLine("\t\t\tMinEkonomi 1.0");
Console.WriteLine("==================================================================");
Console.WriteLine("\t\tTryck Enter för att fortsätta\n");
Console.ReadLine();

Console.WriteLine("Vad har du för inkomst per månad?");
decimal inkomst = decimal.Parse(Console.ReadLine());
Console.WriteLine("Hur mycket betalar du i hyra per månad?");
decimal hyra = decimal.Parse(Console.ReadLine());
Console.WriteLine("Hur mycket lägger du på mat varje månad?");
decimal mat = decimal.Parse(Console.ReadLine());
Console.WriteLine("Hur mycket lägger du på övriga utgifter varje månad?");
decimal övrigaUtgifter = decimal.Parse(Console.ReadLine());

Console.WriteLine("\n==================================================================");
Console.WriteLine("\t\t\tMånadsrapport");
Console.WriteLine("==================================================================\n");

Console.WriteLine($"Din inkomst är {inkomst}");
decimal efterHyran = inkomst -=  hyra;
Console.WriteLine($"Din balans efter hyran är {efterHyran}");
decimal efterMaten = efterHyran -= mat;
Console.WriteLine($"Din balans efter maten & hyran är {efterMaten}\n");

Console.WriteLine("..................................................................\n");

decimal efterÖvrigaUtgifter = efterMaten -= övrigaUtgifter;
Console.WriteLine($"Din balans efter allt är betalt är {efterÖvrigaUtgifter}\n");

Console.WriteLine("Vill du lägga in något av detta i ditt sparande?");
string svar = Console.ReadLine();
if (svar == "ja")
{
    Console.WriteLine("hur mycket vill du lägga in till sparandet?");
}
else
{
    Console.WriteLine("Okej! Tack för din tid");
}
decimal sparande = decimal.Parse(Console.ReadLine());
Console.WriteLine("Om allt detta placeras på börsen vilken ränta skulle du förvänta dig? ");
decimal ränta = decimal.Parse(Console.ReadLine());
decimal räntaPerÅr = ränta / 100;
decimal ränteUtveckling = sparande * räntaPerÅr;
Console.WriteLine($"\nMed den räntan skulle din avkastning vara detta per år: {ränteUtveckling}");
decimal totalSumma = (sparande + ränteUtveckling) * 12;
Console.WriteLine($"Din totala balans i slutet av året skulle då vara: {totalSumma}");
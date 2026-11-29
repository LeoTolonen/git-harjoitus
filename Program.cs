Random random = new Random();

int pelaajanPisteet = 0;
int tietokoneenPisteet = 0;
string jatka = "k";

Console.WriteLine("Tervetuloa suureen C#-noppapeliin!");

while (jatka == "k")
{
    Console.WriteLine("====================");
    Console.WriteLine("Paina Enter heittaaksesi noppaa.");
    Console.ReadLine();

    int pelaajanNoppa = random.Next(1, 7);
    int tietokoneenNoppa = random.Next(1, 7);

    Console.WriteLine($"Pelaaja: {pelaajanNoppa}");
    Console.WriteLine($"Tietokone: {tietokoneenNoppa}");

    if (pelaajanNoppa > tietokoneenNoppa)
    {
        Console.WriteLine("Voitit kierroksen!");
        pelaajanPisteet++;
    }
    else if (pelaajanNoppa < tietokoneenNoppa)
    {
        Console.WriteLine("Tietokone voitti kierroksen!");
        tietokoneenPisteet++;
    }
    else
    {
        Console.WriteLine("Tasapeli!");
    }

    Console.WriteLine($"Pisteet: {pelaajanPisteet} - {tietokoneenPisteet}");

    Console.WriteLine("Haluatko pelata uudelleen? (k/e)");
    jatka = Console.ReadLine()?.Trim().ToLower() ?? "e";
}

Console.WriteLine("====================");
Console.WriteLine("Lopputulokset:");
Console.WriteLine($"Pelaaja: {pelaajanPisteet}");
Console.WriteLine($"Tietokone: {tietokoneenPisteet}");

if (pelaajanPisteet > tietokoneenPisteet)
{
    Console.WriteLine("Voitit koko pelin!");
}
else if (pelaajanPisteet < tietokoneenPisteet)
{
    Console.WriteLine("Tietokone voitti koko pelin!");
}
else
{
    Console.WriteLine("Peli paattyi tasapeliin!");
}

Console.WriteLine("Kiitos pelaamisesta!");

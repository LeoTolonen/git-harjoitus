Random random = new Random();

Console.WriteLine("Tervetuloa suureen C#-noppapeliin!");
Console.WriteLine("Paina Enter heittaaksesi noppaa.");
Console.ReadLine();

int pelaajanNoppa = random.Next(1, 7);
int tietokoneenNoppa = random.Next(1, 7);

Console.WriteLine($"Pelaaja: {pelaajanNoppa}");
Console.WriteLine($"Tietokone: {tietokoneenNoppa}");

if (pelaajanNoppa > tietokoneenNoppa)
{
    Console.WriteLine("Voitit!");
}
else if (pelaajanNoppa < tietokoneenNoppa)
{
    Console.WriteLine("Tietokone voitti!");
}
else
{
    Console.WriteLine("Tasapeli!");
}
Console.WriteLine("Kiitos pelaamisesta!");
Console.WriteLine("====================");

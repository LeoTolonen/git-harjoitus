Random random = new Random();

Console.WriteLine("Tervetuloa noppapeliin!");
Console.WriteLine("Paina Enter heittaaksesi noppaa.");
Console.ReadLine();

int pelaajanNoppa = random.Next(1, 7);

Console.WriteLine($"Heitit luvun {pelaajanNoppa}");

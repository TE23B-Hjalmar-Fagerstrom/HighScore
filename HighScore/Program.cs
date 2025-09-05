List<string> names = [];
List<int> highScore = [];


int thatMany = 0;

while (thatMany < 1)
{  
    Console.WriteLine("Skriv hur många spelare det ska vara");
    string howMany = Console.ReadLine();
    int.TryParse(howMany, out thatMany);
}


for (int i = 0; i < thatMany; i++)
{
    Console.WriteLine("Skriv namnet på en lärare");
    string teacher = Console.ReadLine();
    names.Add(teacher);
}

for (int i = 0; i < thatMany; i++)
{
    Console.WriteLine("Skriv ett score");
    string stringScore = Console.ReadLine();
    int score = 0;
    int.TryParse(stringScore, out score);

    while (score < 1)
    {
        Console.WriteLine($"skriv ett tall över 0");
        stringScore = Console.ReadLine();
        int.TryParse(stringScore, out score);
    }

    highScore.Add(score);
}

Console.Clear();

// foreach (string name in names)
// {
//     Console.WriteLine(name);
// }

// eller 

for (int i = 0; i < names.Count; i++)
{
    Console.WriteLine( names[i] + " har " + highScore[i] + " poäng");
}

Console.ReadLine();
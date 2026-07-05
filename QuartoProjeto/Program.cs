Random random = new Random();
int current = random.Next(1, 11);

do
{
    current = random.Next(1, 11);

    if (current >= 8) continue;

    Console.WriteLine(current);
} while (current != 7 );


/*
Random random = new Random();
int current = random.Next(1, 11);

do
{
    current = random.Next(1,11);

    if (current >= 8) continue;

    Console.WriteLine(current);
} while (current != 7);


/*
Random random = new Random();
int current = random.Next(1, 10);

while (current >= 3)
{
    Console.WriteLine(current);
    current = random.Next(1, 10);
}
Console.WriteLine($"Last number: {current}");

Random random = new Random();
int current =  0;

do
{
    current = random.Next(1, 11);
    Console.WriteLine(current);
} while (current != 7);


/*
for (int i = 1; i <= 100; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
       Console.WriteLine($"{i} - FizzBuzz"); 
    } else if (i % 3 == 0)
    {
        Console.WriteLine($"{i} - Fizz");
    } else if (i % 5 == 0)
    {
        Console.WriteLine($"{i} - Buzz");
    } else
    {
        Console.WriteLine(i);
    }

}

*/
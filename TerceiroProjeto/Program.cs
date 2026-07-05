using System.Reflection.Metadata;

string[] names = { "Alex", "Eddie", "David", "Michael"};
/* for (int i = names.Length - 1; i >= 0; i--)
{
    Console.WriteLine(names[i]);
}

for (int i = 0; i < names.Length; i++)
{
    Console.WriteLine(names[i]);
} */

for (int i = 0; i < names.Length; i++)
    if (names[i] == "David") names[i] = "Sammy";

foreach (var name in names) Console.WriteLine(name); 


/* for (int i = 0; i < 10; i++)
{
    Console.WriteLine(i);
    if (i == 7) break;
}


/* for (int i = 0; i < 10; i += 3)
{
    Console.WriteLine(i);
}

for (int j  = 10; j>=  0; j--)
{
    Console.WriteLine(j);
} */
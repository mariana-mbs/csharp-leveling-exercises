/*
string[] fraudulentOrderIDs = new string[3];

fraudulentOrderIDs[0] = "A123";
fraudulentOrderIDs[1] = "B456";
fraudulentOrderIDs[2] = "C789";
//fraudulentOrderIDs[4] = "D000";
*/

string[] fraudulentOrderIDs = [ "A123", "B456", "C789" ];

Console.WriteLine($"First: {fraudulentOrderIDs[0]}");
Console.WriteLine($"Second: {fraudulentOrderIDs[1]}");
Console.WriteLine($"Third: {fraudulentOrderIDs[2]}");

fraudulentOrderIDs[0] = "F000";

Console.WriteLine($"Reassign First: {fraudulentOrderIDs[0]}");

Console.WriteLine($"There are {fraudulentOrderIDs.Length} fraudulent orders to process.");

string[] names = ["Rowena", "Robin", "Bao"];
foreach (string name in names)
{
    Console.WriteLine(name);
}




/*
Random random = new Random();
int daysUntilExpiration = random.Next(12);
int discountPercentage = 10;


if ((daysUntilExpiration <= 10) && (daysUntilExpiration > 5))
{
   Console.WriteLine("Your subscription will expire soon. Renew now!");
} 
 
else if ((daysUntilExpiration <= 5) && (daysUntilExpiration > 1))
{
Console.WriteLine($"Your subscription expires in {daysUntilExpiration} days {discountPercentage}.");
Console.WriteLine("Renew now and save 10%.");
}

else if (daysUntilExpiration == 1)
{
Console.WriteLine("Your subscription expires within a day.");
Console.WriteLine("Renew now and save 20%.");
    }

else if (daysUntilExpiration == 0)
    {
Console.WriteLine("Your subscription has expired.");
    }


Random dice = new Random();

int roll1 = dice.Next(1, 7);
int roll2 = dice.Next(1, 7);
int roll3 = dice.Next(1, 7);

roll1 = 1;
roll2 = 1;
roll3 = 3;

int total = roll1 + roll2 + roll3;

Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");

if ((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
{
    if ((roll1 == roll2) && (roll2 == roll3))
    {
    Console.WriteLine("You rolled triples! +6 bonus to total!");
    total += 6;
    }
    else
    {
    Console.WriteLine("You rolled doubles! +2 bonus to total!");
    total += 2;
    }
}

if (total >= 16)
{
    Console.WriteLine("You win a new car!");
}

else if (total >=10)
{
    Console.WriteLine("You win a new laptop!"); 
}

else if (total == 7)
{
    Console.WriteLine("You win a trip!");
}

else
{
    Console.WriteLine("You win a kitten!");
}


string message = "The quick brown fox jumps over the lazy dog.";
bool result = message.Contains("dog");
Console.WriteLine(result);

if (message.Contains("fox"))
{
    Console.WriteLine("What does the fox say?");
}*/
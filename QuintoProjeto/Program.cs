Random random = new Random();
int heroHealth = 10;
int monsterHealth = 10;
int ataque = 0;

do
{
    // ataque do herói
    Console.WriteLine("Herói ataca: ");
    ataque = random.Next(1, 11);
    monsterHealth -= ataque;
    Console.WriteLine($"Herói atacou e monstro perdeu {ataque} pontos. Sua integridade é {monsterHealth}");

    if (monsterHealth >= 1)
    {
        // ataque monstro
        Console.WriteLine("Monstro ataca: ");
        ataque = random.Next(1,11);
        heroHealth -= ataque;
        Console.WriteLine($"Monstro atacou e herói perdeu {ataque} pontos. Sua integridade é {heroHealth}");
    }  
} while ((heroHealth > 0) && (monsterHealth > 0));

if ((heroHealth > 0) && (monsterHealth <= 0) )
{
    Console.WriteLine("Herói venceu!");

} else if ((monsterHealth > 0) && (heroHealth <= 0))
{
    Console.WriteLine("Monstro venceu!");
} 
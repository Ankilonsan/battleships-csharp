namespace Battleships;

class Program
{
    static void Main(string[] args)
    {
        Battlefield battlefield = new Battlefield();
        battlefield.ShipsPlacement();
        battlefield.Print();

        bool game = true;
        while (game)
        {
            Console.WriteLine("Where would you like to shoot");
            string square = Console.ReadLine();
            battlefield.ShootAt(square);
            battlefield.Print();

            if (battlefield.CheckVictory())
            {
                game = false;
            }
        }
    }
}

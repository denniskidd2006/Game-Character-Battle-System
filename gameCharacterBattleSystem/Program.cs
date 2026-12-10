using System.Security.Cryptography.X509Certificates;

namespace gameCharacterBattleSystem
{
    internal class Program
    {
        
        static void Main(string[] args)
        {

            BattleController controller;

            Console.WriteLine( );
            Manager man1 = new Manager();
            Knight andy = new Knight(0, 150, 10, 1, "andy");
            Archer mandy = new Archer(1, 1, 1, 1, "mandy");
            Mage randy = new Mage(2, 1, 1, 1, "randy");

            man1.addCharacter(andy);
            man1.addCharacter(mandy);
            man1.addCharacter(randy);

            Console.WriteLine(  man1.getCharacter(1));

            man1.printCharacters();

            Console.Clear();

            int key = 0;

            Console.WriteLine("choose your character to enter the battle");
            Console.WriteLine("enter '1' to choose " + man1.getCharacter(0).getName() +", the " + man1.getCharacter(0).getType());
            Console.WriteLine("enter '2' to choose " + man1.getCharacter(1).getName() + ", the " + man1.getCharacter(1).getType());
            Console.WriteLine("enter '3' to choose " + man1.getCharacter(2).getName() + ", the " + man1.getCharacter(2).getType());


            do
            {
                try
                {
                    key = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("enter a number between 1 and 3");
                }
            } while (key != 1 && key != 2 && key != 3 );

            key--;

            controller = new BattleController(man1.getCharacter(key));
            Console.Clear();
            while (controller.getBattling() == true)
            {
                
                controller.statReport();
                controller.playerTurn();
                Console.WriteLine();
            }


            Console.WriteLine(man1.getCharacter(key).getName());


        }
    }
}

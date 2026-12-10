using System.Security.Cryptography.X509Certificates;

namespace gameCharacterBattleSystem
{
    internal class Program
    {
        
        static void Main(string[] args)
        {

            Console.WriteLine( );
            Manager man1 = new Manager();
            Knight ben = new Knight(1, 1, 1, 1, "ben");
            
            man1.addCharacter( ben );

            Console.WriteLine(  man1.getCharacter(1));

            man1.printCharacters();
            

            
            Console.WriteLine(ben.shieldBash());

            Console.Clear();

        }
    }
}

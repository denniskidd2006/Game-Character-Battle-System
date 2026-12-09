using System.Security.Cryptography.X509Certificates;

namespace gameCharacterBattleSystem
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.WriteLine( );

            Knight ben = new Knight(1, 1, 1, 1, "ben");

            Console.WriteLine(ben.shieldBash());

            

        }
    }
}

using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
namespace gameCharacterBattleSystem
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            File.AppendAllText("startUp.txt", "");
            File.AppendAllText("loading.json", "");
            File.AppendAllText("loading2.json", "");
            File.AppendAllText("loading.3json", "");
            File.AppendAllText("score.txt", "");
            File.AppendAllText("battleLog.json", "");

            string test;

            int score = 0;

            interfaceData batData = new BattleData();

            BattleController controller;

           // Console.WriteLine( );
            Manager man1 = new Manager();
            Knight andy = new Knight(0, 150, 10, 1, "andy");
            Archer mandy = new Archer(1, 75, 20, 1, "mandy");
            Mage randy = new Mage(2, 100, 12, 1, "randy");

            bool quit=false;

            //File.WriteAllText("startUp.txt", "");
            string startUp = File.ReadAllText("startUp.txt");

            if (startUp == "start")
            {
                Console.WriteLine("a new game is made. press any key to continue");
                Console.ReadKey();

                


            }
            else
            {
                Console.WriteLine("carry on on from your last game");
                
                
                //File.WriteAllText("loading.json", test);
                string loaded = File.ReadAllText("loading.json");
                Character loadedCharacter = JsonSerializer.Deserialize<Knight>(loaded);
                andy.setHealth(loadedCharacter.getHealth());
                andy.setId(loadedCharacter.getId());

                loaded = File.ReadAllText("loading2.json");
                loadedCharacter = JsonSerializer.Deserialize<Archer>(loaded);
                mandy.setHealth(loadedCharacter.getHealth());
                mandy.setId(loadedCharacter.getId());

                loaded = File.ReadAllText("loading3.json");
                loadedCharacter = JsonSerializer.Deserialize<Mage>(loaded);
                randy.setHealth(loadedCharacter.getHealth());
                randy.setId(loadedCharacter.getId());

                loaded = File.ReadAllText("score.txt");
                score = int.Parse(loaded);

                Console.ReadKey();


            }

            File.WriteAllText("startUp.txt", "");


            if (andy.getHealth() > 0)
            {
                man1.addCharacter(andy);
            }
            if (mandy.getHealth() > 0)
            {
                man1.addCharacter(mandy);
            }
            if (randy.getHealth() > 0)
            {
                man1.addCharacter(randy);
            }

            Console.WriteLine(  man1.getCharacter(1));

            man1.printCharacters();

            Console.Clear();

            bool exitGame = false;

           

            Character tempChar = new Character(1,1,1,1 , "" ,"");

            
            //string test = JsonSerializer.Serialize(andy);
            //Console.WriteLine(test);
            

            //File.WriteAllText("loading.json", test);
            //string loaded = File.ReadAllText("loading.json");
           

            //Character loadedCharacter = JsonSerializer.Deserialize<Knight>(loaded);
            //Console.WriteLine(loadedCharacter.getType());

            //Console.ReadLine();

            while (exitGame ==false)
            {

                if (man1.getCharCount() == 0)
                {
                    Console.WriteLine("all characters have fought and faced defeat");
                    Console.WriteLine("together, you won " + score + " fights.");
                    exitGame = true;
                    break;
                }

                int key = 0;




                Console.WriteLine("current score: " + score);
                Console.WriteLine("choose your character to enter the battle");


                for (int i = 0; i < man1.getCharCount(); i++)
                {
                    Console.WriteLine("enter '" +(i+1)+ "' to choose " + man1.getCharacter(i).getName() + ", the " + man1.getCharacter(i).getType());
                    Console.WriteLine("current health:" + man1.getCharacter(i).getHealth());
                }
                Console.WriteLine();
                Console.WriteLine("enter " + (man1.getCharCount() + 1) + " to quit and start a new game");
                Console.WriteLine();
                Console.WriteLine("enter " + (man1.getCharCount() + 2) + " to search for characters by name");
                Console.WriteLine();
                Console.WriteLine("enter " + (man1.getCharCount() + 3) + " to display characters sorted by remaining health");



                //Console.WriteLine("enter '1' to choose " + man1.getCharacter(0).getName() + ", the " + man1.getCharacter(0).getType());
                //Console.WriteLine("current health:" + man1.getCharacter(0).getHealth());
                //Console.WriteLine();
                //Console.WriteLine("enter '2' to choose " + man1.getCharacter(1).getName() + ", the " + man1.getCharacter(1).getType());
                //Console.WriteLine("current health:" + man1.getCharacter(1).getHealth());
                //Console.WriteLine();
                //Console.WriteLine("enter '3' to choose " + man1.getCharacter(2).getName() + ", the " + man1.getCharacter(2).getType());
                //Console.WriteLine("current health:" + man1.getCharacter(2).getHealth());

                do
                {
                    try
                    {
                        key = int.Parse(Console.ReadLine());
                        if (key == man1.getCharCount() + 1)
                        {
                            exitGame = true;
                            quit = true;
                            break; 
                        }
                        else if (key == man1.getCharCount() + 2)
                        {
                            Console.WriteLine("enter the name of a character in the list");
                            string search = Console.ReadLine();
                            string searchSuccess;
                            bool success = false;
                            
                            for (int i = 0; i < man1.getCharCount(); i++)
                            {
                                if (man1.indexFind(i).getName() == search)
                                {
                                    success = true;
                                    searchSuccess = search;
                                    tempChar = man1.indexFind(i);
                                }
                            }
                            if (success == false)
                            {
                                Console.WriteLine("search failed");
                            }
                            else
                            {
                                Console.WriteLine();
                                man1.printACharacter(tempChar);
                            }

                            
                        }
                        else if (key == man1.getCharCount() + 3)
                        {
                            Character[] tempCharArray = new Character[man1.getCharCount()];
                            for (int i = 0; i < tempCharArray.Length; i++)
                            {
                                tempCharArray[i]=man1.indexFind(i);
                            }

                            man1.sortByHealth(tempCharArray);


                        }
                    }
                    catch
                    {
                        Console.WriteLine("enter a number between 1 and " + (man1.getCharCount()+3));
                    }
                } while (key<1 || key>man1.getCharCount());

                if (exitGame == true)
                {
                    break;
                }

                key--;

                controller = new BattleController(man1.getCharacter(key));
                Console.Clear();

                

                bool start=true;
                while (controller.getBattling() == true)
                {
                    if (start == true)
                    {
                        batData.setLog(batData.getLog() + "battle starting between " + man1.getCharacter(key).getName() + ", the " + man1.getCharacter(key).getType() + " and enemy " + controller.getEnemy().getType() +"\n");
                        start = false;
                    }

                    controller.statReport();
                    controller.playerTurn();
                    Console.WriteLine();

                    test = JsonSerializer.Serialize(andy);
                    File.WriteAllText("loading.json", test);
                    test = JsonSerializer.Serialize(mandy);
                    File.WriteAllText("loading2.json", test);
                    test = JsonSerializer.Serialize(randy);
                    File.WriteAllText("loading3.json", test);

                    //batData.setLog(batData.getLog() + "player health: " + man1.getCharacter(key).getHealth() + "\n");
                    //batData.setLog(batData.getLog() + "enemy health: " + controller.getEnemy().getHealth() + "\n");

                }

                Console.Clear();

                batData.setLog(batData.getLog() + controller.getBatLog());
                

                if (controller.getWon() == true)
                {
                    Console.WriteLine(man1.getCharacter(key).getName() + ", the " + man1.getCharacter(key).getType() + ", won the battle");
                    score++;
                    batData.setLog(batData.getLog() + "player won the round. current score: " + score + "\n");
                    batData.setLog(batData.getLog() + "" + "\n");

                    File.WriteAllText("score.txt", score.ToString());

                }
                else
                {
                    Console.WriteLine(man1.getCharacter(key).getName() + ", the " + man1.getCharacter(key).getType() + ", lost the battle");
                    
                    if (man1.getCharacter(key).getHealth() <= 0)
                    {

                        batData.setLog(batData.getLog() + "the battle was lost." + "\n");
                        batData.setLog(batData.getLog() + man1.getCharacter(key).getName() + ", the " + man1.getCharacter(key).getType() + " has been eliminated." + "\n");
                        batData.setLog(batData.getLog() + "" + "\n");

                        man1.removeCharacter(man1.getCharacter(key));
                        

                        for (int i = 0; i < man1.getCharCount(); i++)
                        {
                            man1.indexFind(i).setId(i);
                        }

                    }
                }



                batData.writeToFile();
                Console.WriteLine();
                Console.WriteLine("press any key to continue");
                Console.ReadKey();
                Console.Clear();
                

            }

            //if (quit == false)
            //{
                File.WriteAllText("startUp.txt", "start");
            //}
            



            //Console.WriteLine(man1.getCharacter(key).getName());


        }
    }
}

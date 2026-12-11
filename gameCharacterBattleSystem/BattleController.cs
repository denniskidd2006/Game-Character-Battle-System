using System;
using System.Collections.Generic;
using System.Text;

namespace gameCharacterBattleSystem
{
    public class BattleController
    {
        private Character enemy;

        Random rnd = new Random();
        int random;

        Character playerCharacter;

        int key;

        private bool battling=true;

        private bool won;

        private bool lost;

        private string batLog="";



        public BattleController(Character character)
        {
            playerCharacter = character;
            random = rnd.Next(0,3);
            switch (random)
            {
                case 0:
                    enemy = new Knight(1, 150, 10, 1, "enemy");
                    break;
                case 1:
                    
                    enemy = new Archer(1, 75, 20, 1, "enemy");
                    break;
                case 2:
                    
                    enemy = new Mage(1, 100, 12, 1, "enemy");
                    break;
            }
        }
        
        public void statReport()
        {
            Console.WriteLine( playerCharacter.getName() + ", your " + playerCharacter.getType() + "'s " + "health: " + playerCharacter.getHealth());
            Console.WriteLine(enemy.getName() + " " + enemy.getType() + "'s " + "health: " + enemy.getHealth());
        }

        public void playerTurn()
        {
            if (playerCharacter.getHealth() <= 0)
            {
                setLost(true);
                setBattling(false);
                return;
            }
            key = 0;
            Console.WriteLine("players turn");
            Console.WriteLine("enter '1' to attack");
            Console.WriteLine("enter '2' to defend");
            Console.WriteLine("enter '3' to use your special attack");
            Console.WriteLine("enter '4' to exit the battle");

            do
            {
                setBatLog(getBatLog() + "player health: " + playerCharacter.getHealth() + "\n");
                setBatLog(getBatLog() + "enemy health: " + enemy.getHealth() + "\n");

                try
                {
                    key = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("enter a number between 1 and 4");
                }
            } while (key != 1 && key != 2 && key != 3 && key != 4);

            switch (key)
            {
                case 1:
                    setBatLog(getBatLog()+"player performed an attack \n");
                    if (enemy.getDefend() == false) 
                    {
                        enemy.setHealth(enemy.getHealth() - playerCharacter.getAttack());
                    }
                    else
                    {
                        enemy.setHealth(enemy.getHealth() - (playerCharacter.getAttack()/2));
                        enemy.setDefend(false);
                    }              
                    break;
                case 2:
                    setBatLog(getBatLog() + "player chose to defend \n");
                    playerCharacter.setDefend(true);
                    break;
                case 3:
                    setBatLog(getBatLog() + "player performed a special attack \n");
                    switch (playerCharacter.getType())
                    {
                        case "Knight":
                            Knight knight = (Knight)playerCharacter;
                            if (enemy.getDefend() == false)
                            {
                                enemy.setHealth(enemy.getHealth() - knight.shieldBash());
                            }
                            else
                            {
                                enemy.setHealth(enemy.getHealth() - (knight.shieldBash()/2));
                                enemy.setDefend(false);
                            }
                                
                            break;
                        case "Archer":
                            Archer archer = (Archer)playerCharacter;
                            if (enemy.getDefend() == false)
                            {
                                enemy.setHealth(enemy.getHealth() - archer.powerShot());
                            }
                            else
                            {
                                enemy.setHealth(enemy.getHealth() - (archer.powerShot()/2));
                                enemy.setDefend(false) ;
                            }

                                
                            break;
                        case "Mage":
                            Mage mage = (Mage)playerCharacter;
                            mage.heal();
                            break;
                    }
                    break;
                case 4:
                    setBatLog(getBatLog() + "player quit the battle \n");
                    setBattling(false);
                    setLost(true);
                    return;
                    
            }

            if (enemy.getHealth() <= 0)
            {
                setBattling(false);
                setWon(true);
                return;
            }
            
            if (getBattling() == false)
            {
                return;
            }

            random = rnd.Next(0, 2);

            switch (random)
            {
                case 0:
                    if (playerCharacter.getDefend() == false)
                    {
                        playerCharacter.setHealth(playerCharacter.getHealth() - enemy.getAttack());
                    }
                    else
                    {
                        playerCharacter.setHealth(playerCharacter.getHealth() - (enemy.getAttack()/2));
                        playerCharacter.setDefend(false);
                    }    
                    Console.WriteLine("the enemy attacked");
                    setBatLog(getBatLog() + "the enemy attacked" + "\n");
                    break;
                case 1:
                    enemy.setDefend(true);
                    Console.WriteLine("the enemy is defending");
                    setBatLog(getBatLog() + "the enemy defended" + "\n");
                    break;
            }

            

        }

        


        public bool getBattling()
        {
            return battling;
        }

        public void setBattling(bool BATTLING)
        {
            battling = BATTLING;
        }

        public bool getWon()
        {
            return won;
        }

        public void setWon(bool WON)
        {
            won = WON;
        }

        public bool getLost()
        {
            return lost;
        }

        public void setLost(bool LOST)
        {
            lost = LOST;
        }

        public string getBatLog()
        {
            return batLog;
        }

        public void setBatLog(string BATLOG)
        {
            batLog = BATLOG;
        }

        public  Character getEnemy()
        {
            return enemy;
        }

    }
}

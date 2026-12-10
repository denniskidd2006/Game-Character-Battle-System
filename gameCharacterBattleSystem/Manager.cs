using System;
using System.Collections.Generic;
using System.Text;

namespace gameCharacterBattleSystem
{
    public class Manager 
    {

        private List<Character> characterList = new List<Character>();

        

        public void addCharacter(Character character)
        {
            characterList.Add(character);
        }

        public void removeCharacter(Character character)
        {
            characterList.Remove(character);
        }

        public Character getCharacter(int ID)
        {
            int i=0;
            for ( i = 0; i < characterList.Count; i++)
            {
                if (characterList[i].getId() == ID)
                {
                    break;
                }
                
            }

            if (i >= characterList.Count)
            {
                return null;
            }

            if (characterList[i].getId() == ID)
            {
                return characterList[i];
            }
            else
            {
                return null;
            }
            
            
        }

        public int getCharCount()
        {
            return characterList.Count;
        }

        public Character indexFind(int i)
        {
            return characterList[i];
        }

        public void printACharacter(Character CHARACTER)
        {
            Console.WriteLine("ID: " + CHARACTER.getId());
            Console.WriteLine("Attack: " + CHARACTER.getAttack());
            Console.WriteLine("Health: " + CHARACTER.getHealth());
            Console.WriteLine("Defence: " + CHARACTER.getDef());
            Console.WriteLine("Name: " + CHARACTER.getName());
            Console.WriteLine("Type: " + CHARACTER.getType());
        }

        public void printCharacters()
        {
           
            for (int i = 0;i < characterList.Count; i++)
            {
                Console.WriteLine(characterList[i].getId());
                Console.WriteLine(characterList[i].getAttack());
                Console.WriteLine(characterList[i].getHealth());
                Console.WriteLine(characterList[i].getDef());
                Console.WriteLine(characterList[i].getName());
                Console.WriteLine(characterList[i].getType());
                Console.WriteLine();
            }
        }

        public void sortByHealth(Character[] tempCharacters)
        {
            for (int i = 0; i < tempCharacters.Length; i++)
            {
                for (int j = 0; j < tempCharacters.Length-1; j++)
                {
                    if (tempCharacters[j].getHealth() < tempCharacters[j+1].getHealth())
                    {
                        Character temp = tempCharacters[j + 1];
                        tempCharacters[j+1] = tempCharacters[j];
                        tempCharacters[j] = temp;
                    }
                    
                }
            }
            for (int i = 0; i < tempCharacters.Length; i++)
            {
                Console.WriteLine(tempCharacters[i].getName() + " " + tempCharacters[i].getHealth());
            }



        }

    }
}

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

    }
}

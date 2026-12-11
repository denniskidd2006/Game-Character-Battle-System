using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace gameCharacterBattleSystem
{
    internal class Mage : Character
    {
        int maxHealth;

        public Mage(int ID, int HEALTH, int ATTACK, int DEF, string NAME) : base(ID, HEALTH, ATTACK, DEF, NAME, "Mage")
        {
            maxHealth = HEALTH;
        }

        public Mage()
        {

        }

        public void heal()
        {
            if (getHealth() + (maxHealth / 5) <= maxHealth)
            {
                setHealth(getHealth() + maxHealth / 5);
            }
            else
            {
                setHealth(maxHealth);
            }
            
        }

    }
}

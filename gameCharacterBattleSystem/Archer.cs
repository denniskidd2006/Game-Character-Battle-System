using System;
using System.Collections.Generic;
using System.Text;

namespace gameCharacterBattleSystem
{
    internal class Archer : Character
    {

        public Archer(int ID, int HEALTH, int ATTACK, int DEF, string NAME) : base(ID, HEALTH, ATTACK, DEF, NAME, "Archer")
        {

        }
        public Archer()
        {

        }

        public int powerShot()
        {
            return (getAttack() * 2);
        }

    }
}

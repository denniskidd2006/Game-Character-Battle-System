using System;
using System.Collections.Generic;
using System.Text;

namespace gameCharacterBattleSystem
{
    public class Knight : Character
    {

        public Knight(int ID, int HEALTH, int ATTACK, int DEF, string NAME) : base (ID, HEALTH, ATTACK, DEF , NAME, "Knight")
        {

        }

        public Knight()
        {

        }

        public int shieldBash()
        {
            return getAttack() * 2;
        }
        
    }
}

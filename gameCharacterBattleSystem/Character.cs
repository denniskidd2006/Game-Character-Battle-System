using System;
using System.Collections.Generic;
using System.Text;

namespace gameCharacterBattleSystem
{
    public class Character
    {
        private int id, health, attack, defence;
        private string name, type;
        private bool defend=false;

        



        public int getId()
        {
            return id;
        }

        public void setId(int ID)
        {
            id = ID;
        }

        public int getHealth()
        {
            return health;
        }

        public void setHealth(int HEALTH)
        {
            health = HEALTH;    
        }

        public int getAttack()
        {
            return attack;
        }

        public void setAttack(int ATTACK)
        {
            attack = ATTACK;
        }

        public int getDef()
        {
            return defence;
        }

        public void setDef(int DEF)
        {
            defence = DEF;
        }

        public string getName()
        {
            return name;
        }

        public void setName(string NAME)
        {
            name = NAME;
        }

        public string getType()
        {
            return type;
        }

        public void setType(string TYPE)
        {
            type = TYPE;
        }

        public bool getDefend()
        {
            return defend;
        }

        public void setDefend(bool DEFEND)
        {
            defend = DEFEND;
        }

        public int healthCopy
        {
            get
            {
                return health;
            }
            set
            {
                health = value;
            }
        }
        public int attackCopy
        {
            get
            {
                return attack;
            }
            set
            {
                attack = value;
            }
        }
        public int defenceCopy
        {
            get
            {
                return defence;
            }
            set
            {
                defence = value;
            }
        }
        public int idCopy
        {
            get
            {
                return id;
            }
            set
            {
                id = value;
            }
        }

        public string nameCopy
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public string typeCopy
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }


        public Character()
        {

        }


        public Character (int ID, int HEALTH, int ATTACK, int DEF, string NAME, string TYPE)
        {
            id = ID;
            health = HEALTH;
            attack = ATTACK;
            defence = DEF;
            name = NAME;
            type = TYPE;

        }




    }
}

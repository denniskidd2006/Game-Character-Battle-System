using System;
using System.Collections.Generic;
using System.Text;

namespace gameCharacterBattleSystem
{
    public class BattleData : interfaceData
    {
        private string battleLog="";
        public BattleData() 
        {
            File.AppendAllText("battleLog.txt", "");

            File.WriteAllText("battleLog.txt", "");
        }

        public void setLog(string log)
        {
            battleLog = log;
        }

        public string getLog()
        {
            return battleLog;
        }

        public void writeToFile()
        {
            File.WriteAllText("battleLog.txt", getLog());
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    public class IntelligenceReportState : FiniteGameState
    {
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);
            r.Print(2, 16, "Race      Technology  Aggressiveness", RLColor.White);
            string Line = ((char)196).ToString();
            r.Print(2, 17, Line + Line + Line + Line, RLColor.White);
            r.Print(12, 17, Line + Line + Line + Line + Line + Line + Line + Line + Line + Line, RLColor.White);
            r.Print(24, 17, Line + Line + Line + Line + Line + Line + Line + Line + Line + Line + Line + Line + Line + Line, RLColor.White);

            for (int i = 0; i < 3; i++)
            {
                r.Print(2, 19 + i, GameData.Races[GameData.EnemiesInfo[i].EnemyIndex].name, GameData.PlayerColors[i + 3]);
                r.Print(16, 19 + i, GameData.Races[GameData.EnemiesInfo[i].EnemyIndex].technology.ToString(), GameData.PlayerColors[i + 3]);
                r.Print(30, 19 + i, GameData.Races[GameData.EnemiesInfo[i].EnemyIndex].aggressiveness.ToString(), GameData.PlayerColors[i + 3]);
            }
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.MainGameLoop;
            stateChanged = true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    public class PlayerNamesState : FiniteGameState  
    {
        public override void Render(RLRootConsole r)
        {
            int curLineNum = 5;
            r.Clear();
            r.Print(11, 5, "GALACTIC EMPIRE II", RLColor.LightBlue);


            for (int i = 0; i < GameData.Names.Count; i++)
            {
                curLineNum = curLineNum + 5; // start on line 10.

                r.Print(7, curLineNum, "Name " + GameData.GetTitleForPlayerIndex(i, 1) + ".", RLColor.White);
                r.Print(7, curLineNum + 2, GameData.GetTitleForPlayerIndex(i, 2) + "? " + GameData.Names[i], RLColor.White);
            }

            curLineNum = curLineNum + 5; // increment before printing current line.

            r.Print(7, curLineNum, "Name " + GameData.GetTitleForPlayerIndex((GameData.CurrentPlayer - 1), 1) + ".", RLColor.White);
            r.Print(7, curLineNum + 2, GameData.GetTitleForPlayerIndex((GameData.CurrentPlayer - 1), 2) + "? " + GameData.InputSB.ToString(), RLColor.White);

            //r.Print(7, 10 + ((GameData.CurrentPlayer - 1) * 2), GameData.GetTitleForPlayerIndex(GameData.CurrentPlayer - 1, 1), RLColor.White);


            //  if (GameData.CurrentPlayer > 0)

            //   {

            //   }
            //  r.Print(7, 10, $"PlayerNames", RLColor.White);
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.PlayerNames;
            stateChanged = false;
            if (((int)key.Key > 82 && (int)key.Key < 109) || (int)key.Key == 53 || (int)key.Key == 49 || (int)key.Key == 82) // limit keys alphanum and special keys.
            {
                if ((int)key.Key == 53)
                {
                    GameData.HandleBackspace();
                }
                else if ((int)key.Key == 49 || (int)key.Key == 82)
                {
                    // enter key
                    // see if there are any more names we need to gather....
                    GameData.Names.Add(GameData.InputSB.ToString());
                    GameData.ClearInputSB();
                    if (GameData.CurrentPlayer == GameData.NumberOfPlayers)
                    {
                        // got all names
                        GameData.InputSB.Append("6"); // seed the value for next mode (number of worlds - cannot be less than number of players)
                        nextState = States.NumberOfWorlds;
                        stateChanged = true;
                        GameData.CurrentPlayer = 1; // back to player 1
                    }
                    else
                    {
                        GameData.ClearInputSB();
                        GameData.CurrentPlayer++;
                    }
                }
                else
                {
                    GameData.InputSB.Append(key.Key);
                }
            }
        }
    }
}

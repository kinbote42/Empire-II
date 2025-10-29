using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class NumberOfWorldsState : FiniteGameState
    {
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            r.Print(11, 5, "GALACTIC EMPIRE II", RLColor.LightBlue);
            r.Print(8, 10, $"How Many Worlds (6-26) " + GameData.InputSB.ToString(), RLColor.White);
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            // ==============================
            nextState = States.NumberOfWorlds;
            stateChanged = false;
            if (((int)key.Key > 108 && (int)key.Key < 119) || (int)key.Key == 53 || (int)key.Key == 49 || (int)key.Key == 82)
            {
                if ((int)key.Key == 53)
                {
                    GameData.HandleBackspace();
                }
                else if ((int)key.Key == 49 || (int)key.Key == 82) // enter key
                {
                    bool reset = false;
                    if (Int32.TryParse(GameData.InputSB.ToString(), out GameData.NumberOfWorlds))
                    {
                        if (GameData.NumberOfWorlds < 6 || GameData.NumberOfWorlds > GameData.MaxWorlds)
                        {
                            reset = true; // not a valid number - reset.
                        }
                        else
                        { // move on...
                            GameData.ClearInputSB();
                            GameData.SetUpPlanets();

                            nextState = States.IntelligenceSelection;
                            stateChanged = true;
                        }
                    }
                    else
                    {
                        reset = true;// not a valid number - reset.
                    }

                    if (reset)
                    {
                        GameData.ErrorSound.Play();
                        GameData.ClearInputSB();
                        GameData.NumberOfWorlds = 6;
                        GameData.InputSB.Append(GameData.NumberOfWorlds.ToString());
                    }
                }
                else
                {
                    GameData.InputSB.Append((int)key.Key - 109);
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class MapPreviewState : FiniteGameState
    {
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);
            r.Print(6, 16, "Would You Like Another Map?", RLColor.White);
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.MapPreview;
            stateChanged = false;
            if ((int)key.Key == 107 || (int)key.Key == 96)
            {
                // Y or N pressed
                if ((int)key.Key == 107)
                {
                    GameData.SetUpPlanets();
                }
                else
                {
                    // N pressed - go to main game
                    nextState = States.MainGameLoop;
                    stateChanged = true;
                }
            }
            else
            {
                GameData.ErrorSound.Play();
            }
        }
    }
}

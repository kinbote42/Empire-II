using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class BuildShipsState : FiniteGameState
    {
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);

            r.Print(2, 18, GameData.BuildRace[GameData.BuildRaceIndex], RLColor.White);

            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.BuildShipState;
            stateChanged = false;

            GameData.BuildRaceIndex++;
            if (GameData.BuildRaceIndex > GameData.BuildRace.Count - 1)
            {
                nextState = States.MainGameLoop;
                stateChanged = true;
            }
            else
            {
                GameData.BuildSound.Play();
            }
        }
    }
}

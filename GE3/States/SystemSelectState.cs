using System;
using RLNET;

namespace GE3.States
{
    class SystemSelectState : FiniteGameState
    {
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            r.SetBackColor(0, 0, 40, 40, RLColor.Gray);
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);

            r.Print(5, 17, $"Starbase { GameData.Ships[GameData.StarbaseIndex[GameData.StarbaseBuildIndex]].bays[GameData.StarbaseBay[GameData.StarbaseBuildIndex]] - 200 } has been completed.", RLColor.White);
            r.Print(7, 19, "Place it in which system?", RLColor.White);

            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.SystemSelectState;
            stateChanged = false;

            if ((int)key.Key > 82 && (int)key.Key < (GameData.NumberOfWorlds + 83))
            {
                // see if system selected belongs to player.
                if (GameData.Planets[(int)key.Key - 83].Owner == GameData.Planets[GameData.Ships[GameData.StarbaseIndex[GameData.StarbaseBuildIndex]].system].Owner)
                {
                    // add the new ship (starbase) here?
                    bool found_ship = false;
                    int found_index = -1;
                    // look for an existing dead ship
                    for (int j = 0; j < GameData.Ships.Count; j++)
                    {
                        if (GameData.Ships[j].alive == false)
                        {
                            found_ship = true;
                            found_index = j;
                        }
                    }

                    if (found_ship)
                    {
                        // reset ALL things here.
                        GameData.Ships[found_index].alive = true;
                        GameData.Ships[found_index].system = (int)key.Key - 83;
                        GameData.Ships[found_index].index = GameData.Ships[GameData.StarbaseIndex[GameData.StarbaseBuildIndex]].bays[GameData.StarbaseBay[GameData.StarbaseBuildIndex]] - 202 + 41;

                        for (int k = 0; k < 8; k++)
                        {
                            GameData.Ships[found_index].systems[k] = 0; // the damage each system has taken.
                        }

                        for (int k = 0; k < 3; k++)
                        {
                            GameData.Ships[found_index].bays[k] = -1; // the ships in each bay
                            GameData.Ships[found_index].bayperc[k] = 0; // the percentage complete for each bay.
                        }
                        GameData.Ships[found_index].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(40) + 3));
                    }
                    else
                    {
                        GameData.Ships.Add(new Ship { index = GameData.Ships[GameData.StarbaseIndex[GameData.StarbaseBuildIndex]].bays[GameData.StarbaseBay[GameData.StarbaseBuildIndex]] - 202 + 41, system = (int)key.Key - 83, alive = true });
                        GameData.Ships[GameData.Ships.Count - 1].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(40) + 3));
                    }

                    GameData.Ships[GameData.StarbaseIndex[GameData.StarbaseBuildIndex]].bays[GameData.StarbaseBay[GameData.StarbaseBuildIndex]] = -1;

                    // increase number of ships in planet here.

                    GameData.StarbaseBuildIndex += 1;
                    if (GameData.StarbaseBuildIndex > GameData.StarbaseIndex.Count -1)
                    {
                        // placed all the starbases
                        if (GameData.BuildRace.Count > 0)
                        {
                            nextState = States.BuildShipState;
                        }
                        else
                        {
                            nextState = States.MainGameLoop;
                        }
                        stateChanged = true;
                    }
                    else
                    {
                        // more to do.
                    }
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    public class MainGameLoopState :FiniteGameState
    {
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);
            r.Print(2, 15, "Admiral ", RLColor.White);
            r.Print(10, 15, $"{GameData.Names[GameData.CurrentPlayer - 1]}", GameData.PlayerColors[GameData.CurrentPlayer - 1]);
            r.Print(10 + GameData.Names[GameData.CurrentPlayer - 1].Length, 15, ", your orders sir?", RLColor.White);
            r.Print(11, 17, "d) Deploy ships", RLColor.White);
            r.Print(11, 18, "r) Review systems & ships", RLColor.White);
            r.Print(11, 19, "f) Fleet review", RLColor.White);
            r.Print(11, 20, "s) Starbase operations", RLColor.White);
            r.Print(11, 21, "i) Intelligence report", RLColor.White);
            r.Print(11, 22, "n) Nothing", RLColor.White);
            r.Print(11, 23, "q) End Game", RLColor.White);
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.MainGameLoop;
            stateChanged = false;

            if ((int)key.Key == 86)
            {
                nextState = States.DeployState;
                stateChanged = true;
            }

            if ((int)key.Key == 88)
            {
                if (GameData.ShipsOrBasesForPlayer == null)
                {
                    GameData.ShipsOrBasesForPlayer = new List<Ship>();
                }
                GameData.ShipsOrBasesForPlayer.Clear();
                for (int i = 0; i < GameData.Ships.Count - 1; i++)
                {
                    if (GameData.Planets[GameData.Ships[i].system].Owner == GameData.CurrentPlayer  - 1)
                    {
                        GameData.ShipsOrBasesForPlayer.Add(GameData.Ships[i]);
                    }
                }
                nextState = States.FleetReviewState;
                stateChanged = true;
            }

            if ((int)key.Key == 91)
            {
                nextState = States.IntelligenceReportState;
                stateChanged = true;
            }

            if ((int)key.Key == 96)
            {
                // nothing
                GameData.CurrentPlayer += 1;
                if (GameData.CurrentPlayer > GameData.NumberOfPlayers)
                {
                    // =================================
                    // end of game turn processing here.
                    // =================================
                    // update the movement objects, advancing them.
                    for (int m_index = GameData.Movements.Count - 1; m_index > -1; m_index--)
                    {
                        GameData.Movements[m_index].NumTurns--;
                        if (GameData.Movements[m_index].NumTurns < 0)
                        {
                            GameData.Movements[m_index].NumTurns = 0;
                        }
                    }

                    // add any computer moves here. - these are made instantaneous (NumTurns = 0)

                    int testMove = 0;

                    if (testMove == 1)
                    {
                        Movement m = new Movement();
                        int attacker = 3;  // 0 based

                        //m.Destination = 0; // force attack on player 1
                        m.Destination = 4; // force attack on player 5

                        for (int i=0; i<GameData.Planets.Count; i++)
                        {
                            if (GameData.Planets[i].Owner == attacker)
                            {
                                m.Origin = i;
                                break;
                            }
                        }

                        m.NumTurns = 0;
                        m.Owner = attacker;
                        // select ships at random to add.

                        //m.FleetIndices // do we even want to use this?
                        for (int j = 0; j < GameData.Ships.Count; j++)
                        {
                            if (GameData.Ships[j].system > -1)
                            {
                                if (GameData.Planets[GameData.Ships[j].system].Owner == attacker) 
                                {
                                    if (m.FleetIndices == null)
                                    {
                                        m.FleetIndices = new List<int>();
                                    }
                                    if (GameData.Ships[j].index < 200)
                                    {
                                        m.FleetIndices.Add(j); // store the index into the ships array for this ship.
                                    }
                                }
                            }
                        }

                        GameData.Movements.Add(m);
                    }

                    nextState = States.EndOfTurn;
                    stateChanged = true;
                }
            }

            if ((int)key.Key == 99)
            {
                // quit
            }

            if ((int)key.Key == 100)
            {
                nextState = States.SystemReviewState;
                stateChanged = true;
            }

            if ((int)key.Key == 101)
            {
                if (GameData.ShipsOrBasesForPlayer == null)
                {
                    GameData.ShipsOrBasesForPlayer = new List<Ship>();
                }
                GameData.ShipsOrBasesForPlayer.Clear();
                for (int i = 0; i < GameData.Ships.Count; i++)
                {
                    if (GameData.Planets[GameData.Ships[i].system].Owner == GameData.CurrentPlayer - 1)
                    {
                        if (GameData.GetShipTypeIndexForIndex(GameData.Ships[i].index) == 5)
                        {
                            // starbase - add it.
                            GameData.ShipsOrBasesForPlayer.Add(GameData.Ships[i]);
                        }
                    }
                }

                // build list of all ships that could be built.
                if (GameData.ShipsAvailableToBuild == null)
                {
                    GameData.ShipsAvailableToBuild = new List<int>();
                }
                GameData.ShipsAvailableToBuild.Clear();

                int startPos = ((GameData.CurrentPlayer - 1) * 45);  // 40
//                startPos = startPos + (GameData.CurrentPlayer - 1
                bool foundShip = false;
                List<int> starbasesFound = null;

                // regular ships
                for (int i = startPos; i < startPos + 40; i++)
                {
                    foundShip = false;
                    // remove ships that are already built...
                    for (int s_ind = 0; s_ind < GameData.Ships.Count-1;s_ind++)
                    {
                        if (GameData.Ships[s_ind].index == i)
                        {
                            foundShip = true;
                        }
                    }

                    if (!foundShip)
                    {
                        // see if this is in a bay somewhere.      
                        for (int s_ind = 0; s_ind < GameData.Ships.Count - 1; s_ind++)
                        {
                            if (GameData.IsShipStarbase(GameData.Ships[s_ind].index))
                            { 
                                if (GameData.Planets[GameData.Ships[s_ind].system].Owner == GameData.CurrentPlayer - 1)
                                {
                                    if (starbasesFound == null)
                                    {
                                        starbasesFound = new List<int>();
                                    }

                                    if (!starbasesFound.Contains(GameData.Ships[s_ind].index))
                                    {
                                        starbasesFound.Add(GameData.Ships[s_ind].index);
                                    }

                                    // check bays.
                                    for (int b_ind = 0; b_ind < 3; b_ind++)
                                    {
                                        if (GameData.Ships[s_ind].bays[b_ind] == i)
                                        {
                                            foundShip = true;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (!foundShip)
                    {
                        int adj_i = i;
                        if (adj_i > 88)
                        {
                            adj_i -= 5;
                        }
                        if (adj_i > 44)
                        {
                            adj_i -= 5;
                        }
                        GameData.ShipsAvailableToBuild.Add(adj_i);
                    }
                }

                // ===============
                //  add starbases
                // ===============
                int st_base_index = 39; // index for player 1

                if (GameData.CurrentPlayer == 2)
                {
                    st_base_index = 84;
                }
                if (GameData.CurrentPlayer == 3)
                {
                    st_base_index = 129;
                }

                if (starbasesFound == null)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        GameData.ShipsAvailableToBuild.Add((i + 1) * -1);
                    }
                }
                else
                {
                    bool sb_found = false;
                    for (int i = 0; i < 5; i++)
                    {
                        sb_found = false;
                        for (int s = 0; s < starbasesFound.Count; s++)
                        {
                            if (st_base_index + i + 1 == starbasesFound[s])
                            {
                                sb_found = true;
                            }
                        }

                        if (!sb_found)
                        {
                            // check for starbases being made...
                            for (int s_ind = 0; s_ind < GameData.Ships.Count - 1; s_ind++)
                            {
                                if (GameData.IsShipStarbase(GameData.Ships[s_ind].index))
                                {
                                    if (GameData.Planets[GameData.Ships[s_ind].system].Owner == GameData.CurrentPlayer - 1)
                                    {
                                        // check bays.
                                        for (int b_ind = 0; b_ind < 3; b_ind++)
                                        {
                                            if (GameData.Ships[s_ind].bays[b_ind] == 201 + i) // starbases start at 200. // i is 0 based so need to add 1
                                            {
                                                sb_found = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        if (!sb_found)
                        {
                            GameData.ShipsAvailableToBuild.Add((i + 1) * -1);
                        }
                    }


                    
                }

                nextState = States.StarbaseOpsState;
                stateChanged = true;    
            }
        }
    }
}

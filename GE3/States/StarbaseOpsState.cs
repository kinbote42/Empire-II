using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class StarbaseOpsState : FiniteGameState
    {
        int s_index = 0;
        int as_index = 0;
        int whichBay = 0;
        int[] prevBayIndex = { -1, -1, -1 };
        int[] prevBaySlot = { -1, -1, -1 };
        bool showShipNames = false;

        public override void Render(RLRootConsole r)
        {
            r.Clear();
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);

            if (GameData.ShipsOrBasesForPlayer.Count == 0)
            {
                r.Print(8, 16, "We have no starbases. (!?)", RLColor.White);
            }
            else
            {
                int starbase_num = s_index + 1;  
                starbase_num = GameData.ShipsOrBasesForPlayer[s_index].index;
                
                if (starbase_num > 129)
                {
                    starbase_num -= 129;
                }
                if (starbase_num > 84)
                {
                    starbase_num -= 84;
                }
                if (starbase_num > 39)
                {
                    starbase_num -= 39;
                }
                r.Print(15, 14, $"Starbase {starbase_num} - {Convert.ToChar(GameData.ShipsOrBasesForPlayer[s_index].system + 97)}", RLColor.White);
                r.Print(3, 16, $"Dilithium: {GameData.ShipsOrBasesForPlayer[s_index].dilithium}        Tritanium: {GameData.ShipsOrBasesForPlayer[s_index].tritanium}", RLColor.White);
                string shipName = "(empty)";
                string shipPerc = "0";

                // work on navigating through starbases...  get the right title for each one too.
                if (GameData.ShipsOrBasesForPlayer[s_index].bays[0] != -1)
                {
                    if (GameData.ShipsOrBasesForPlayer[s_index].bays[0] > 200)
                    {
                        shipName = "Starbase " + (GameData.ShipsOrBasesForPlayer[s_index].bays[0] - 200).ToString();
                    }
                    else
                    {
                        shipName = GameData.ShipNames[GameData.ShipsOrBasesForPlayer[s_index].bays[0]];
                    }
                    shipPerc = GameData.ShipsOrBasesForPlayer[s_index].bayperc[0].ToString();
                }
                r.Print(8, 18, $"Bay 1: {shipName}", RLColor.White);
                r.Print(29, 18, $" - {shipPerc}%", RLColor.White);

                shipName = "(empty)";
                shipPerc = "0";
                if (GameData.ShipsOrBasesForPlayer[s_index].bays[1] != -1)
                {
                    if (GameData.ShipsOrBasesForPlayer[s_index].bays[1] > 200)
                    {
                        shipName = "Starbase " + (GameData.ShipsOrBasesForPlayer[s_index].bays[1] - 200).ToString();
                    }
                    else
                    {
                        shipName = GameData.ShipNames[GameData.ShipsOrBasesForPlayer[s_index].bays[1]];
                    }
                    shipPerc = GameData.ShipsOrBasesForPlayer[s_index].bayperc[1].ToString();
                }
                r.Print(8, 19, $"Bay 2: {shipName}", RLColor.White);
                r.Print(29, 19, $" - {shipPerc}%", RLColor.White);

                shipName = "(empty)";
                shipPerc = "0";
                if (GameData.ShipsOrBasesForPlayer[s_index].bays[2] != -1)
                {
                    if (GameData.ShipsOrBasesForPlayer[s_index].bays[2] > 200)
                    {
                        shipName = "Starbase " + (GameData.ShipsOrBasesForPlayer[s_index].bays[2] - 200).ToString();
                    }
                    else
                    {
                        shipName = GameData.ShipNames[GameData.ShipsOrBasesForPlayer[s_index].bays[2]];
                    }
                    shipPerc = GameData.ShipsOrBasesForPlayer[s_index].bayperc[2].ToString();
                }
                r.Print(8, 20, $"Bay 3: {shipName}", RLColor.White);
                r.Print(29, 20, $" - {shipPerc}%", RLColor.White);
            }

            if (showShipNames)
            {
                int adjShipIndex = GameData.ShipsAvailableToBuild[as_index];
                if (adjShipIndex < 0)
                {
                    // starbase
                    r.Print(8, 22, $"Starbase {Math.Abs(adjShipIndex)} - Starbase", RLColor.White);
                }
                else
                {
                    if (adjShipIndex > 79)
                    {
                        adjShipIndex += 5;
                    }
                    if (adjShipIndex > 39)
                    {
                        adjShipIndex += 5;
                    }
                    r.Print(8, 22, $"{GameData.ShipNames[GameData.ShipsAvailableToBuild[as_index]]} - {GameData.GetShipTypeForIndex(adjShipIndex)}", RLColor.White);
                }
            }
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.StarbaseOpsState;
            stateChanged = true;

            if (GameData.ShipsOrBasesForPlayer.Count == 0)
            {
                as_index = 0;
                s_index = 0;
                showShipNames = false;  
                nextState = States.MainGameLoop;
                stateChanged = true;
            }
            else
            {
                if ((int)key.Key == 50) // escape key
                {
                    if (showShipNames)
                    {
                        showShipNames = false;
                    }
                    else
                    {
                        as_index = 0;
                        s_index = 0;
                        nextState = States.MainGameLoop;
                        stateChanged = true;
                    }
                }

                if (showShipNames)
                {
                    // ship submenu
                    if ((int)key.Key == 48)
                    {
                        as_index++;
                        if (as_index > GameData.ShipsAvailableToBuild.Count - 1)
                        {
                            as_index = 0;
                        }
                    }

                    if ((int)key.Key == 47)
                    {
                        as_index--;
                        if (as_index < 0)
                        {
                            as_index = GameData.ShipsAvailableToBuild.Count - 1;
                        }
                    }

                    if ((int)key.Key == 49 || (int)key.Key == 82) // enter key
                    {
                        if (GameData.ShipsAvailableToBuild[as_index] > 0)
                        {
                            GameData.ShipsOrBasesForPlayer[s_index].bays[whichBay - 1] = GameData.ShipsAvailableToBuild[as_index];
                            int shipIndexToRemove = GameData.ShipsAvailableToBuild[as_index];
                            if (prevBayIndex[whichBay - 1] != -1)
                            {
                                // have a ship to add back.
                                if (prevBayIndex[whichBay - 1] > 200)
                                {
                                    // starbase fenangling code
                                    GameData.ShipsAvailableToBuild.Insert(prevBaySlot[whichBay - 1], (prevBayIndex[whichBay - 1] - 200) * -1);
                                }
                                else
                                {
                                    GameData.ShipsAvailableToBuild.Insert(prevBaySlot[whichBay - 1], prevBayIndex[whichBay - 1]);
                                }
                            }
                            prevBaySlot[whichBay - 1] = as_index;
                            GameData.ShipsAvailableToBuild.Remove(shipIndexToRemove);
                        }
                        else
                        {
                            // starbase
                            int whichBase = GameData.ShipsAvailableToBuild[as_index] * -1;
                            int shipIndexToRemove = GameData.ShipsAvailableToBuild[as_index];
                            GameData.ShipsOrBasesForPlayer[s_index].bays[whichBay - 1] = whichBase + 200;
                            if (prevBayIndex[whichBay - 1] != -1)
                            {
                                // have a ship to add back.
                                if (prevBayIndex[whichBay - 1] > 200)
                                {
                                    // starbase fenangling code
                                    GameData.ShipsAvailableToBuild.Insert(prevBaySlot[whichBay - 1], (prevBayIndex[whichBay - 1] - 200) * -1);
                                }
                                else
                                {
                                    GameData.ShipsAvailableToBuild.Insert(prevBaySlot[whichBay - 1], prevBayIndex[whichBay - 1]);
                                }
                            }
                            prevBaySlot[whichBay - 1] = as_index;
                            GameData.ShipsAvailableToBuild.Remove(shipIndexToRemove);
                        }
                        showShipNames = false;
                        as_index = 0;
                    }
                }
                else
                {
                    // main starbase screen - arrows scroll through avilable starbases.
                    if ((int)key.Key == 48)
                    {
                        s_index++;
                        if (s_index > GameData.ShipsOrBasesForPlayer.Count - 1)
                        {
                            s_index = 0;
                        }
                    }

                    if ((int)key.Key == 47)
                    {
                        s_index--;
                        if (s_index < 0)
                        {
                            s_index = GameData.ShipsOrBasesForPlayer.Count - 1;
                        }
                    }
                }

                if ((int)key.Key > 109 && (int)key.Key < 113) // 1, 2 or 3.
                {
                    whichBay = (int)key.Key - 109;

                    if (GameData.ShipsOrBasesForPlayer[s_index].bayperc[whichBay - 1] == 0)
                    {
                        // construction has not started yet.
                        if (GameData.ShipsOrBasesForPlayer[s_index].bays[whichBay - 1] != -1)
                        {
                            prevBayIndex[whichBay - 1] = GameData.ShipsOrBasesForPlayer[s_index].bays[whichBay - 1];
                        }
                        showShipNames = true;
                    }


                   // nextState = States.MainGameLoop;
                   // stateChanged = true;
                    //GameData.InputSB.Append((int)key.Key - 109);
                }
            }
        }
    }
}

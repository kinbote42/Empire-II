using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class SystemReviewState : FiniteGameState
    {
        int whichSystem = -1;
        int whichShip = -1;
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);

            if (whichSystem != -1)
            {
                r.Print(10, 15, "System: " + (char)(whichSystem + 97) + " - ", RLColor.LightGray);
                if (GameData.Planets[whichSystem].Owner < 3)
                {
                    //player world
                    r.Print(22, 15, GameData.GetTitleForPlayerIndex(GameData.Planets[whichSystem].Owner, 3), GameData.PlayerColors[GameData.Planets[whichSystem].Owner]);
                }
                else
                {
                    if (GameData.Planets[whichSystem].Owner == 999)
                    {
                        r.Print(22, 15, "Unclaimed", RLColor.LightGray);
                    }
                    else
                    {
                        // computer world
                        r.Print(22, 15, GameData.Races[GameData.EnemiesInfo[GameData.Planets[whichSystem].Owner - 3].EnemyIndex].name, GameData.PlayerColors[GameData.Planets[whichSystem].Owner]);
                    }
                }

                if (GameData.Planets[whichSystem].Visited[GameData.CurrentPlayer-1] == 0)
                {
                    // unvisited
                    if (GameData.Planets[whichSystem].Owner == 999)
                    {
                        r.Print(12, 17, "U N K N O W N", RLColor.LightGray);
                    }
                    else
                    {
                        r.Print(12, 17, "U N K N O W N", GameData.PlayerColors[GameData.Planets[whichSystem].Owner]);
                    }
                }
                else
                {
                    int adj_dili = (int)(0.02 * GameData.Planets[whichSystem].Dilithium * GameData.Planets[whichSystem].Technology);
                    int adj_trit = (int)(0.1 * GameData.Planets[whichSystem].Tritanium * GameData.Planets[whichSystem].Technology);
                      
                    r.Print(2, 17, "Technology: " + GameData.Planets[whichSystem].Technology.ToString(), RLColor.LightGray);
                    r.Print(2, 19, "Defense: " + GameData.Planets[whichSystem].Defense.ToString(), RLColor.LightGray);
                    r.Print(22, 17, "Dilithium: " + GameData.Planets[whichSystem].Dilithium.ToString() + ", " + adj_dili.ToString(), RLColor.LightGray);
                    r.Print(22, 19, "Tritanium: " + GameData.Planets[whichSystem].Tritanium.ToString() + ", " + adj_trit.ToString(), RLColor.LightGray);
                    r.Print(11, 21, $"Number of Ships: {GameData.Planets[whichSystem].NumShips}", RLColor.LightGray);
                }
            }
            else if (whichShip != -1)
            {
                r.Print(20 - (GameData.ShipTypes[whichShip].name.Length / 2), 14, GameData.ShipTypes[whichShip].name.ToUpper(), RLColor.White);
                r.Print(2, 16, "Maximum Warp: " + GameData.ShipTypes[whichShip].maxWarp.ToString(), RLColor.White);
                r.Print(21, 16, "Max. Power: " + GameData.ShipTypes[whichShip].maxPower.ToString() + " GW", RLColor.White);
                int turnsToBuild = (int)(100 / GameData.ShipTypes[whichShip].turnsToBuild);
                turnsToBuild += 2;
                turnsToBuild += (100 / GameData.ShipTypes[whichShip].turnsToBuild) == (100.0 / GameData.ShipTypes[whichShip].turnsToBuild) ? -1 : 0;

                r.Print(2, 18, "Turns to build: " + turnsToBuild.ToString(), RLColor.White);
                r.Print(2, 20, "Required Dilithium: " + GameData.ShipTypes[whichShip].requiredDilithium.ToString(), RLColor.White);

                if (whichShip == 5)
                {
                    r.Print(2, 22, "Ship building, fast repair + torpedos", RLColor.White);
                }

                if (whichShip == 6)
                {
                    r.Print(3, 22, "Need at least 3 starbases to build.", RLColor.White);
                }

            }
            else
            {
                r.Print(10, 15, "Which system (a - " + (char)(GameData.NumberOfWorlds + 96) + ")", RLColor.LightGray);
                r.Print(10, 17, "Ship types (1-7)", RLColor.LightGray);
            }
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.SystemReviewState;
            stateChanged = false;
            whichSystem = -1;
            whichShip = -1;

            if ((int)key.Key > 82 && (int)key.Key < (GameData.NumberOfWorlds + 83))
            {
                whichSystem = (int)key.Key - 83;
            }
            else if ((int)key.Key > 109 && (int)key.Key < 117)
            {
                whichShip = (int)key.Key - 110;
            }
            else
            {
                nextState = States.MainGameLoop;
                stateChanged = true;
            }
        }
    }
}

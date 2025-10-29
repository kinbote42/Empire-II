using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class IntelligenceSelectionState : FiniteGameState
    {
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            r.SetBackColor(0, 0, 40, 25, RLColor.Gray);
            r.Print(11, 5, "GALACTIC EMPIRE II", RLColor.LightBlue);
            r.Print(12, 10, "Alien technology", RLColor.White);
            r.Print(14, 12, "p) Primitive", RLColor.White);
            r.Print(14, 13, "s) Standard", RLColor.White);
            r.Print(14, 14, "a) Advanced", RLColor.White);
            r.Print(14, 15, "i) Insane!", RLColor.White);
            r.Print(14, 17, "r) Random", RLColor.White);
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            // ==============================
            nextState = States.IntelligenceSelection;
            // p - 98 s - 101 , a - 83, i - 91, r - 100
            stateChanged = false;
            if ((int)key.Key == 83 || (int)key.Key == 91 || (int)key.Key == 98 || (int)key.Key == 100 || (int)key.Key == 101)
            {
                if ((int)key.Key == 83) // advanced
                {
                    GameData.LoIQ = 7;
                    GameData.HiIQ = 9;
                }
                if ((int)key.Key == 91) // insane
                {
                    GameData.LoIQ = 10;
                    GameData.HiIQ = 20;
                }
                if ((int)key.Key == 98) // primitive
                {
                    GameData.LoIQ = 0;
                    GameData.HiIQ = 4;

                }
                if ((int)key.Key == 100) // random
                {
                    GameData.LoIQ = 0;
                    GameData.HiIQ = 20;
                }
                if ((int)key.Key == 101) // standard
                {
                    GameData.LoIQ = 4;
                    GameData.HiIQ = 6;
                }

                int Done = 0;

                // select enemies
                while (Done == 0)
                {
                    int PotentialRace = GameData.r.Next(0, GameData.Races.Count);
                    if (GameData.Races[PotentialRace].technology >= GameData.LoIQ)
                    {
                        if (GameData.Races[PotentialRace].technology <= GameData.HiIQ)
                        {
                            // this one is good.
                            if (GameData.EnemiesInfo.Count == 0)
                            {
                                GameData.EnemiesInfo.Add(new GameData.EnemyInfo() { EnemyIndex = PotentialRace, DilithiumAvailable = 20, TritaniumAvailable = 90 });
                            }
                            else
                            {
                                int Add = 1;
                                for (int i = 0; i < GameData.EnemiesInfo.Count; i++)
                                {
                                    if (GameData.EnemiesInfo[i].EnemyIndex == PotentialRace)
                                    {
                                        Add = 0;
                                    }
                                }

                                if (Add == 1)
                                {
                                    GameData.EnemiesInfo.Add(new GameData.EnemyInfo() { EnemyIndex = PotentialRace, DilithiumAvailable = 20, TritaniumAvailable = 90 });
                                }

                                if (GameData.EnemiesInfo.Count == 3)
                                {
                                    Done = 1;
                                }
                            }
                        }
                    }
                }

                // set up enemy initial ships here
                int checksOut = 1;
                int debugmd = 0;

                for (int i = 0; i < GameData.EnemiesInfo.Count; i++)
                {
                    for (int j = 0; j < GameData.Planets.Count; j++)
                    {
                        if (GameData.Planets[j].Owner == i + 3)
                        {
                            int upperLimit = 6;

                            if (debugmd == 1)
                            {
                                if (i != 1)
                                {
                                    upperLimit = 3;
                                }
                            }

                            for (int k = 0; k < upperLimit; k++)
                            {
                                int potIndex = i * 50 + GameData.r.Next(0, 50); // +1 ?
                                // 0 - 49
                                // 50 - 99
                                // 100 - 149
                                checksOut = 1;
                                
                                for (int l = 0; l < GameData.Ships.Count; l++)
                                {
                                    if (GameData.Ships[l].system == j && GameData.Ships[l].index == potIndex)
                                    {
                                        checksOut = 0;
                                        break;
                                    }
                                }

                                if (checksOut != 0)
                                {
                                    GameData.Ships.Add(new Ship { index = potIndex, system = j, alive = true });

                                    potIndex = potIndex % 50;
                                    int rnum = GameData.r.Next(0, 100);
                                    double adjuster = ((double)rnum / 100) * (.2 + (double)GameData.Races[GameData.EnemiesInfo[i].EnemyIndex].technology / 10);
                                    adjuster += .2;
                                    //((double)(GameData.r.Next(0,100))/100) * (.2 + (double)GameData.Races[GameData.EnemiesInfo[i].EnemyIndex].technology / 10 + .2)


                                    //ap%(i)=pr%(tp)*(rnd(1)*.2+at%(em)/10+.2) // adjusted power - this is where the tech (difficulty level) is adjusted in I think.
                                //    if (adjuster < 1)
                                //    {
                                //        adjuster = 1;
                                //    }
                                    GameData.Ships[GameData.Ships.Count-1].systems[1] = (int)(GameData.ShipTypes[(int)potIndex / 10].maxPower * adjuster); // this will be the adjusted power.
                                    GameData.Planets[j].NumShips++;
                                }
                                else
                                {
                                    k--;
                                }
                            }

                            // add in starbase (everybody gets sump'n)
                            // going to make starbases be 201-205 for enemy worlds, regardless of the enemy.
                            // they are not really ships, so it should be ok.
                            if (debugmd == 0)
                            {
                                GameData.Ships.Add(new Ship { index = 201, system = j, alive = true });
                                int rnum2 = GameData.r.Next(0, 100);
                                double adjuster2 = ((double)rnum2 / 100) * (.2 + (double)GameData.Races[GameData.EnemiesInfo[i].EnemyIndex].technology / 10);
                                adjuster2 += .2;

                                GameData.Ships[GameData.Ships.Count - 1].systems[1] = (int)(GameData.ShipTypes[5].maxPower * adjuster2); // this will be the adjusted power.
                            }
                        }
                    }
                }

                nextState = States.MapPreview;
                stateChanged = true;
            }
        }
    }
}

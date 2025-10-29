using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class DeployState : FiniteGameState
    {
        int s_index = 0;
        int input_subindex = 0;
        int originSystem = -1;
        int destinationSystem = -1;
        int speed = -1;
        List<Ship> shipsCapable; // the list of ships that are capable of making the speed given.
        List<int> shipsCapableIndex; // the index into the GameData.Ships array for this ship.
        List<int> shipsSending;
        string additionalMessage = "";
        int addMessageStart = 9;

        public override void Render(RLRootConsole r)
        {
            r.Clear();
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);

            if (input_subindex == 0)
            {
                r.Print(11, 17, $"Origin of Fleet?", RLColor.White);
            }
            if (input_subindex == 1)
            {
                r.Print(8, 17, $"Destination of Fleet?", RLColor.White);
            }
            if (input_subindex == 2)
            {
                r.Print(13, 17, $"Warp (1-9)?", RLColor.White);
            }

            if (additionalMessage != "")
            {
                r.Print(addMessageStart, 19, additionalMessage, RLColor.White);
            }

            if (input_subindex == 3)
            {
                r.Print(8, 16, $"Ships capable of warp {speed.ToString()}", RLColor.White);
                //r.Print(8, 18, $"Space bar toggles send", RLColor.White);
                if (shipsSending.Contains(s_index))
                {
                    r.Print(10, 20, $"{GameData.GetShipNameForIndex(shipsCapable[s_index].index)} - {GameData.GetShipTypeForIndex(shipsCapable[s_index].index)}", RLColor.Green);
                }
                else
                {
                    r.Print(10, 20, $"{GameData.GetShipNameForIndex(shipsCapable[s_index].index)} - {GameData.GetShipTypeForIndex(shipsCapable[s_index].index)}", RLColor.Red);
                }
            }
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.DeployState;
            stateChanged = false;

            if (additionalMessage != "")
            {
                if ((int)key.Key == 50 || (int)key.Key == 51 || (int)key.Key == 49 || (int)key.Key == 82) // escape key, spacebar or enter key.
                {
                    additionalMessage = "";
                }
            }
            else
            {
                if (input_subindex >-1 && input_subindex < 2)
                {
                    if ((int)key.Key == 50) // escape key
                    {
                        if (input_subindex == 0)
                        {
                            nextState = States.MainGameLoop;
                            stateChanged = true;
                        }
                        else
                        {
                            input_subindex = 0;
                        }
                    }

                    if ((int)key.Key > 82 && (int)key.Key < (GameData.NumberOfWorlds + 83))
                    {
                        if (input_subindex == 0)
                        {
                            if (GameData.Planets[(int)key.Key - 83].Owner == GameData.CurrentPlayer - 1)
                            // this is owned by current player.
                            {
                                if (GameData.Ships.Count == 0)
                                {
                                    addMessageStart = 7;
                                    additionalMessage = "There are no ships there.";
                                    GameData.ErrorSound.Play();
                                }
                                else
                                {
                                    // may still be a starbase there only.
                                    int tmpShips = 0;
                                    for (int i = 0; i < GameData.Ships.Count; i++)
                                    {
                                        if (GameData.Ships[i].system == ((int)key.Key - 83))
                                        {
                                            if (GameData.Ships[i].alive == true)
                                            {
                                                if (!GameData.IsShipStarbase(GameData.Ships[i].index))
                                                {
                                                    tmpShips += 1;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                    if (tmpShips == 0)
                                    {
                                        addMessageStart = 7;
                                        additionalMessage = "There are no ships there.";
                                        GameData.ErrorSound.Play();
                                    }
                                    else
                                    {
                                        // checks out - allow to continue
                                        originSystem = (int)key.Key - 83;
                                        input_subindex += 1;
                                    }
                                }
                            }
                            else
                            {
                                // planet not owned by current player - play sound.  
                                additionalMessage = "That's not yours!";
                                addMessageStart = 11;
                                // show that's not yours message?
                                GameData.ErrorSound.Play();
                            }
                        }
                        else
                        {
                            // must be destination world.
                            destinationSystem = (int)key.Key - 83;
                            input_subindex += 1;
                        }
                    }
                }
                else if (input_subindex == 2)
                {
                    if ((int)key.Key == 50) // escape key
                    {
                        input_subindex = 1;
                    }
                    if ((int)key.Key > 108 && (int)key.Key < 119)
                    {
                        speed = (int)key.Key - 109;
                        // got all parts here - build the list of ships

                        shipsCapable = new List<Ship>();
                        shipsCapableIndex = new List<int>();
                        shipsSending = new List<int>();

                        for (int i = 0; i < GameData.Ships.Count; i++)
                        {
                            if (GameData.Ships[i].alive == true)
                            {
                                if (GameData.Ships[i].system == originSystem)
                                {
                                    if (!GameData.IsShipStarbase(GameData.Ships[i].index))
                                    {
                                        // take into account engine damage for speed calculation.
                                        double workSpeed = .01 * (100 - GameData.Ships[i].systems[0]) * GameData.ShipTypes[GameData.GetShipTypeIndexForIndex(GameData.Ships[i].index)].maxWarp;
                                        int compSpeed = (int)Math.Round(workSpeed);

                                        if (compSpeed >= speed)
                                        {
                                            shipsCapable.Add(GameData.Ships[i]);
                                            shipsCapableIndex.Add(i);
                                        }
                                    }
                                }
                            }
                        }

                        if (shipsCapable.Count == 0)
                        {
                            additionalMessage = "No ships here can go that fast.";
                            addMessageStart = 5;
                        }
                        else
                        {
                            input_subindex += 1;
                        }
                    }
                }
                else if (input_subindex == 3)
                {
                    if ((int)key.Key == 50) // escape key
                    {
                        input_subindex = 2;
                        s_index = 0;
                    }

                    if ((int)key.Key == 51) // space bar - toggle ship sending.
                    {
                        if (shipsSending.Contains(s_index))
                        {
                            shipsSending.Remove(s_index);
                        }
                        else
                        {
                            shipsSending.Add(s_index);
                        }
                    }

                    if ((int)key.Key == 49 || (int)key.Key == 82) // enter key - send fleet.
                    {
                        var distance = Declarations.ReturnDistance(GameData.Planets[destinationSystem].X, GameData.Planets[destinationSystem].Y, GameData.Planets[originSystem].X, GameData.Planets[originSystem].Y); //((Math.Sqrt((Math.Pow(GameData.Planets[GameData.TempDestWorld].X - GameData.Planets[GameData.TempOriginWorld].X, 2) + Math.Pow(GameData.Planets[GameData.TempDestWorld].Y - GameData.Planets[GameData.TempOriginWorld].Y, 2))) + .99) / 3);
                        Movement newMove = new Movement();

                        // add data to the list of moves
                        newMove.Origin = originSystem;
                        newMove.Destination = destinationSystem;
                        
                        double dx = Math.Pow(GameData.Planets[originSystem].X - GameData.Planets[destinationSystem].X, 2);
                        double dy = Math.Pow(GameData.Planets[originSystem].Y - GameData.Planets[destinationSystem].Y, 2);
                        double workDist = Math.Sqrt((double)dx + dy);

                        newMove.NumTurns = (int)Math.Round(workDist / speed);
                        newMove.Owner = GameData.CurrentPlayer - 1; // currentplayer is 1 based.
                        newMove.FleetIndices = new List<int>();

                        for (int i = 0; i < shipsSending.Count; i++)
                        {
                            GameData.Ships[shipsCapableIndex[shipsSending[i]]].system = -718; // dummy system to mark ship as in transit
                            newMove.FleetIndices.Add(shipsCapableIndex[shipsSending[i]]); // add the index of the ship in the GameData.Ships array.
                        }
                        GameData.Planets[originSystem].NumShips -= shipsSending.Count;

                        if (shipsSending.Count != 0)
                        {
                            GameData.Movements.Add(newMove);
                        }

                        s_index = 0;
                        input_subindex = 0;
                        nextState = States.MainGameLoop;
                        stateChanged = true;

                        /*    GameData.Movements.Add(new Movement() { Origin = GameData.TempOriginWorld, Destination = GameData.TempDestWorld, NumberOfShips = NumShip, YearArrives = (int)distance, Owner = GameData.Planets[GameData.TempOriginWorld].Owner});
                            GameData.Planets[GameData.TempOriginWorld].ShipsUsed += NumShip;
                            GameData.PlayerInputIndex = 0; // go back to the origin of fleet option.
                         * */
                    }

                    if ((int)key.Key == 48)
                    {
                        s_index++;
                        if (s_index > shipsCapable.Count - 1)
                        {
                            s_index = 0;
                        }
                    }

                    if ((int)key.Key == 47)
                    {
                        s_index--;
                        if (s_index < 0)
                        {
                            s_index = shipsCapable.Count - 1;
                        }
                    }
                }
            }
        }
    }
}

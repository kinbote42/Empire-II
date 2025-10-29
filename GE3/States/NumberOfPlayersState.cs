using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    public class NumberOfPlayersState : FiniteGameState
    {
        public override void Render(RLRootConsole r)
        {
            r.Clear();
            r.Print(11, 5, "GALACTIC EMPIRE II", RLColor.LightBlue);
            r.Print(10, 10, $"How Many Players (1-3) {GameData.InputSB.ToString()}", RLColor.White);
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.MapPreview;
            stateChanged = false;
            //===================
            // 82 is enter key from keypad. // 67 to 76 is 0(67) to 9(76)
            if (((int)key.Key > 108 && (int)key.Key < 119) || (int)key.Key == 53 || (int)key.Key == 49 || (int)key.Key == 82)
            {
                if ((int)key.Key == 53)
                {
                    GameData.HandleBackspace();
                }
                else if ((int)key.Key == 49 || (int)key.Key == 82) // enter key
                {
                    bool reset = false;
                    if (Int32.TryParse(GameData.InputSB.ToString(), out GameData.NumberOfPlayers))
                    {
                        if (GameData.NumberOfPlayers > 3 || GameData.NumberOfPlayers < 1)
                        {
                            reset = true; // not a valid number - reset.
                        }
                        else
                        { // move on...
                            // set initial ships for each player.
                            GameData.Ships = new List<Ship>();
                            for (int i=0; i<GameData.NumberOfPlayers; i++)
                            {
                                GameData.Ships.Add(new Ship { index = 40 + (45 * i), system = i, alive = true }); // STARBASE
                                GameData.Ships[GameData.Ships.Count - 1].tritanium = 90;
                                GameData.Ships[GameData.Ships.Count - 1].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(40 + (45 * i)) + 3));
                                GameData.Ships.Add(new Ship { index = 45 * i, system = i, alive = true });
                                GameData.Ships[GameData.Ships.Count - 1].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(1 + (45 * i)) + 3));
                                GameData.Ships.Add(new Ship { index = 1 + (45 * i), system = i, alive = true });
                                GameData.Ships[GameData.Ships.Count - 1].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(2 + (45 * i)) + 3));
                                GameData.Ships.Add(new Ship { index = 5 + (45 * i), system = i, alive = true });
                                GameData.Ships[GameData.Ships.Count - 1].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(6 + (45 * i)) + 3));
                                GameData.Ships.Add(new Ship { index = 10 + (45 * i), system = i, alive = true });
                                GameData.Ships[GameData.Ships.Count - 1].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(11 + (45 * i)) + 3));
                                GameData.Ships.Add(new Ship { index = 11 + (45 * i), system = i, alive = true });
                                GameData.Ships[GameData.Ships.Count - 1].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(12 + (45 * i)) + 3));
                                GameData.Ships.Add(new Ship { index = 21 + (45 * i), system = i, alive = true });
                                GameData.Ships[GameData.Ships.Count - 1].torpedoes = 2 + (int)Math.Round(Math.Pow(2, GameData.GetShipTypeIndexForIndex(22 + (45 * i)) + 3));
                            }
                            GameData.CurrentPlayer = 1;
                            GameData.ClearInputSB();

                            nextState = States.PlayerNames;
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
                        GameData.InputSB.Clear();
                        GameData.NumberOfPlayers = 1;
                        GameData.InputSB.Append(GameData.NumberOfPlayers.ToString());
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

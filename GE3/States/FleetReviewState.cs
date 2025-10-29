using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class FleetReviewState : FiniteGameState
    {
        int s_index = 0;
        bool showDetail = false;

        // going to need a subset of ships that are just the ones owned by current player.
        public override void Render(RLRootConsole r)
        {
            bool f_review_hijack = true;
            r.Clear();

            if (f_review_hijack)
            {
                List<string> s = GameData.Planets[0].ShipTypesAndNumber();

                for (int si = 0; si < s.Count; si++)
                {
                    r.Print(8, 14 + si, $"{s[si]}", RLColor.White);
                }
            }
            else
            {
                Declarations.DrawScreen();
                Declarations.DrawPlanets(GameData.Planets);
                if (GameData.ShipsOrBasesForPlayer.Count > 0)
                {
                    r.Print(8, 14, $"{GameData.GetShipNameForIndex(GameData.ShipsOrBasesForPlayer[s_index].index)} - {GameData.GetShipTypeForIndex(GameData.ShipsOrBasesForPlayer[s_index].index)} - {Convert.ToChar(GameData.ShipsOrBasesForPlayer[s_index].system + 97)}", RLColor.White);

                    if (showDetail)
                    {
                        for (int i = 0; i < GameData.Systems.Count-1; i++)
                        {
                            r.Print(1, 16 + i, $"{GameData.Systems[i].name}", RLColor.White);
                            r.Print(16, 16 + i, $"{100 - GameData.ShipsOrBasesForPlayer[s_index].systems[i]}", RLColor.White);
                        }

                        double workSpeed = .01 * (100 - GameData.ShipsOrBasesForPlayer[s_index].systems[0]) * GameData.ShipTypes[GameData.GetShipTypeIndexForIndex(GameData.ShipsOrBasesForPlayer[s_index].index)].maxWarp;
                        int compSpeed = (int)Math.Round(workSpeed);
                    
                        int warpDamage = 100 - GameData.ShipsOrBasesForPlayer[s_index].systems[0];
                        int impDamage = 100 - GameData.ShipsOrBasesForPlayer[s_index].systems[1];
                        int maxPower = GameData.ShipTypes[GameData.GetShipTypeIndexForIndex(GameData.ShipsOrBasesForPlayer[s_index].index)].maxPower;
                        double workPower = maxPower * (0.008 * (warpDamage) + 0.002 * (impDamage)) * 10;
                        int finalPower = (int)Math.Round(workPower);
                        finalPower = finalPower / 10;

                        r.Print(22, 16, $"Max. Warp: {compSpeed}", RLColor.White);
                        r.Print(22, 18, $"Power: {finalPower} GW", RLColor.White);
                        r.Print(22, 20, $"Torpedoes: {GameData.ShipsOrBasesForPlayer[s_index].torpedoes}", RLColor.White);
                        r.Print(22, 22, $"Exper: {GameData.ShipsOrBasesForPlayer[s_index].experience}", RLColor.White);
                    }
                }
                else
                {
                    // no ships.
                    // print What Fleet?
                }
            }
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.SystemReviewState;
            stateChanged = false;

            if ((int)key.Key == 50) // escape key
            {
                if (showDetail == true)
                {
                    showDetail = false;
                }
                else
                {
                    nextState = States.MainGameLoop;
                    stateChanged = true;
                }
            }

            if ((int)key.Key == 49 || (int)key.Key == 82) // enter key.
            {
                showDetail = true;
            }

            if ((int)key.Key == 48)
            {
                s_index++;
                showDetail = false;
                if (s_index > GameData.ShipsOrBasesForPlayer.Count - 1)
                {
                    s_index = 0;
                }
            }

            if ((int)key.Key == 47)
            {
                s_index--;
                showDetail = false;
                if (s_index < 0)
                {
                    s_index = GameData.ShipsOrBasesForPlayer.Count - 1;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    class EndTurnState : FiniteGameState
    {
        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hwnd, ref Rect rectangle);
        [DllImport("user32.dll", EntryPoint = "SetWindowPos")]
        public static extern IntPtr SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int Y, int cx, int cy, int wFlags);

        public struct Rect
        {
            public int Left { get; set; }
            public int Top { get; set; }
            public int Right { get; set; }
            public int Bottom { get; set; }
        }
        const short SWP_NOZORDER = 0X4;
        const int SWP_SHOWWINDOW = 0x0040;

        public static EndOfTurnSubStates EndOfTurnSubState = EndOfTurnSubStates.None;
        public static int EndOfTurnMoveIndex = 0;
        public static int TransportIndex = 0;
        public static List<int> TransportShipIndices;
        public static List<int> Defenders;
        public static int WarSubState = 0;
        public static int advance_turn = 0;

        private string attackerMessage = string.Empty;
        private string defenderMessage = string.Empty;
        private string damageMessage = string.Empty;
        private string destroyedMessage = string.Empty;

        private static int whoseTurn = 0;
        private static int attindex = 0;
        private static int defindex = 0;
        private static int delay = -1;
        private static int delayCounter = -1;
        private static int delayNextWarState = -1;
        private static int destroyedMsgStartPos = 10;

        public override void Render(RLRootConsole r)
        {
            r.Clear();
            r.SetBackColor(0, 0, 40, 40, RLColor.Gray);
            Declarations.DrawScreen();
            Declarations.DrawPlanets(GameData.Planets);

            if (EndOfTurnSubState == EndOfTurnSubStates.BattleUnclaimed)
            {
                r.Print(10, 14, "System:", RLColor.White);
                r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - Unclaimed", RLColor.Black);
                if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                {
                    // computer
                    // jump right to claim message.
                    EndOfTurnSubState = EndOfTurnSubStates.Results;
                }
                else
                {
                    // player
                    r.Print(3, 16, $"{GameData.GetTitleForPlayerIndex(GameData.Movements[EndOfTurnMoveIndex].Owner, 3).TrimEnd('s')} fleet:", GameData.PlayerColors[GameData.Movements[EndOfTurnMoveIndex].Owner]);
                    List<string> s = GameData.Movements[EndOfTurnMoveIndex].ShipTypesAndNumber();

                    for (int si = 0; si < s.Count; si++)
                    {
                        r.Print(8, 18 + si, $"{s[si]}", RLColor.White);
                    }
                }
            }

            if (EndOfTurnSubState == EndOfTurnSubStates.Battle)
            {
                // claimed - war breaks out.
                if (WarSubState == 0)
                {
                    r.Print(10, 14, "System:", RLColor.White);
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                    {
                        // computer enemy
                        r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }
                    else
                    {
                        // player enemy
                        r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.GetTitleForPlayerIndex(GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner, 3)}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }

                    if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                    {
                        // computer attacking
                        r.Print(2, 17, $"A {GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name} fleet reaches the system.", RLColor.White);
                        r.Print(2, 19, "Their ships form an attack", RLColor.White);
                        r.Print(2, 21, "formation...", RLColor.White);
                    }
                    else
                    {
                        // player attacking
                        
                        // TODO: get right color for playername here and throughout program.

                        r.Print(4, 17, $"A {GameData.GetTitleForPlayerIndex(GameData.Movements[EndOfTurnMoveIndex].Owner, 3).TrimEnd('s')} fleet enters the", RLColor.White);
                        r.Print(4, 19, "system.  The peace of the galaxy", RLColor.White);
                        r.Print(4, 21, "is disrupted once again.", RLColor.White);
                        //if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                        //{
                        //    // computer enemy
                        //}
                        //else
                        //{
                        //    // player enemy
                        //}
                    }
                }
                if (WarSubState == 1) // show fleets
                {
                    // print defender name.
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                    {
                        // computer enemy
                        r.Print(3, 14, $"{GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }
                    else
                    {
                        // player enemy
                        r.Print(3, 14, $"{GameData.GetTitleForPlayerIndex(GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner,3)}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }
                    r.Print(1, 15, "-------------", RLColor.White);

                    // print attacker name
                    if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                    {
                        r.Print(23, 14, $"{GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name}", GameData.PlayerColors[GameData.Movements[EndOfTurnMoveIndex].Owner]);
                        // comp attacking
                    }
                    else
                    {
                        r.Print(23, 14, $"{GameData.GetTitleForPlayerIndex(GameData.Movements[EndOfTurnMoveIndex].Owner, 3)}", GameData.PlayerColors[GameData.Movements[EndOfTurnMoveIndex].Owner]);
                    }
                    r.Print(21, 15, "-------------", RLColor.White);

                    // show both lists of ships here.   (attackers)
                    List<string> att = null;
                    att = GameData.Movements[EndOfTurnMoveIndex].ShipTypesAndNumber();

                    for (int si = 0; si < att.Count; si++)
                    {
                        r.Print(21, 17 + si, $"{att[si]}", RLColor.White);
                    }

                    // defenders
                    List<string> def = GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].ShipTypesAndNumber();
                    for (int si = 0; si < def.Count; si++)
                    {
                        r.Print(1, 17 + si, $"{def[si]}", RLColor.White);
                    }

                    if (Defenders == null)
                    {
                        Defenders = new List<int>();
                    }

                    Defenders.Clear();

                    for (int s_index = 0; s_index < GameData.Ships.Count; s_index++)
                    {
                        if (GameData.Ships[s_index].system == GameData.Movements[EndOfTurnMoveIndex].Destination)
                        {
                            Defenders.Add(s_index);
                        }
                    }
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense > 0)
                    {
                        // handle no defenders before we get here?
                        Defenders.Add(999); // planetary defense
                    }

                    // shuffle attackers and defenders
                    for (int i = 0; i < 3; i++)
                    {
                        int holdVal, src, dst;
                        src = GameData.r.Next(0, GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count);
                        dst = GameData.r.Next(0, GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count);
                        holdVal = GameData.Movements[EndOfTurnMoveIndex].FleetIndices[src];
                        GameData.Movements[EndOfTurnMoveIndex].FleetIndices[src] = GameData.Movements[EndOfTurnMoveIndex].FleetIndices[dst];
                        GameData.Movements[EndOfTurnMoveIndex].FleetIndices[dst] = holdVal;

                        src = GameData.r.Next(0, Defenders.Count);
                        dst = GameData.r.Next(0, Defenders.Count);
                        holdVal = Defenders[src];
                        Defenders[src] = Defenders[dst];
                        Defenders[dst] = holdVal;
                    }
                }

                if (WarSubState == 2)
                {
                    // defender always attacks first?

                    r.Print(10, 14, "System:", RLColor.White);
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                    {
                        // computer enemy
                        r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }
                    else
                    {
                        // player enemy
                        r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.GetTitleForPlayerIndex(GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner, 3)}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }

                    if (attackerMessage != string.Empty)
                    {
                        r.Print(3, 16, attackerMessage, RLColor.White);
                    }

                    if (defenderMessage != string.Empty)
                    {
                        r.Print(3, 18, defenderMessage, RLColor.White);
                    }

                    if (damageMessage != string.Empty)
                    {
                        r.Print(3, 20, damageMessage, RLColor.White);
                    }

                    if (destroyedMessage != string.Empty)
                    {
                        r.Print(destroyedMsgStartPos, 22, destroyedMessage, RLColor.White);
                    }

                        // i is the amount of power for the attack.  if attacker is planetary defense it is caluclated this way --  i=df%(sy)*15 // df being the defense for the planet (1 to 99?)

                        // for a ship (computer world) it is calculated based off of ap (power) and ad (damage) like this --  i=ap%(at)*.1*(100-ad%(at))
                        // in the above ap is built off of the type of ship, and the technology of the race.

                        // for a player . 
                        // 3730 ifsf%(at,4)>sf%(at,5)andph%(at)>0then3750 // one system stronger than another and photon torpedoes > 0 then use photon torps (3750) (player only!)
                        // if comp decides phasers more effective.
                        // 3740 i=pw%(at)*.1*(100-sf%(at,4))*(1+ex%(at)/40)*(1-sf%(at,3)/200)

                        // if torps deemed more effective.
                        //3750 i=pw%(at)*.15*(100-sf%(at,5)):ifi>ph%(at)*100theni=ph%(at)*100
                        //3760 ph%(at)=ph%(at)-i/100

                        // i is then run through code on line 3930 in c64 land.
                }

                if (WarSubState == 4 || WarSubState == 5)
                {
                    r.Print(10, 14, "System:", RLColor.White);
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                    {
                        // computer enemy
                        r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }
                    else
                    {
                        // player enemy
                        r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.GetTitleForPlayerIndex(GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner, 3)}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }

                    if (WarSubState == 4)
                    {
                        // planet owner wins
                        // nothing to do - nothing changes hands.
                        if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                        {
                            // computer enemy
                            string enem = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name;
                            r.Print(2, 16, $"The", RLColor.White);
                            r.Print(6, 16, enem, GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                            r.Print(7 + enem.Length, 16, "continue to dominate", RLColor.White);
                            r.Print(2, 18, "this area.", RLColor.White);
                        }
                        else
                        {
                            // player enemy
                            string enem = GameData.GetTitleForPlayerIndex(GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner, 3);
                            r.Print(2, 16, $"The", RLColor.White);
                            r.Print(6, 16, enem, GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                            r.Print(7 + enem.Length, 16, "continue to dominate", RLColor.White);
                            r.Print(2, 18, "this area.", RLColor.White);
                        }
                    }
                    else
                    {
                        if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                        {
                            string enem = GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name;
                            r.Print(2, 16, $"The", RLColor.White);
                            r.Print(6, 16, enem, GameData.PlayerColors[GameData.Movements[EndOfTurnMoveIndex].Owner]);
                            r.Print(7 + enem.Length, 16, "now control", RLColor.White);
                            r.Print(2, 18, "this system!", RLColor.White);
                        }
                        else
                        {
                            string enem = GameData.GetTitleForPlayerIndex(GameData.Movements[EndOfTurnMoveIndex].Owner, 3);
                            r.Print(2, 16, $"The", RLColor.White);
                            r.Print(6, 16, enem, GameData.PlayerColors[GameData.Movements[EndOfTurnMoveIndex].Owner]);
                            r.Print(7 + enem.Length, 16, "now control", RLColor.White);
                            r.Print(2, 18, "this system!", RLColor.White);
                        }
                        // planet invader wins.
                        // planet changes hands.

                        //The klingons now control 
                        //this system!
                    }
                    //r.Print(14, 19, "DONE!!!!", RLColor.LightGreen);
                }



                /*
                 attacking comp as a player

    System: e - Fozla

    A Federation fleet enters the 

    system.  The peace of the galaxy

    is disrupted once again!!

    
            then

    war sound

    then 

    ships summary






            during battlke
================
System: e - Folza

Fozla transport fires...

light cruiser Drake takes

Slight Damage - Shields 97%

  *****  D E S T R O Y E D *****


                 */
            }

            if (EndOfTurnSubState == EndOfTurnSubStates.Reinforcements)
            {
                r.Print(10, 14, "System:", RLColor.White);

                if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                {
                    // computer enemy
                    r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    r.Print(2, 17, $"A {GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name} fleet reaches the system.", RLColor.White);
                }
                else
                {
                    // player enemy
                    r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.GetTitleForPlayerIndex(GameData.Movements[EndOfTurnMoveIndex].Owner, 3).TrimEnd('s')}", GameData.PlayerColors[GameData.Movements[EndOfTurnMoveIndex].Owner]);
                    r.Print(3, 16, $"Reinforcements have arrived.", RLColor.White);
                    List<string> s = GameData.Movements[EndOfTurnMoveIndex].ShipTypesAndNumber();

                    for (int si = 0; si < s.Count; si++)
                    {
                        r.Print(8, 18 + si, $"{s[si]}", RLColor.White);
                    }
                }

            }

            if (EndOfTurnSubState == EndOfTurnSubStates.Results)
            {
                if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                {
                    r.Print(10, 14, "System:", RLColor.White);
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner == 999)
                    {
                        r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - Unclaimed", RLColor.White);
                    }
                    else
                    {
                        r.Print(18, 14, $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97)} - {GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name}", GameData.PlayerColors[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner]);
                    }
                    r.Print(3, 16, $"A {GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name} fleet reaches the system.", RLColor.White);
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner == 999)
                    {
                        r.Print(3, 18, $"The fleet met no resistance.", RLColor.White);
                    }
                }
                else
                {
                    r.Print(3, 14, $"The {GameData.GetTitleForPlayerIndex(GameData.Movements[EndOfTurnMoveIndex].Owner, 3).TrimEnd('s')} claim this system.", RLColor.White);
                }
            }

            if (EndOfTurnSubState == EndOfTurnSubStates.Transports)
            {
                r.Print(3, 14, "The", RLColor.White);
                string shipName = GameData.ShipNames[GameData.Ships[TransportShipIndices[TransportIndex]].index];
                r.Print(7, 14, shipName, GameData.PlayerColors[GameData.Movements[EndOfTurnMoveIndex].Owner]);
                r.Print(7 + shipName.Length, 14, " is used to upgrade", RLColor.White);
                r.Print(3, 16, "technology and defense.", RLColor.White);
            }

            // The Eridomes continue to dominate this system.
            //      }
            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.EndOfTurn;
            stateChanged = false;

            if (key != null)
            {
                if (EndOfTurnSubState == EndOfTurnSubStates.Battle)
                {
                    delay = -1;
                    //delayNextWarState = -1;
                    delayCounter = -1;
                    if (WarSubState == 0)
                    {
                        GameData.KlaxonSound.Play();
                        whoseTurn = 0; // defender attacks first.
                        attindex = 0;
                        defindex = 0;
                        WarSubState++;
                        delayCounter = 600;
                        delay = 0;
                    } else if (WarSubState == 1)
                    {
                        WarSubState++;
                        advance_turn = 1;
                    } else if (WarSubState == 2)
                    {
                        advance_turn = 1;
                        attackerMessage = string.Empty;
                        defenderMessage = string.Empty;
                        damageMessage = string.Empty;
                        destroyedMessage = string.Empty;
                    }
                   // else if (WarSubState == 3)
                   // { // end of turn...
                        //WarSubState = 2; // force to move on.
                    //}
                    else if (WarSubState == 4 || WarSubState == 5)
                    {
                        // show winner message.

                        // set visited flag?  does c64 do this?
                        //GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Visited[GameData.Movements[EndOfTurnMoveIndex].Owner - 1] = 1;
                        EndOfTurnSubState = EndOfTurnSubStates.None;
                        EndOfTurnMoveIndex++; // go on to next movement array entry
                    }
                }

                if(EndOfTurnSubState == EndOfTurnSubStates.Transports)
                {
                    TransportIndex += 1;
                    if (TransportIndex > TransportShipIndices.Count - 1)
                    {
                        // remove the transports from existence.
                        for (int s_index = 0; s_index < GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count; s_index++)
                        {
                            // also check for transports that will be consumed.
                            if (GameData.GetShipTypeIndexForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].index) == 1)
                            {
                                // transport
                                GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].alive = false;
                            }
                        }

                        EndOfTurnSubState = EndOfTurnSubStates.Results;
                    }
                }
                else if (EndOfTurnSubState == EndOfTurnSubStates.BattleUnclaimed)
                {
                    // computer attacking unclaimed planet?
                    bool hasTransports = false;

                    if (TransportShipIndices != null)
                    {
                        TransportShipIndices.Clear();
                    }

                    // updates ships planet
                    for (int s_index = 0; s_index < GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count; s_index++)
                    {
                        // also check for transports that will be consumed.
                        if (GameData.GetShipTypeIndexForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].index) == 1)
                        {
                            // transport
                            if (TransportShipIndices == null)
                            {
                                TransportShipIndices = new List<int>();
                            }

                            TransportShipIndices.Add(GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]);
                            hasTransports = true;

                            // handle the transports updating the system now...  doesn't matter when we do this.
                            //1810 r=.2*(100-sf%(i,7)) ' not sure what system 7 is, but it is used to determine how much to upgrade.
                            double r = 0.2 * (double)(100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].systems[6]);

                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology += (int)r;
                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense += (int)r;

                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology = Math.Min(99, GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology);
                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense = Math.Min(99, GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense);

                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips--;  // transport was just consumed.
                        }
                    }

                    if (GameData.Movements[EndOfTurnMoveIndex].Owner < 2)
                    {
                        if (hasTransports)
                        {
                            TransportIndex = 0;
                            EndOfTurnSubState = EndOfTurnSubStates.Transports;
                        }
                        else
                        {
                            EndOfTurnSubState = EndOfTurnSubStates.Results;
                        }
                    }
                    else
                    {
                        // computer player - no messages necessary
                        EndOfTurnSubState = EndOfTurnSubStates.Results;
                    }
                }
                else if (EndOfTurnSubState == EndOfTurnSubStates.Results)
                {
                    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner = GameData.Movements[EndOfTurnMoveIndex].Owner;
                    if (GameData.Movements[EndOfTurnMoveIndex].Owner < 2)
                    {
                        GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Visited[GameData.Movements[EndOfTurnMoveIndex].Owner] = 1;
                    }
                    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips += GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count;

                    // updates ships planet
                    for (int s_index = 0; s_index < GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count; s_index++)
                    {
                        GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].system = GameData.Movements[EndOfTurnMoveIndex].Destination;
                    }

                    EndOfTurnSubState = EndOfTurnSubStates.None;
                    EndOfTurnMoveIndex++;
                }
                else if (EndOfTurnSubState == EndOfTurnSubStates.Reinforcements)
                {
                    bool hasTransports = false;
                    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips += GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count;

                    if (GameData.Movements[EndOfTurnMoveIndex].Owner < 2)
                    {
                        // for player only
                        if (TransportShipIndices != null)
                        {
                            TransportShipIndices.Clear();
                        }

                        for (int s_index = 0; s_index < GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count; s_index++)
                        {
                            // also check for transports that will be consumed.
                            if (GameData.GetShipTypeIndexForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].index) == 1)
                            {
                                // transport
                                if (TransportShipIndices == null)
                                {
                                    TransportShipIndices = new List<int>();
                                }

                                TransportShipIndices.Add(GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]);
                                hasTransports = true;

                                // handle the transports updating the system now...  doesn't matter when we do this.
                                //1810 r=.2*(100-sf%(i,7)) ' not sure what system 7 is, but it is used to determine how much to upgrade.
                                double r = 0.2 * (100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].systems[6]);

                                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology += (int)r;
                                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense += (int)r;

                                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology = Math.Min(99, GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology);
                                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense = Math.Min(99, GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense);

                                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips--;  // transport was just consumed.
                            }
                        }
                    }

                    // update system the ships are in
                    for (int s_index = 0; s_index < GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count; s_index++)
                    {
                        GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].system = GameData.Movements[EndOfTurnMoveIndex].Destination;
                    }

                    if (GameData.Movements[EndOfTurnMoveIndex].Owner < 2)
                    {
                        if (hasTransports)
                        {
                            TransportIndex = 0;
                            EndOfTurnSubState = EndOfTurnSubStates.Transports;
                        }
                        else
                        {
                            EndOfTurnSubState = EndOfTurnSubStates.None;
                            EndOfTurnMoveIndex++;
                        }
                    }
                    else
                    {
                        // computer player - no message necessary
                        EndOfTurnSubState = EndOfTurnSubStates.None;
                        EndOfTurnMoveIndex++;
                    }
                }
            }
            else
            {
                // no keypress - realtime stuff happens here.
                if (delay != -1)
                {
                    delay++;
                    if (delay > delayCounter)
                    {
                        // just simulate keypress here.
                        System.Windows.Forms.SendKeys.SendWait(" ");
//                        WarSubState = delayNextWarState;
                        delay = -1;
                        delayNextWarState = -1;
                        delayCounter = -1;
                    }
                }
                else
                {
                    if (EndOfTurnMoveIndex > GameData.Movements.Count - 1 && EndOfTurnSubState == EndOfTurnSubStates.None)
                    {
                        // end of turn processing...

                        // remove rows already processed...
                        for (int i = GameData.Movements.Count - 1; i >= 0; i--)
                        {
                            if (GameData.Movements[i].NumTurns <= 0)
                            {
                                GameData.Movements.Remove(GameData.Movements[i]);
                            }
                        }

                        // handle starbase ops here....
                        GameData.TurnCounter++;

                        if (GameData.StarbaseIndex == null)
                        {
                            GameData.StarbaseIndex = new List<int>();
                        }
                        else
                        {
                            GameData.StarbaseIndex.Clear();
                        }

                        if (GameData.StarbaseBay == null)
                        {
                            GameData.StarbaseBay = new List<int>();
                        }
                        else
                        {
                            GameData.StarbaseBay.Clear();
                        }

                        if (GameData.TurnCounter == 4)
                        {
                            GameData.TurnCounter = 0;
                            // mining.

                            int[] da = { 0, 0, 0 };
                            int[] ta = { 0, 0, 0 };

                            for (int i=0; i< GameData.Planets.Count; i++)
                            {
                                if (GameData.Planets[i].Owner != 999)
                                {
                                    // has owner
                                    GameData.Planets[i].Defense = (int)(GameData.Planets[i].Defense * 1.05) + 2;
                                    if (GameData.Planets[i].Defense > 99)
                                    {
                                        GameData.Planets[i].Defense = 99;
                                    }

                                    GameData.Planets[i].Technology = (int)(GameData.Planets[i].Technology * 1.05) + 2;
                                    if (GameData.Planets[i].Technology > 99)
                                    {
                                        GameData.Planets[i].Technology = 99;
                                    }

                                    int t_d = (int)(.02 * GameData.Planets[i].Technology * GameData.Planets[i].Dilithium);
                                    int t_t = (int)(.10 * GameData.Planets[i].Technology * GameData.Planets[i].Tritanium);

                                    if (GameData.Planets[i].Owner < 3)
                                    {
                                        // player.
                                        if (da[GameData.Planets[i].Owner] < 9999)
                                        {
                                            da[GameData.Planets[i].Owner] = da[GameData.Planets[i].Owner] + t_d;
                                            ta[GameData.Planets[i].Owner] = ta[GameData.Planets[i].Owner] + t_t;
                                        }
                                    }
                                    else
                                    {
                                        // computer
                                        GameData.EnemyInfo en = GameData.EnemiesInfo[GameData.Planets[i].Owner - 3];

                                        en.DilithiumAvailable = en.DilithiumAvailable + t_d;
                                        en.TritaniumAvailable = en.TritaniumAvailable + t_t;
                                    }
                                }
                            }

                            // divide da and ta up among player starbases.
                            for (int i = 0; i < 3; i++)
                            {
                                int numBases = 0;
                                for (int s_ind = 0; s_ind < GameData.Ships.Count; s_ind++)
                                {
                                    if (GameData.IsShipStarbase(GameData.Ships[s_ind].index))
                                    {
                                        if (GameData.Planets[GameData.Ships[s_ind].system].Owner == i)
                                        {
                                            numBases++;
                                        }
                                    }
                                }

                                if (da[i] > 0 || ta[i] > 0)
                                {
                                    if (da[i] > 0)
                                    {
                                        for (int s_ind = 0; s_ind < GameData.Ships.Count; s_ind++)
                                        {
                                            if (GameData.IsShipStarbase(GameData.Ships[s_ind].index))
                                            {
                                                if (GameData.Planets[GameData.Ships[s_ind].system].Owner == i)
                                                {
                                                    GameData.Ships[s_ind].dilithium += (int)(da[i] / numBases);
                                                }
                                            }
                                        }
                                    }

                                    if (ta[i] > 0)
                                    {
                                        for (int s_ind = 0; s_ind < GameData.Ships.Count; s_ind++)
                                        {
                                            if (GameData.IsShipStarbase(GameData.Ships[s_ind].index))
                                            {
                                                if (GameData.Planets[GameData.Ships[s_ind].system].Owner == i)
                                                {
                                                    GameData.Ships[s_ind].tritanium += (int)(ta[i] / numBases);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        // ==============
                        // do every turn
                        // ==============

                        if (GameData.BuildRace == null)
                        {
                            GameData.BuildRace = new List<string>();
                        }
                        GameData.BuildRace.Clear();
                        GameData.BuildRaceIndex = 0;
                        
                        // player repair ships
                        for (int i = 0; i < GameData.Ships.Count(); i++)
                        {
                            if (GameData.Ships[i].alive == true)
                            {
                                int playerShip = 0;
                                if (GameData.Ships[i].system != -718)
                                {
                                    if (GameData.Planets[GameData.Ships[i].system].Owner < 3)
                                    {
                                        playerShip = 1;
                                    }
                                }
                                else
                                {
                                    // know it is a player sent fleet.
                                    playerShip = 1;
                                }

                                if (playerShip == 1)
                                {
                                    float rp = (float)0.07 * (100 - GameData.Ships[i].systems[7]);
                                    for (int t=0; t < GameData.Systems.Count; t++)
                                    {
                                        GameData.Ships[i].systems[t] = GameData.Ships[i].systems[t] - (int)(rp * GameData.Systems[t].repairRate);
                                        if (GameData.Ships[i].systems[t] < 0)
                                        {
                                            GameData.Ships[i].systems[t] = 0;
                                        }
                                    }
                                }
                                else
                                {
                                    //ad%(i)=ad%(i)-.07*(110-ad%(i)):ifad%(i)<0thenad%(i)=0
                                    GameData.Ships[i].systems[0] = GameData.Ships[i].systems[0] - (int)0.07 * (110 - GameData.Ships[i].systems[0]);
                                    if (GameData.Ships[i].systems[0] < 0)
                                    {
                                        GameData.Ships[i].systems[0] = 0;
                                    }
                                }
                            }
                        }

                        // ============
                        // build ships
                        // ============
                        for (int i = 0; i < GameData.Ships.Count(); i++)
                        {
                            if (GameData.Ships[i].alive && GameData.IsShipStarbase(GameData.Ships[i].index))
                            {
                                for (int b = 0; b < 3; b++)
                                {
                                    if (GameData.Ships[i].bays[b] != -1)
                                    {
                                        // ship here... 
                                        int typeIndex = -1;

                                        if (GameData.Ships[i].bays[b] > 199)
                                        {
                                            // starbase
                                            typeIndex = 5;
                                        }
                                        else
                                        {
                                            typeIndex = GameData.GetShipTypeIndexForIndex(GameData.Ships[i].bays[b]);
                                        }

                                        if (GameData.Ships[i].bayperc[b] < 100)
                                        {
                                            if (GameData.Ships[i].tritanium > 10)
                                            {
                                                GameData.Ships[i].bayperc[b] = GameData.Ships[i].bayperc[b] + GameData.ShipTypes[typeIndex].turnsToBuild;
                                                if (GameData.Ships[i].bayperc[b] > 99)
                                                {
                                                    GameData.Ships[i].bayperc[b] = 100;
                                                }
                                                GameData.Ships[i].tritanium -= 10;
                                            }
                                        }
                                        else
                                        {
                                            // ship done - see if we have enough dilithium to push it out of the starbase.
                                            
                                            if (GameData.Ships[i].dilithium >= GameData.ShipTypes[typeIndex].requiredDilithium)
                                            {
                                                GameData.Ships[i].dilithium -= GameData.ShipTypes[typeIndex].requiredDilithium;

                                                // add ship here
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
                                                    GameData.Ships[found_index].system = GameData.Ships[i].system;
                                                    GameData.Ships[found_index].index = GameData.Ships[i].bays[b];

                                                    for (int k = 0; k < 8; k++)
                                                    {
                                                        GameData.Ships[found_index].systems[k] = 0; // the damage each system has taken.
                                                    }

                                                    for (int k = 0; k < 3; k++)
                                                    {
                                                        GameData.Ships[found_index].bays[k] = -1; // the ships in each bay
                                                        GameData.Ships[found_index].bayperc[k] = 0; // the percentage complete for each bay.
                                                    }
                                                }
                                                else
                                                {
                                                    if (GameData.Ships[i].bays[b] > 199)
                                                    {
                                                        GameData.StarbaseIndex.Add(i);
                                                        GameData.StarbaseBay.Add(b);
                                                    }
                                                    else
                                                    {
                                                        GameData.Ships.Add(new Ship { index = GameData.Ships[i].bays[b], system = GameData.Ships[i].system, alive = true });

                                                        //GameData.GetTitleForPlayerIndex(GameData.Planets[GameData.Ships[i].system].Owner, 3).TrimEnd('s');
                                                        GameData.BuildRace.Add(GameData.GetTitleForPlayerIndex(GameData.Planets[GameData.Ships[i].system].Owner, 3).TrimEnd('s'));

                                                        // clear bays now that we have added ship.
                                                        GameData.Ships[i].bays[b] = -1;
                                                    }
                                                }
                                                                                               
                                                GameData.Ships[i].bayperc[b] = 0;
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        for (int i = 0; i < 3; i++)
                        {
                            // see if random number falls within range of aggressiveness.
                            if ((double)(GameData.r.Next(0,100)/100) <= (double)(GameData.Races[2].aggressiveness/20) + 0.05)
                            {
                                // attack can continue.

                                // build the fleet.

                                /* 5020 fort=1tons%(pu):i=ws%(pu,t) // get fleet around to send out. - loop through number of ships for comp player setting am% for all of them to 0) (what is this?)
    5025 am%(i)=0:nextt // clear out the movement flag for this turn.

    // there are 3 steps here - attack, build ships and upgrade planet.  all (or none) may get done in a single turn.


    // remember these are not added to movement arrays at all - spontaneous - ships just appear there...

    5100 ae=pu:rem aliens attack
    5125 sy=int(rnd(0)*ns%)+1:de=em%(sy):ifde>3andrnd(0)>.6then5125 // select a random system to attack - set them as the defender. // if defender > 3 (meaning computer defender) and random check succeeds (40% chance) then choose another place to attack.
    5127 if(tr%(sy)<5ordi%(sy)<4)andrnd(0)>.5then5125 //cheating here.  if tritanium level < 5 or dilithium < 4 and 50% chance then pick another target.  (make this more likely to go after better targets).
    5130 n=0:fort=1tons%(pu):i=ws%(pu,t) //  got target we are going after.  loop through all ships owned by computer and select which ones to send.
    5132 tp=1+int((i-60*(pu-4)-1)/10):iftp=6oram%(i)>0then5140 // get the type of ship - if it's a starbase or the am%(i) array is non zero then skip this ship.
    5135 ifrnd(0)<(ag%(pu)/15+.35)andas%(i)<>syandad%(i)<70thenn=n+1:ha%(n)=i // randomly choose whether to add this ship to the fleet. if passes random check and the system the ship is in is not already in this system and damage < 70 then add to ha% array (arrar of indexes for ships that are included in the attack)
    5140 nextt:ifn=0or(n<3andrnd(0)>.15)then5200 // continue looping.  if n=0 (no ships added) of number of ships being sent is < 3 and random check then go to build a ship step (line 5200) otherwise continue with next line which is an attack.
    */


                            }
                        }
                        /*
                         5015 ifrnd(0)>(ag%(pu)/20+.05)orns%(pu)=0then5200 // not sending any fleet out? - did not meet aggressiveness threshold or number of ships is 0.
5155 gosub999:gosub982:gosub992:gosub900
5157 print"—q A ";em$(pu)" —fleet reaches the system."  // need to determine below if defender is an enemy etc...  skipping for now.
5160 fort=1ton:i=ha%(t):no%(as%(i))=no%(as%(i))-1:as%(i)=sy:am%(i)=1:nextt // take away number of ships from sending world (no%) - update the system the ships are in (as%) and mark these ships as having moved this turn (am%)
5165 no%(sy)=no%(sy)+n:ifdethen5180 // add the ships to the receiving world (no%(sy))
5175 em%(sy)=pu:print"q— The fleet met no resistance." // set planet to be owned by computer. - print message.
5177 poke253,c(pu):goto5190
5180 ifae=dethen5190 // reinforcements - say nothing...
5185 print"q Their ships form an attack":print"q formation..."
5187 gosub350:goto3200
5190 gosub350:gosub999
5195 sys903:ifrnd(1)<ag%(pu)/18then5100 // continue with attacks based on agressiveness??? - otherwise drop to build ship part.

5200 rem build alien ship
5205 ifnb%(pu)=0orns%(pu)=60then5300 // if # of starbases = 0 or number of ships = 60 then NO BUILD - goto 5300
5210 sy=int(rnd(1)*ns%)+1:ifrnd(1)>.4andem%(sy)<>puthen5210  // try to find a system (at random) to put this ship in.
5220 ifem%(sy)<>puthen5300 // struck out - no build for you - go to upgrade planet.
5230 i=(pu-4)*60+int(rnd(0)*60)+1:ifas%(i)then5230
5235 tp=1+int((i-60*(pu-4)-1)/10):iftp<3andrnd(1)>.6then5230
5238 ifda%(pu)<ud%(tp)orta%(pu)<1000/tb%(tp)then5300 // not enough tritanium and dilithium

5240 da%(pu)=da%(pu)-ud%(tp) // subtract required dilithium (required dilithium for each ship type.)
5245 ta%(pu)=ta%(pu)-1000/tb%(tp) // subtract used tritanium?  what is tb%?

5250 ap%(i)=pr%(tp)*(rnd(1)*.2+at%(pu)/10+.2)
5255 ns%(pu)=ns%(pu)+1:ws%(pu,ns%(pu))=i
5260 as%(i)=sy:ad%(i)=0:no%(sy)=no%(sy)+1
5265 iftp=6thennb%(pu)=nb%(pu)+1
5270 gosub999:printtab(95)em$(pu);"..."
5275 pokes+5,50:pokes+6,8:pokes+4,17:pokes+1,120:pokes+4,16:fort=1to349:nextt
5280 ifrnd(1)>.3then5200

5300 rem alien upgrade planet
5310 sy=int(rnd(1)*ns%)+1:ifrnd(1)>.4andem%(sy)<>puthen5310 
5315 ifem%(sy)<>puthen5399
5320 ifta%(pu)<30then5399 // not enough tritanium???
5325 ta%(pu)=ta%(pu)-30 // takes 30 to build a cargo ship? - no dilithium - they can waste ships on unnecessary cargo upgrades I think the way this is written.
5330 df%(sy)=df%(sy)+20:ifdf%(sy)>99thendf%(sy)=99
5340 te%(sy)=te%(sy)+20:ifte%(sy)>99thente%(sy)=99
5399 goto500 */

                        // reset our counters...
                        GameData.CurrentPlayer = 1;
                        EndOfTurnMoveIndex = 0;

                        if (GameData.StarbaseIndex.Count > 0)
                        {
                            GameData.StarbaseBuildIndex = 0;
                            nextState = States.SystemSelectState;
                            stateChanged = true;
                        }
                        else
                        {
                            if (GameData.BuildRace.Count > 0)
                            {
                                GameData.BuildSound.Play();
                                nextState = States.BuildShipState;
                            }
                            else
                            {
                                nextState = States.MainGameLoop;
                            }
                            stateChanged = true;
                        }
                    }

                    if (!stateChanged)
                    {
                        if (EndOfTurnSubState == EndOfTurnSubStates.None)
                        {
                            if (GameData.Movements[EndOfTurnMoveIndex].NumTurns == 0)
                            {
                                if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner == 999)
                                {
                                    // unclaimed...
                                    EndOfTurnSubState = EndOfTurnSubStates.BattleUnclaimed;
                                    GameData.ArriveSound.Play();
                                }
                                else
                                {
                                    // has an owner
                                    // values for owner for planet start at 0.  
                                    // values for owner for movement starts at 0.

                                    // destination is 0 based - planets are 0 based.
                                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner == GameData.Movements[EndOfTurnMoveIndex].Owner)
                                    {
                                        EndOfTurnSubState = EndOfTurnSubStates.Reinforcements;
                                        GameData.ArriveSound.Play();
                                    }
                                    else
                                    {
                                        // WAR!!!
                                        WarSubState = 0;
                                        delayCounter = 600;
                                        delay = 0;
                                       // delayNextWarState = 1;
                                        EndOfTurnSubState = EndOfTurnSubStates.Battle;
                                        GameData.ArriveSound.Play();
                                    }
                                }

                                    //if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner == GameData.Movements[EndOfTurnMoveIndex].Owner)
                                    //{
                                    //    // reinforcements...
                                    //    int LetterAdjuster = 0;
                                    //    if (GameData.Movements[EndOfTurnMoveIndex].Destination > 19)
                                    //    {
                                    //        LetterAdjuster = 52;
                                    //    }
                                    //    GameData.ClearStatLines();
                                    //    GameData.StatLine1 = ProgramStrings.PlanetSpacesIs();
                                    //    GameData.PLN1 = $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97 - LetterAdjuster)}";
                                    //    GameData.PLN1Line = 1;
                                    //    GameData.PLN1Pos = 8;
                                    //    GameData.PLN1Color = GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Color;
                                    //    GameData.StatLine2 = ProgramStrings.ThankfulForThe();
                                    //    GameData.StatLine3 = ProgramStrings.Reinforcements();
                                    //    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips += GameData.Movements[EndOfTurnMoveIndex].NumberOfShips;
                                    //    EndOfTurnSubState = EndOfTurnSubStates.Reinforcements;
                                    //}
                                    //else
                                    //{
                                    //    // attack
                                    //    GameData.AttackSound.Play();
                                    //    int LetterAdjuster = 0;
                                    //    if (GameData.Movements[EndOfTurnMoveIndex].Destination > 19)
                                    //    {
                                    //        LetterAdjuster = 52;
                                    //    }
                                    //    GameData.ClearStatLines();
                                    //    GameData.StatLine1 = ProgramStrings.PlanetSpacesIs();
                                    //    GameData.PLN1 = $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Destination + 97 - LetterAdjuster)}";
                                    //    GameData.PLN1Line = 1;
                                    //    GameData.PLN1Pos = 8;
                                    //    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner == 999)
                                    //    {
                                    //        GameData.PLN1Color = RLColor.LightBlue;
                                    //    }
                                    //    else
                                    //    {
                                    //        GameData.PLN1Color = GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Color;
                                    //    }
                                    //    LetterAdjuster = GameData.Movements[EndOfTurnMoveIndex].Origin > 19 ? 52 : 0;
                                    //    GameData.StatLine2 = ProgramStrings.UnderAttackBy();
                                    //    GameData.StatLine3 = ProgramStrings.Planet();
                                    //    GameData.PLN2 = $"{(char)(GameData.Movements[EndOfTurnMoveIndex].Origin + 97 - LetterAdjuster)}";
                                    //    GameData.PLN2Line = 3;
                                    //    GameData.PLN2Pos = 8;
                                    //    if (GameData.Movements[EndOfTurnMoveIndex].Owner == 999)
                                    //    {
                                    //        GameData.PLN2Color = RLColor.LightBlue;
                                    //    }
                                    //    else
                                    //    {
                                    //        GameData.PLN2Color = GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Origin].Color;
                                    //    }
                                    //    EndOfTurnSubState = EndOfTurnSubStates.PreBattle;
                                    //}
                            }
                            else
                            {
                                EndOfTurnSubState = EndOfTurnSubStates.None;
                                EndOfTurnMoveIndex++; // move on to next one - nothing to do for this one.
                            }
                        }
                        else if (EndOfTurnSubState == EndOfTurnSubStates.Battle)
                        {
                            if(WarSubState == 2)
                            {
                                if (advance_turn == 1)
                                {
                                  //  advance_turn = 0;
                                    if (whoseTurn == 0)
                                    {
                                        // defenders turn
                                        // do not get confused here - the defender is the one attacking, and in that respect is the attacker. think about that...

                                        if (defindex <= Defenders.Count - 1)
                                        {
                                            battle(2);

                                            if (GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count == 0)
                                            {
                                                WarSubState = 4; // battle done... // planet owner wins - nothing to do
                                            }
                                        }
                                        else
                                        {
                                            advance_turn = 1;
                                        }
                                        defindex++;
                                        whoseTurn = 1;
                                    }
                                    else
                                    {
                                        // attackers turn.
                                        if (attindex <= GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count - 1)
                                        {
                                            battle(3);

                                            bool battleover = (bool)(Defenders.Count == 0);

                                           // battleover = true;
                                           // Defenders.Clear();
                                           // GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips = 0;

                                            if (battleover)
                                            {
                                                WarSubState = 5; // attackerwins - planet changes hands.
                                                // ======================fsdf
                                                bool hasTransports = false;

                                                if (GameData.Movements[EndOfTurnMoveIndex].Owner < 2)
                                                {
                                                    // player only... - code to handle transports.

                                                    if (TransportShipIndices != null)
                                                    {
                                                        TransportShipIndices.Clear();
                                                    }

                                                    // updates ships planet
                                                    for (int s_index = 0; s_index < GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count; s_index++)
                                                    {
                                                        bool is_transport = false;

                                                        is_transport = GameData.GetShipTypeIndexForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].index) == 1 ? true : false;

                                                        // also check for transports that will be consumed.
                                                        if (is_transport)
                                                        {
                                                            // transport
                                                            if (TransportShipIndices == null)
                                                            {
                                                                TransportShipIndices = new List<int>();
                                                            }

                                                            TransportShipIndices.Add(GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]);
                                                            hasTransports = true;

                                                            // handle the transports updating the system now...  doesn't matter when we do this.
                                                            //1810 r=.2*(100-sf%(i,7)) ' not sure what system 7 is, but it is used to determine how much to upgrade.
                                                            double r = 0.2 * (double)(100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].systems[6]);

                                                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology += (int)r;
                                                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense += (int)r;

                                                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology = Math.Min(99, GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology);
                                                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense = Math.Min(99, GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense);

                                                         //   GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips--;  // transport was just consumed.
                                                        }
                                                    }

                                                    if (GameData.Movements[EndOfTurnMoveIndex].Owner < 2)
                                                    {
                                                        if (hasTransports)
                                                        {
                                                            TransportIndex = 0;
                                                            EndOfTurnSubState = EndOfTurnSubStates.Transports;
                                                        }
                                                        else
                                                        {
                                                            EndOfTurnSubState = EndOfTurnSubStates.Results;
                                                        }
                                                    }
                                                    
                                                }

                                                // ======================fsdf

                                                // ========================fsdf2
                                                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner = GameData.Movements[EndOfTurnMoveIndex].Owner;
                                                if (GameData.Movements[EndOfTurnMoveIndex].Owner < 2)
                                                {
                                                    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Visited[GameData.Movements[EndOfTurnMoveIndex].Owner] = 1;
                                                }
                                                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips += GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count;

                                                // updates ships planet
                                                for (int s_index = 0; s_index < GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count; s_index++)
                                                {
                                                    GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[s_index]].system = GameData.Movements[EndOfTurnMoveIndex].Destination;
                                                }

                                                if (hasTransports)
                                                {
                                                    // remove them from existence
                                                    for (int i=0; i < TransportShipIndices.Count; i++)
                                                    {
                                                        GameData.Ships[TransportShipIndices[i]].alive = false;
                                                    }
                                                }
                                                // ========================fsdf2

                                            }
                                        }
                                        else
                                        {
                                            advance_turn = 1;
                                        }
                                        attindex++;
                                        whoseTurn = 0;
                                    }

                                    if (advance_turn == 1)
                                    {
                                        if (defindex > Defenders.Count - 1 && attindex > GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count - 1)
                                        {
                                            // all ships have fired - reset and let battle continue.
                                            defindex = 0;
                                            attindex = 0;
                                            whoseTurn = 0;
                                            //attackerMessage = string.Empty;
                                            //advance_turn = 1;
                                            System.Threading.Thread.Sleep(1750);
                                            // WarSubState = 3;
                                        }
                                    }
                                }

                                if (Defenders.Count() > 2 && GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count() > 2)
                                {
                                    // in summary mode
                                    advance_turn = 1;
                                } else
                                {
                                    // dropping out of summary mode
                                    attackerMessage = string.Empty;
                                    defenderMessage = string.Empty;
                                    damageMessage = string.Empty;
                                    destroyedMessage = string.Empty;

                                    advance_turn = 1;
                                }
                            }
                          //  }



                            //BattleCount++;
                            //if (BattleCount > 10) // delay for battle messages here...  
                            //{
                            //    bool missed = false;
                            //    if (currentAttacker == 0)
                            //    {
                            //        // defender attacks 
                            //        if (GameData.PlaySounds)
                            //        {
                            //            GameData.NoHitDefSound.Play();
                            //            Thread.Sleep(450);
                            //        }
                            //        if (GameData.r.Next(1, 100) > (int)((.8 * GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips / (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips + GameData.Movements[EndOfTurnMoveIndex].NumberOfShips) + .03) * 100))
                            //        {
                            //            missed = true;
                            //        }

                            //        if (!missed)
                            //        {
                            //            if (GameData.PlaySounds)
                            //            {
                            //                GameData.HitDefSound.Play();
                            //                Thread.Sleep(350);
                            //            }
                            //            //GameData.NoHitSound.Play();
                            //            GameData.Movements[EndOfTurnMoveIndex].NumberOfShips--; // this is the attacking force
                            //        }
                            //        GameData.CurrentAttackerIndex = GameData.CurrentAttackerIndex + 1;
                            //        if (GameData.CurrentAttackerIndex > GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips)
                            //        {
                            //            GameData.CurrentAttackerIndex = 0;
                            //            currentAttacker = 1;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        // attacker attacks

                            //        // giv e thosw more3 time here.
                            //        if (GameData.PlaySounds)
                            //        {
                            //            GameData.NoHitSound.Play();
                            //            Thread.Sleep(400);
                            //        }
                            //        if (GameData.r.Next(1, 100) > (int)((.8 * GameData.Movements[EndOfTurnMoveIndex].NumberOfShips / (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips + GameData.Movements[EndOfTurnMoveIndex].NumberOfShips) + .03) * 100))
                            //        {
                            //            missed = true;
                            //        }

                            //        if (!missed)
                            //        {
                            //            if (GameData.PlaySounds)
                            //            {
                            //                GameData.HitDefSound.Play();
                            //                Thread.Sleep(350);
                            //            }
                            //            // GameData.NoHitSound.Play();
                            //            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips--; // this is the defending force
                            //        }
                            //        GameData.CurrentAttackerIndex = GameData.CurrentAttackerIndex + 1;
                            //        if (GameData.CurrentAttackerIndex > GameData.Movements[EndOfTurnMoveIndex].NumberOfShips)
                            //        {
                            //            GameData.CurrentAttackerIndex = 0;
                            //            currentAttacker = 0;
                            //        }
                            //    }
                            //    // the way the other program works is to give each ship a chance to fire. (roll for initiative?)
                            //    // it will either hit or miss...
                            //    // when ships are run out, let other team take a turn...
                            //    // chance to miss for attacker is.
                            //    // rnd gives you a number from 0 to 1
                            //    // IF RND > G1 * numattackers / (numattackers + numdefenders) + G2 THEN 1440
                            //    // for defender to miss, it is this.
                            //    // IF RND > G1 * numdefenders / (numattackers + numdefenders) + G2 THEN 1440
                            //    // G1 = .8: G2 = .03 // 

                            //    BattleCount = 0;
                            //    if (GameData.Movements[EndOfTurnMoveIndex].NumberOfShips == 0)
                            //    {
                            //        GameData.ClearStatLines();
                            //        GameData.StatLine1 = ProgramStrings.TheDefenders();
                            //        GameData.StatLine2 = ProgramStrings.SurvivedThe();
                            //        GameData.StatLine3 = ProgramStrings.Attack();
                            //        EndOfTurnSubState = EndOfTurnSubStates.Results;
                            //    }
                            //    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips == 0)
                            //    {
                            //        GameData.ClearStatLines();
                            //        GameData.StatLine1 = ProgramStrings.TheAttackersWonPeriod(); // Planet ? has fallen?
                            //        GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner = GameData.Movements[EndOfTurnMoveIndex].Owner; // change ownership of planet...
                            //        GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips = GameData.Movements[EndOfTurnMoveIndex].NumberOfShips; // put ships in place...
                            //        EndOfTurnSubState = EndOfTurnSubStates.Results;
                            //    }
                            //}
                        }
                    }
                    //====================================
                }
            }

            // ======================================
            //    // throttle this to process all for player 1, then all for p2 etc???

            //if (GameData.Movements != null)
            //{
            //    for (int m_index = GameData.Movements.Count - 1; m_index > -1; m_index--)
            //    {
            //        GameData.Movements[m_index].NumTurns--;
            //        if (GameData.Movements[m_index].NumTurns <= 0)
            //        {
            //            if (GameData.Planets[GameData.Movements[m_index].Destination].Owner == 999)
            //            {
            //                // unclaimed?
            //                List<string> s = GameData.Planets[GameData.Movements[m_index].Destination].ShipTypesAndNumber();
            //            }
            //            else
            //            {
            //                // has an owner
            //                if (GameData.Planets[GameData.Movements[m_index].Destination].Owner == GameData.Movements[m_index].Owner)
            //                {
            //                    List<string> s = GameData.Planets[GameData.Movements[m_index].Destination].ShipTypesAndNumber();

            //                    // reinforcements
            //                }
            //                else
            //                {

            //                    // WAR!!!
            //                }
            //            }
            //        }
            //    }
            //}

            //// handle starbase ops

            //GameData.CurrentPlayer = 1;
            //nextState = States.MainGameLoop;
            //stateChanged = true;
            // ======================================
        }

        private struct ShipBattleInfo
        {
            public double power;
            public int numTorps;
            public bool fireTorps;
        }

        private ShipBattleInfo getShipBattleInfo(int index)
        {
            ShipBattleInfo result = new ShipBattleInfo();

            // this could all be made a function that just takes Defenders[defindex] and returns a struct filled with the values.
            double basePower = GameData.ShipTypes[GameData.GetShipTypeIndexForIndex(GameData.Ships[index].index)].maxPower;
            result.power = basePower * .1 * (100 - GameData.Ships[index].systems[3]) * (1 + (double)GameData.Ships[index].experience / 40) * (1 - (double)GameData.Ships[index].systems[2] / 200);

            result.numTorps = (int)(basePower * .15 * (100 - GameData.Ships[index].systems[4]));
            // phaser damage (system[4] phasers is higher than (more damaged than) system[5] photon tubes and photon torpedo count > 0
            if ((GameData.Ships[index].systems[3] > GameData.Ships[index].systems[4]) && GameData.Ships[index].torpedoes > 0)
            {
                result.fireTorps = true;
            }

            if (result.numTorps > GameData.Ships[index].torpedoes)
            {
                result.fireTorps = false;
            }
            return result;
        }

        private void battle(int whichSide)
        {
            // whichSide will be 0 if the defender (planet owner) is attacking, 1 if the attacker is attacking.

            int tgt = 0;
            double attBasePower = 0;
            double attPower = 0;
            bool fireTorps = false;
            int numTorps = 0;
            double defBasePower = 0;
            double defPower = 0;
            bool planDefenseTargeted = false;

            if (whichSide > 1)
            {
                whichSide -= 2;
                battle2(whichSide);
            }
            else
            {

                if (whichSide == 0)
                {
                    // planet owner attacking - find target in movements fleet.
                    // fleet is defender.

                    // defindex is the index of attacking ship.

                    tgt = GameData.r.Next(0, GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count);

                    if (Defenders[defindex] == 999)
                    {
                        attackerMessage = "Planetary Defense";
                        attPower = GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense * 15;
                        if (GameData.r.Next(0, 10) > 4)
                        {
                            fireTorps = true;
                            numTorps = (int)attPower;
                        }
                        else
                        {
                            fireTorps = false;
                        }
                    }
                    else
                    {
                        if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                        {
                            // planet (defender) is attacking and it is a computer.
                            int s_type = GameData.Ships[Defenders[defindex]].index % 50;
                            attackerMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)s_type/10].name; // etc GameData.GetShipNameForIndex(GameData.Ships[Defenders[defindex]].index);
                            //Defenders[defindex]

                            // i=ap%(at)*.1*(100-ad%(at)) // attacker.

                            attBasePower = GameData.Ships[Defenders[defindex]].systems[1];  // system 1 for comp ships is the power adjusted by the tech.
                            attPower = attBasePower *.1 * (100 - GameData.Ships[Defenders[defindex]].systems[0]);

                            // handle torps here?  (random)?
                            numTorps = 0;
                            fireTorps = false;
                        } 
                        else
                        {
                            attackerMessage = GameData.GetShipNameForIndex(GameData.Ships[Defenders[defindex]].index);

                            ShipBattleInfo sbi = getShipBattleInfo(Defenders[defindex]);

                            attPower = sbi.power;
                            numTorps = sbi.numTorps;
                            fireTorps = sbi.fireTorps;
                        }
                    }

                    // is defender (the ship from the fleet) a computer player?
                    if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                    {
                        // line 3775 in ge3 source code.
                        int workIndex = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].index % 50;
                        defBasePower = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].systems[1];  // system 1 for comp ships is the power adjusted by the tech.
                        defPower = defBasePower * .1 * (100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].systems[0]) + 5;
                    }
                    else
                    {
                        defBasePower = GameData.ShipTypes[GameData.GetShipTypeIndexForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].index)].maxPower;
                        // the systems are 0 based.  
                        defPower = ((defBasePower * .1 * (100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].systems[7])) * (1 + (double)GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].experience / 20) * (1.1 - (double)GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].systems[1] / 150) + 5);
                    }
                }
                else
                {
                    // ship in movement fleet is the attacker.
                    ShipBattleInfo sbi;
                    if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                    {
                        // comp is attacker - fleet attacking planet.
                        int workIndex = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]].index % 50;
                        attackerMessage = GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)(workIndex / 10)].name;

                        attBasePower = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]].systems[1];  // system 1 for comp ships is the power adjusted by the tech.
                        attPower = attBasePower * .1 * (100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]].systems[0]);

                        // handle firing of torps here (completely random - cosmetic (auditory) only - no difference...)
                        numTorps = 0;
                        fireTorps = false;
                    }
                    else
                    {
                        attackerMessage = GameData.ShipNames[GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]].index];
                        sbi = getShipBattleInfo(GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]);

                        attPower = sbi.power;
                        numTorps = sbi.numTorps;
                        fireTorps = sbi.fireTorps;
                    }
                    tgt = GameData.r.Next(0, Defenders.Count);

                    // rest of code from attacker attacking.
                    if (Defenders[tgt] == 999)
                    {
                        // defBasePower calculated different than a ship?
                        defPower = GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense * 15 + 5;
                        planDefenseTargeted = true;
                            //df%(sy)*15+5
                    }
                    else
                    {
                        if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                        {

                            // j=ap%(tg)*.1*(100-ad%(tg))+5

                            int workIndex = GameData.Ships[Defenders[tgt]].index % 50;

                            //   FIX THESE
                            defBasePower = GameData.Ships[Defenders[tgt]].systems[1];   // system 1 for comp ships is the power adjusted by the tech.
                            // the systems are 0 based.  
                            defPower = (defBasePower * .1 * (100 - GameData.Ships[Defenders[tgt]].systems[0])) + 5;
                        }
                        else
                        {
                            defBasePower = GameData.ShipTypes[GameData.GetShipTypeIndexForIndex(GameData.Ships[Defenders[tgt]].index)].maxPower;
                            // the systems are 0 based.  
                            defPower = ((defBasePower * .1 * (100 - GameData.Ships[Defenders[tgt]].systems[7])) * (1 + (double)GameData.Ships[Defenders[tgt]].experience / 20) * (1.1 - (double)GameData.Ships[Defenders[tgt]].systems[1] / 150) + 5);
                        }
                    }
                }

                // draw attacker message.
                attackerMessage += " fires...";
                Render(Declarations.rootConsole);  // force this to draw here - seems to cause no problems (thank goodness!)

                // sound effects for attack.
                if (fireTorps)
                {
                    // how many torps to fire
                    int torpCount = Math.Max(Math.Min(numTorps / 100, 19), 0);
                    GameData.TorpSounds[torpCount].PlaySync();
                }
                else
                {
                    int index = convertDamageToSoundIndex(attPower);
                    GameData.PhaserSounds[index].PlaySync();
                }

                double netDamage = attPower / defPower;
                int adjustedDamage = adjustDamage(netDamage);

                if (whichSide == 0)
                {
                    // planet owner attacking
                    if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                    {
                        // comp defender - taken from fleetindices.
                        //GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " scoutship"; // etc GameData.GetShipNameForIndex(GameData.Ships[Defenders[defindex]].index);

                        int workIndex = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].index % 50;
                        defenderMessage = GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)(workIndex / 10)].name;
                    
                        //GameData.GetShipNameForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].index);
                    }
                    else
                    {
                        defenderMessage = GameData.GetShipNameForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].index);
                    }
                }
                else
                {
                    // player attacking
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                    {
                        if (Defenders[tgt] == 999)
                        {
                            // planetary defense
                            defenderMessage = "Planetary Defense";
                        }
                        else
                        {
                            if (GameData.Ships[Defenders[tgt]].index > 200)
                            {
                                defenderMessage = "Starbase " + (GameData.Ships[Defenders[tgt]].index - 200).ToString();
                            }
                            else
                            {
                                int workIndex = GameData.Ships[Defenders[tgt]].index % 50;
                                defenderMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)(workIndex / 10)].name; // etc GameData.GetShipNameForIndex(GameData.Ships[Defenders[defindex]].index);
                            }
                        }
                    }
                    else
                    {
                        defenderMessage = GameData.GetShipNameForIndex(GameData.Ships[Defenders[tgt]].index); // show ship type here?  I think so.
                    }

                }

                defenderMessage += " takes ";
                Render(Declarations.rootConsole);  // force this to draw here - seems to cause no problems (thank goodness!)
                System.Threading.Thread.Sleep(1000); // got all the keys to the kingdom now.

                // damage sound here 

                shaker(adjustedDamage);

                damageMessage = GameData.Damages[adjustedDamage] + " damage";
                Render(Declarations.rootConsole);  // force this to draw here - seems to cause no problems (thank goodness!)

                System.Threading.Thread.Sleep(1000); // got all the keys to the kingdom now.

                int destroyed = 0;
                int victimIndex = 0;
                int victimComputer = 0;

                // calculate actual damage.
                // ===========================
                // d (c64 world) is netDamage (c# world)
                if (whichSide == 0)
                {
                    // planetowner attacking invaders - no chance of plan defense
                    victimIndex = GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt];
                    // determine if victim is computer here.
                    if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                    {
                        victimComputer = 1;
                    }
                }
                else
                {
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                    {
                        victimComputer = 1;
                    }
                    
                    // attacker is fleet - defender is planet.  could be attacking planetary defense.
                    if (Defenders[tgt] != 999)
                    {
                        victimIndex = Defenders[tgt];
                    }
                }
            
                if (planDefenseTargeted)
                {
                    // different way of calculating damage.
                    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology -= (int)netDamage * 4;
                    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense -= (int)netDamage * 8;
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology < 1)
                    {
                        GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology = 0;
                    }
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense < 1)
                    {
                        GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense = 0;
                        destroyed = 1;
                    }
                }
                else
                {
                    if (victimComputer != 0)
                    {
                        GameData.Ships[victimIndex].systems[0] = GameData.Ships[victimIndex].systems[0] + (int)(15 * netDamage);
                        if (GameData.Ships[victimIndex].systems[0] > 98)
                        {
                            destroyed = 1;
                        }
                        else
                        {
                            destroyed = 0;
                        }
                    }
                    else
                    {
                        // player destroy calculation
                        GameData.Ships[victimIndex].systems[7] = GameData.Ships[victimIndex].systems[7] + (int)(15 * netDamage);

                        if (GameData.Ships[victimIndex].systems[7] > 99)
                        {
                            GameData.Ships[victimIndex].systems[7] = 99;
                            netDamage = netDamage * 2;
                        }
                        if (adjustedDamage > 5)
                        {
                            // hit every system.
                            for (int x = 0; x < 7; x++)
                            {
                                GameData.Ships[victimIndex].systems[x] = GameData.Ships[victimIndex].systems[x] + (int)(GameData.Systems[x].maxDamagePerTurn * netDamage) + 1;
                                if (GameData.Ships[victimIndex].systems[x] > 99)
                                {
                                    GameData.Ships[victimIndex].systems[x] = 100;
                                }
                            }
                        }
                        else
                        {
                            for (int x = 0; x < (int)(adjustedDamage / 1.5); x++)
                            {
                                int sysindex = GameData.r.Next(0, GameData.Systems.Count() - 1);
                                GameData.Ships[victimIndex].systems[sysindex] = GameData.Ships[victimIndex].systems[sysindex] + (int)(GameData.Systems[x].maxDamagePerTurn * netDamage) + 1;
                                if (GameData.Ships[victimIndex].systems[sysindex] > 99)
                                {
                                    GameData.Ships[victimIndex].systems[sysindex] = 100;
                                }
                            }
                        }
                        if (GameData.Ships[victimIndex].systems[6] < 80 && GameData.Ships[victimIndex].systems[5] < 90)
                        {
                            // survived
                            destroyed = 0;
                        }
                        else
                        {
                            destroyed = 1;
                        }
                    }
                }

                if (destroyed == 1)
                {
                    if (whichSide == 0)
                    {
                        GameData.Movements[EndOfTurnMoveIndex].FleetIndices.RemoveAt(tgt);
                        GameData.Ships[victimIndex].alive = false;
                    }
                    else
                    {
                        if (planDefenseTargeted)
                        {
                            Defenders.RemoveAt(tgt);
                        }
                        else
                        {
                            // adjust ships on planet to account for one that was destroyed.
                            GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips--;  // ship was just destroyed.
                            Defenders.RemoveAt(tgt);
                            GameData.Ships[victimIndex].alive = false;
                        }
                    }
                    destroyedMessage = "* * * DESTROYED * * *";
                }
                else
                {
                    if (planDefenseTargeted)
                    {
                        damageMessage += " - rating " + GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense.ToString();
                    }
                    else
                    {
                        if (victimComputer != 0)
                        {
                            damageMessage += " - shields " + (100 - GameData.Ships[victimIndex].systems[0]).ToString() + "%";
                        }
                        else
                        {
                            damageMessage += " - shields " + (100 - GameData.Ships[victimIndex].systems[7]).ToString() + "%";
                        }
                    }
                }
                Render(Declarations.rootConsole);  // force this to draw here - seems to cause no problems (thank goodness!)

                // delay
                System.Threading.Thread.Sleep(2000); // got all the keys to the kingdom now.

              //  attackerMessage = string.Empty;
                defenderMessage = string.Empty;
                damageMessage = string.Empty;
                destroyedMessage = string.Empty;
            
                //i = (int)(pw * 0.1 * (100 - sf4) * (1.0 + ex / 40) * (1 - sf3 / 200));
                //attackerMessage += " - " + GameData.ShipNames[GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].index];//  + " dmg -- " + damage.ToString();
                // GameData.Movements[EndOfTurnMoveIndex].FleetIndices.RemoveAt(tgt);
                // GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].alive = false;
            }

        }

        private ShipBattleInfo SetUpPlanetDefense()
        {
            ShipBattleInfo result = new ShipBattleInfo();
            attackerMessage = "Planetary Defense";
            result.power = GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense * 15;
            if (GameData.r.Next(0, 10) > 4)
            {
                result.fireTorps = true;
                result.numTorps = (int)result.power;
            }
            else
            {
                result.fireTorps = false;
            }
            return result;
        }

        private void battle2(int whichSide)
        {
            // whichSide will be 0 if the defender (planet owner) is attacking, 1 if the attacker is attacking.

            int deftarget = 0; // target defender is firing at (index into fleetindices)
            int flttarget = 0; // target fleet is firing at (index into defenders)
            double attBasePower = 0;
            double attPower = 0;
            bool fireTorps = false;
            int numTorps = 0;
            double defBasePower = 0;
            double defPower = 0;
            bool planDefenseTargeted = false;
            bool summaryOnly = true;

            if (Defenders.Count() < 3|| GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count() < 3)
            {
                summaryOnly = false;
            }
            else
            {
                attackerMessage = "Attackers: " + GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count.ToString();
                defenderMessage = "Defenders: " + Defenders.Count().ToString();
                destroyedMessage = string.Empty;
                damageMessage = string.Empty;
                Render(Declarations.rootConsole);
            }

            //
            // defenderMessage - 3, 18
            // damageMessage - 3, 20

            if (whichSide == 0)
            {
                // planet owner (defender) is attacking ship in movement fleet. - find target in movements fleet.
                // ===============================================================================================

                // basically this needs to set attPower and defPower and the messages.  

                deftarget = GameData.r.Next(0, GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count);

                if (Defenders[defindex] == 999)
                {
                    ShipBattleInfo sbi = SetUpPlanetDefense();
                    if (summaryOnly)
                    {
                        attackerMessage = "Attackers: " + GameData.Movements[EndOfTurnMoveIndex].FleetIndices.Count.ToString(); // overwrite message set in function above.
                    }
                    attPower = sbi.power;
                    fireTorps = sbi.fireTorps;
                    numTorps = sbi.numTorps;
                }
                else
                {
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                    {
                        // planet (defender) is attacking and it is a computer.
                        if (!summaryOnly)
                        {
                            if (GameData.Ships[Defenders[defindex]].index > 199)
                            {
                                // starbase
                                attackerMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " Starbase";
                            }
                            else
                            {
                                int s_type = GameData.Ships[Defenders[defindex]].index % 50;
                                attackerMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)s_type / 10].name; // etc GameData.GetShipNameForIndex(GameData.Ships[Defenders[defindex]].index);
                            }
                        }
                        //Defenders[defindex]

                        // i=ap%(at)*.1*(100-ad%(at)) // attacker.
                        attBasePower = GameData.Ships[Defenders[defindex]].systems[1];  // system 1 for comp ships is the power adjusted by the tech.
                        attPower = attBasePower * .1 * (100 - GameData.Ships[Defenders[defindex]].systems[0]);

                        if (GameData.r.Next(0,10) > 4)
                        {
                            numTorps = (int)attPower;
                            fireTorps = true;
                        }
                        else
                        {
                            numTorps = 0;
                            fireTorps = false;
                        }
                    }
                    else
                    {
                        if (!summaryOnly)
                        {
                            attackerMessage = GameData.GetShipNameForIndex(GameData.Ships[Defenders[defindex]].index);
                        }

                        ShipBattleInfo sbi = getShipBattleInfo(Defenders[defindex]);

                        attPower = sbi.power;
                        numTorps = sbi.numTorps;
                        fireTorps = sbi.fireTorps;
                    }
                }

                // is defender (the ship from the fleet) a computer player?
                if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                {
                    // line 3775 in ge3 source code.
                    //int s_type = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[target]].index % 50;
                    defBasePower = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].systems[1];  // system 1 for comp ships is the power adjusted by the tech.
                    defPower = defBasePower * .1 * (100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].systems[0]) + 5;
                }
                else
                {
                    defBasePower = GameData.ShipTypes[GameData.GetShipTypeIndexForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].index)].maxPower;
                    // the systems are 0 based.  
                    defPower = ((defBasePower * .1 * (100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].systems[7])) * (1 + (double)GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].experience / 20) * (1.1 - (double)GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].systems[1] / 150) + 5);
                }
            }
            else
            {
                // attacker is a ship in movement fleet, planet is being attacked.

                // find target...
                flttarget = GameData.r.Next(0, Defenders.Count);

                ShipBattleInfo sbi = new ShipBattleInfo();

                if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                {
                    // comp is attacker - fleet attacking planet.
                    if (!summaryOnly)
                    {
                        int s_type = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]].index % 50;
                        attackerMessage = GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)(s_type / 10)].name;
                    }

                    attBasePower = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]].systems[1];  // system 1 for comp ships is the power adjusted by the tech.
                    attPower = attBasePower * .1 * (100 - GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]].systems[0]);

                    if (GameData.r.Next(0,10) > 4)
                    {
                        numTorps = (int)attPower;
                        fireTorps = true;
                    }
                    else
                    {
                        numTorps = 0;
                        fireTorps = false;
                    }
                }
                else
                {
                    if (!summaryOnly)
                    {
                        attackerMessage = GameData.ShipNames[GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]].index];
                    }
                    sbi = getShipBattleInfo(GameData.Movements[EndOfTurnMoveIndex].FleetIndices[attindex]);

                    attPower = sbi.power;
                    numTorps = sbi.numTorps;
                    fireTorps = sbi.fireTorps;
                }
                
                // rest of code from attacker attacking.
                if (Defenders[flttarget] == 999)
                {
                    // defBasePower calculated different than a ship?
                    defPower = GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense * 15 + 5;
                    planDefenseTargeted = true;
                    //df%(sy)*15+5
                }
                else
                {
                    if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                    {
                       // j=ap%(tg)*.1*(100-ad%(tg))+5

                       // int workIndex = GameData.Ships[Defenders[target]].index % 50;
                        defBasePower = GameData.Ships[Defenders[flttarget]].systems[1];   // system 1 for comp ships is the power adjusted by the tech.
                        // the systems are 0 based.  
                        defPower = (defBasePower * .1 * (100 - GameData.Ships[Defenders[flttarget]].systems[0])) + 5;
                    }
                    else
                    {
                        defBasePower = GameData.ShipTypes[GameData.GetShipTypeIndexForIndex(GameData.Ships[Defenders[flttarget]].index)].maxPower;
                        // the systems are 0 based.  
                        defPower = ((defBasePower * .1 * (100 - GameData.Ships[Defenders[flttarget]].systems[7])) * (1 + (double)GameData.Ships[Defenders[flttarget]].experience / 20) * (1.1 - (double)GameData.Ships[Defenders[flttarget]].systems[1] / 150) + 5);
                    }
                }
            }

            double netDamage = attPower / defPower;
            int adjustedDamage = adjustDamage(netDamage);

            // draw attacker message.
            if (!summaryOnly)
            {
                attackerMessage += " fires...";
                Render(Declarations.rootConsole);  // force this to draw here - seems to cause no problems (thank goodness!)

                // sound effects for attack.
                if (fireTorps)
                {
                    // how many torps to fire
                    int torpCount = Math.Max(Math.Min(numTorps / 100, 19), 0); // subscript 0 is firing 1 torpedo.
                    GameData.TorpSounds[torpCount].PlaySync();
                }
                else
                {
                    int index = convertDamageToSoundIndex(attPower);
                    GameData.PhaserSounds[index].PlaySync();
                }

                if (whichSide == 0)
                {
                    // planet owner attacking
                    if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                    {
                        // comp defender - taken from fleetindices.
                        //GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " scoutship"; // etc GameData.GetShipNameForIndex(GameData.Ships[Defenders[defindex]].index);

                        int s_type = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].index % 50;
                        defenderMessage = GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)(s_type / 10)].name;

                        //GameData.GetShipNameForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].index);
                    }
                    else
                    {
                        defenderMessage = GameData.GetShipNameForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].index);
                    }
                }
                else
                {
                    // planet invader attacking
                    if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                    {
                        if (Defenders[flttarget] == 999)
                        {
                            // they targeted planetary defense
                            defenderMessage = "Planetary Defense";
                        }
                        else
                        {
                            if (GameData.Ships[Defenders[flttarget]].index > 200)
                            {
                                //defenderMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " Starbase " + (GameData.Ships[Defenders[target]].index - 200).ToString();
                                defenderMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " Starbase";
                            }
                            else
                            {
                                int s_type = GameData.Ships[Defenders[flttarget]].index % 50;
                                defenderMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)(s_type / 10)].name; // etc GameData.GetShipNameForIndex(GameData.Ships[Defenders[defindex]].index);
                            }
                        }
                    }
                    else
                    {
                        defenderMessage = GameData.GetShipNameForIndex(GameData.Ships[Defenders[flttarget]].index); // show ship type here?  I think so.
                    }

                }

                defenderMessage += " takes ";
                Render(Declarations.rootConsole);  // force this to draw here - seems to cause no problems (thank goodness!)
                System.Threading.Thread.Sleep(1000); // got all the keys to the kingdom now.

                // damage sound here 
                GameData.ExplosionSounds[adjustedDamage, GameData.r.Next(0, 4)].Play();

                shaker(adjustedDamage);

                damageMessage = GameData.Damages[adjustedDamage] + " damage";
                Render(Declarations.rootConsole);  // force this to draw here - seems to cause no problems (thank goodness!)

                System.Threading.Thread.Sleep(1000); // got all the keys to the kingdom now.
            }

            int destroyed = 0;
            int victimIndex = 0;
            int victimComputer = 0;

            // calculate actual damage.
            // ===========================
            // d (c64 world) is netDamage (c# world)
            if (whichSide == 0)
            {
                // planetowner attacking invaders - no chance of plan defense
                victimIndex = GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget];
                // determine if victim is computer here.
                if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                {
                    victimComputer = 1;
                }
            }
            else
            {
                // planet invader attacking
                if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                {
                    victimComputer = 1;
                }

                // attacker is fleet - defender is planet.  could be attacking planetary defense.
                if (Defenders[flttarget] != 999)
                {
                    victimIndex = Defenders[flttarget];
                }
            }

            if (planDefenseTargeted)
            {
                // different way of calculating damage.
                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology -= (int)netDamage * 4;
                GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense -= (int)netDamage * 8;
                if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology < 1)
                {
                    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Technology = 0;
                }
                if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense < 1)
                {
                    GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense = 0;
                    destroyed = 1;
                }
            }
            else
            {
                if (victimComputer != 0)
                {
                    GameData.Ships[victimIndex].systems[0] = GameData.Ships[victimIndex].systems[0] + (int)(15 * netDamage);
                    if (GameData.Ships[victimIndex].systems[0] > 98)
                    {
                        destroyed = 1;
                    }
                    else
                    {
                        destroyed = 0;
                    }
                }
                else
                {
                    // player destroy calculation
                    GameData.Ships[victimIndex].systems[7] = GameData.Ships[victimIndex].systems[7] + (int)(15 * netDamage);

                    if (GameData.Ships[victimIndex].systems[7] > 99)
                    {
                        GameData.Ships[victimIndex].systems[7] = 99;
                        netDamage = netDamage * 2;
                    }
                    if (adjustedDamage > 5)
                    {
                        // hit every system.
                        for (int x = 0; x < 7; x++)
                        {
                            GameData.Ships[victimIndex].systems[x] = GameData.Ships[victimIndex].systems[x] + (int)(GameData.Systems[x].maxDamagePerTurn * netDamage) + 1;
                            if (GameData.Ships[victimIndex].systems[x] > 99)
                            {
                                GameData.Ships[victimIndex].systems[x] = 100;
                            }
                        }
                    }
                    else
                    {
                        for (int x = 0; x < (int)(adjustedDamage / 1.5); x++)
                        {
                            int sysindex = GameData.r.Next(0, GameData.Systems.Count() - 1);
                            GameData.Ships[victimIndex].systems[sysindex] = GameData.Ships[victimIndex].systems[sysindex] + (int)(GameData.Systems[x].maxDamagePerTurn * netDamage) + 1;
                            if (GameData.Ships[victimIndex].systems[sysindex] > 99)
                            {
                                GameData.Ships[victimIndex].systems[sysindex] = 100;
                            }
                        }
                    }
                    if (GameData.Ships[victimIndex].systems[6] < 80 && GameData.Ships[victimIndex].systems[5] < 90)
                    {
                        // survived
                        destroyed = 0;
                    }
                    else
                    {
                        destroyed = 1;
                    }
                }
            }

            if (destroyed == 1)
            {
                if (whichSide == 0)
                {
                    if (summaryOnly)
                    {
                        if (GameData.Movements[EndOfTurnMoveIndex].Owner > 2)
                        {
                            int s_type = GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].index % 50;
                            destroyedMessage = GameData.Races[GameData.EnemiesInfo[GameData.Movements[EndOfTurnMoveIndex].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)(s_type / 10)].name;
                        }
                        else
                        {
                            destroyedMessage = GameData.GetShipNameForIndex(GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[deftarget]].index);
                        }
                    }
                    GameData.Movements[EndOfTurnMoveIndex].FleetIndices.RemoveAt(deftarget);
                    GameData.Ships[victimIndex].alive = false;
                }
                else
                {
                    if (planDefenseTargeted)
                    {
                        if (summaryOnly)
                        {
                            destroyedMessage = "Planetary Defense";
                        }
                        Defenders.RemoveAt(flttarget);
                    }
                    else
                    {
                        // adjust ships on planet to account for one that was destroyed.
                        GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].NumShips--;  // ship was just destroyed.
                        if (summaryOnly)
                        {
                            if (GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner > 2)
                            {
                                if (GameData.Ships[Defenders[flttarget]].index > 200)
                                {
                                    destroyedMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " Starbase";
                                }
                                else
                                {
                                    int s_type = GameData.Ships[Defenders[flttarget]].index % 50;
                                    destroyedMessage = GameData.Races[GameData.EnemiesInfo[GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Owner - 3].EnemyIndex].name + " " + GameData.ShipTypes[(int)(s_type / 10)].name;
                                }
                            }
                            else
                            {
                                destroyedMessage = GameData.GetShipNameForIndex(GameData.Ships[Defenders[flttarget]].index); // show ship type here?  I think so.
                            }
                        }
                        Defenders.RemoveAt(flttarget);
                        GameData.Ships[victimIndex].alive = false;
                    }
                }

                if (!summaryOnly)
                {
                    destroyedMsgStartPos = 10;
                    destroyedMessage = "* * * DESTROYED * * *";
                }
                else
                {
                    destroyedMsgStartPos = 4;
                    destroyedMessage += " destroyed.";
                }

                Render(Declarations.rootConsole);
                System.Threading.Thread.Sleep(2000);
            }
            else
            {
                if (!summaryOnly)
                {
                    if (planDefenseTargeted)
                    {
                        damageMessage += " - rating " + GameData.Planets[GameData.Movements[EndOfTurnMoveIndex].Destination].Defense.ToString();
                    }
                    else
                    {
                        if (victimComputer != 0)
                        {
                            damageMessage += " - shields " + (100 - GameData.Ships[victimIndex].systems[0]).ToString() + "%";
                        }
                        else
                        {
                            damageMessage += " - shields " + (100 - GameData.Ships[victimIndex].systems[7]).ToString() + "%";
                        }
                    }
                }
            }

            if (!summaryOnly)
            {
                Render(Declarations.rootConsole);  // force this to draw here - seems to cause no problems (thank goodness!)

                // delay
                System.Threading.Thread.Sleep(2000); // got all the keys to the kingdom now.
            }

            // attackerMessage = string.Empty;
            // defenderMessage = string.Empty;
            // damageMessage = string.Empty;
            // destroyedMessage = string.Empty;

            //i = (int)(pw * 0.1 * (100 - sf4) * (1.0 + ex / 40) * (1 - sf3 / 200));
            //attackerMessage += " - " + GameData.ShipNames[GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].index];//  + " dmg -- " + damage.ToString();
            // GameData.Movements[EndOfTurnMoveIndex].FleetIndices.RemoveAt(tgt);
            // GameData.Ships[GameData.Movements[EndOfTurnMoveIndex].FleetIndices[tgt]].alive = false;
        }

        private void shaker(int damage)
        {
            Rect OriginalRect = new Rect();
            int shakerAmount = 0;

            if (damage == 1)
            {
                shakerAmount = 1;
            }
            if (damage == 2)
            {
                shakerAmount = 1;
            }
            if (damage == 3)
            {
                shakerAmount = 2;
            }
            if (damage == 4)
            {
                shakerAmount = 6;
            }
            if (damage == 5)
            {
                shakerAmount = 10;
            }
            if (damage == 6)
            {
                shakerAmount = 14;
            }
            if (damage == 7)
            {
                shakerAmount = 20;
            }
            GetWindowRect(Declarations.handle, ref OriginalRect);
            int new_x = 0, new_y = 0;

            for (int i=0; i<shakerAmount; i++)
            {
                new_x = OriginalRect.Left + GameData.r.Next(1, 10);
                new_y = OriginalRect.Top + GameData.r.Next(1, 10);
                SetWindowPos(Declarations.handle, 0, new_x, new_y, OriginalRect.Right - OriginalRect.Left, OriginalRect.Bottom - OriginalRect.Top, SWP_NOZORDER | SWP_SHOWWINDOW);
                System.Threading.Thread.Sleep(GameData.r.Next(50, 100));
            }

            // put window back where it was
            SetWindowPos(Declarations.handle, 0, OriginalRect.Left, OriginalRect.Top, OriginalRect.Right - OriginalRect.Left, OriginalRect.Bottom - OriginalRect.Top, SWP_NOZORDER | SWP_SHOWWINDOW);
        }

        private int convertDamageToSoundIndex(double rawDamage)
        {
            int result = 0; // lowest damage
            rawDamage = rawDamage - 315; // what????

            while (rawDamage > 0)
            {
                result++;
                rawDamage = rawDamage - 90;
            }

            if (result > GameData.PhaserSounds.Count() - 1)
            {
                result = GameData.PhaserSounds.Count() - 1;
            }

            //            I < 225 - use sound with i being 100 ph01
            //i < 315 - i = 200 02
            //i < 405 - i = 400 03
            //i < 495 - i = 430
            //i < 585 - i = 500
            //i < 675 - i = 600
            //i < 765 - i = 700
            //i < 855
            //i < 945
            //i < 1035
            //i < 1125
            //i < 1215
            //i < 1305
            //i < 1395
            //i < 1485
            //i < 1575
            //i < 1665
            //i < 1755 - ph18
            //> 1754 - i = 1760 - ph19
            return result;
        }

        private int adjustDamage(double netDamage)
        {
            int result = 0;

            if (netDamage < 1)
            {
                result = 3;
            }
            if (netDamage < .5)
            {
                result = 2;
            }
            if (netDamage < .1)
            {
                result = 1;
            }
            if (netDamage < .05)
            {
                result = 0;
            }
            if (netDamage >= 1)
            {
                result = 4;
            }
            if (netDamage > 2)
            {
                result = 5;
            }
            if (netDamage > 3)
            {
                result = 6;
            }
            if (netDamage > 5)
            {
                result = 7;
            }

            return result;
        }
    }
}

using RLNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;

namespace GE3
{
    public struct GameData
    {
        public static int NumberOfPlayers;
        public static StringBuilder InputSB = new StringBuilder();
        public static int CurrentPlayer;
        public static int NumberOfWorlds;
        public static int LoIQ;
        public static int HiIQ;
        public static int MaxWorlds = 26;
        public static SoundPlayer ErrorSound;
        public static SoundPlayer BuildSound;
        public static SoundPlayer KlaxonSound;
        public static SoundPlayer[] TorpSounds;
        public static SoundPlayer[] PhaserSounds;
        public static SoundPlayer[,] ExplosionSounds;
        public static SoundPlayer ArriveSound;
        public static List<string> Names; 
        public static List<Races> Races;
        public static List<ShipTypes> ShipTypes;
        public static List<Systems> Systems;
        public static List<string> Damages;
        public static List<string> ShipNames; // all available ship names
        public static List<Ship> Ships; // the list of ships that are in existence
        public static List<Ship> ShipsOrBasesForPlayer; // the list of ships that are for the current player.
        public static List<int> ShipsAvailableToBuild; // the list of ships that are for the current player to build.
        public static List<Planet> Planets;
        public static List<RLColor> PlayerColors;
        public static List<EnemyInfo> EnemiesInfo;
        public static List<Movement> Movements;
        public static List<string> BuildRace;
        public static int BuildRaceIndex;
        public static Random r;
        public static int TurnCounter;
        public static List<int> StarbaseIndex;  // the index for the starbase about to release a ship.
        public static List<int> StarbaseBay; // the bay the starship is in.
        public static int StarbaseBuildIndex = 0;

        public struct EnemyInfo
        {
            public int EnemyIndex;
            public int DilithiumAvailable;
            public int TritaniumAvailable;
        }
        
        public static string GetTitleForPlayerIndex(int player_index, int long_name)
        {
            if (player_index == 0)
            {
                if (long_name == 1)
                {
                    return "Federation Commander";
                }
                else if (long_name == 2)
                {
                    return "Fleet Admiral";
                }
                else if (long_name == 3)
                {
                    return "Federation";
                }
            }
            if (player_index == 1)
            {
                if (long_name == 1)
                {
                    return "Klingon Emperor";
                }
                else if (long_name == 2)
                {
                    return "Emperor";
                }
                else if (long_name == 3)
                {
                    return "Klingons";
                }
            }
            if (player_index == 2)
            {
                if (long_name == 1)
                {
                    return "Romulan Praetor";
                }
                else if (long_name == 2)
                {
                    return "Praetor";
                }
                else if (long_name == 3)
                {
                    return "Romulans";
                }
            }
            return "should never see this";
        }

        public static bool IsShipStarbase(int index)
        {
            // starbases are 40-44 (fed), 85-89 (kli) and 130-134 (rom)
            bool starbase = false;
            if ((index > 39 && index < 45) || (index > 84 && index < 90) || (index > 129 && index < 135))
            {
                starbase = true;
            }
            return starbase;
        }

        public static string GetShipNameForIndex(int index)
        {
            bool starbase = IsShipStarbase(index);
            if (starbase)
            {
                while (index > 45)
                {
                    index -= 45;
                }
                return $"Starbase {(index - 39)}";
            }
            else
            {
                if (index > 89)
                {
                    index -= 5;
                }

                if (index > 44)
                {
                    index -= 5;
                }

                return GameData.ShipNames[index];
            }
        }

        public static string GetShipTypeForIndex(int index)
        {
            index = index % 45;
            if (index < 5)
            {
                return ShipTypes[0].name;
            }
            if (index < 10)
            {
                return ShipTypes[1].name;
            }
            if (index < 20)
            {
                return ShipTypes[2].name;
            }
            if (index < 30)
            {
                return ShipTypes[3].name;
            }
            if (index < 40)
            {
                return ShipTypes[4].name;
            }
            // must be starbase
            return ShipTypes[5].name;
        }

        public static int GetShipTypeIndexForIndex(int index)
        {
            index = index % 45;
            if (index < 5)
            {
                return 0;
            }
            if (index < 10)
            {
                return 1;
            }
            if (index < 20)
            {
                return 2;
            }
            if (index < 30)
            {
                return 3;
            }
            if (index < 40)
            {
                return 4;
            }
            // must be starbase
            return 5;
        }

        public static void SetUpGameData()
        {
            LoIQ = 0;
            HiIQ = 20;
            NumberOfPlayers = 1;
            CurrentPlayer = 0;
            ClearInputSB();
            Names = new List<string>();
            ShipTypes = new List<ShipTypes>();
            Races = new List<Races>();
            Systems = new List<Systems>();
            Damages = new List<string>();
            ShipNames = new List<string>();
            Planets = new List<Planet>();
            EnemiesInfo = new List<EnemyInfo>();
            Movements = new List<Movement>();
            r = new Random(Guid.NewGuid().GetHashCode());
            TurnCounter = 0;

            LoadShipNames();
            LoadShipTypes();
            LoadSystems();
            LoadDamages();
            LoadRaces();
            SetUpColors();
        }

        private static void LoadRaces()
        {
            Races.Add(new Races { name = "Welpers", technology = 1, aggressiveness = 0 });
            Races.Add(new Races { name = "Pakleds", technology = 1, aggressiveness = 5 });
            Races.Add(new Races { name = "Ralty", technology = 1, aggressiveness = 7 });
            Races.Add(new Races { name = "Darlets", technology = 1, aggressiveness = 9 });
            Races.Add(new Races { name = "Gollumers", technology = 2, aggressiveness = 1 });
            Races.Add(new Races { name = "Zoopos", technology = 2, aggressiveness = 6 });
            Races.Add(new Races { name = "Kreel", technology = 2, aggressiveness = 9 });
            Races.Add(new Races { name = "Nedites", technology = 3, aggressiveness = 1 });
            Races.Add(new Races { name = "Eridomes", technology = 3, aggressiveness = 3 });
            Races.Add(new Races { name = "Deersay", technology = 3, aggressiveness = 8 });
            Races.Add(new Races { name = "Gorn", technology = 3, aggressiveness = 9 });
            Races.Add(new Races { name = "Fozla", technology = 4, aggressiveness = 0 });
            Races.Add(new Races { name = "Oozers", technology = 4, aggressiveness = 2 });
            Races.Add(new Races { name = "Korada", technology = 4, aggressiveness = 7 });
            Races.Add(new Races { name = "Esli", technology = 4, aggressiveness = 8 });
            Races.Add(new Races { name = "Voclar", technology = 5, aggressiveness = 0 });
            Races.Add(new Races { name = "Utan", technology = 5, aggressiveness = 2 });
            Races.Add(new Races { name = "Holtoss", technology = 5, aggressiveness = 5 });
            Races.Add(new Races { name = "Anvropos", technology = 5, aggressiveness = 7 });
            Races.Add(new Races { name = "Rontor", technology = 5, aggressiveness = 9 });
            Races.Add(new Races { name = "Childra", technology = 6, aggressiveness = 0 });
            Races.Add(new Races { name = "Klar", technology = 6, aggressiveness = 3 });
            Races.Add(new Races { name = "Lopa", technology = 6, aggressiveness = 6 });
            Races.Add(new Races { name = "Zami", technology = 6, aggressiveness = 7 });
            Races.Add(new Races { name = "Plastrax", technology = 7, aggressiveness = 1 });
            Races.Add(new Races { name = "Pros", technology = 7, aggressiveness = 4 });
            Races.Add(new Races { name = "Xtross", technology = 6, aggressiveness = 8 });
            Races.Add(new Races { name = "Lovpuffs", technology = 7, aggressiveness = 0 });
            Races.Add(new Races { name = "Zota", technology = 7, aggressiveness = 7 });
            Races.Add(new Races { name = "Blohodoho", technology = 7, aggressiveness = 9 });
            Races.Add(new Races { name = "Pooze", technology = 8, aggressiveness = 0 });
            Races.Add(new Races { name = "Calimera", technology = 8, aggressiveness = 6 });
            Races.Add(new Races { name = "Alka", technology = 8, aggressiveness = 3 });
            Races.Add(new Races { name = "Inkla", technology = 8, aggressiveness = 5 });
            Races.Add(new Races { name = "Builders", technology = 9, aggressiveness = 0 });
            Races.Add(new Races { name = "Rutons", technology = 9, aggressiveness = 6 });
            Races.Add(new Races { name = "Larquos", technology = 9, aggressiveness = 3 });
            Races.Add(new Races { name = "Drell", technology = 10, aggressiveness = 6 });
            Races.Add(new Races { name = "Husnuck", technology = 11, aggressiveness = 8 });
            Races.Add(new Races { name = "Wartrox", technology = 13, aggressiveness = 5 });
            Races.Add(new Races { name = "Berserkers", technology = 15, aggressiveness = 8 });
            Races.Add(new Races { name = "Borg", technology = 17, aggressiveness = 9 });
        }

        private static void LoadShipNames()
        {
            ShipNames.Add("Mercury");
            ShipNames.Add("Daring");
            ShipNames.Add("Pathfinder");
            ShipNames.Add("Frontier");
            ShipNames.Add("Argo");
            ShipNames.Add("Brooks");
            ShipNames.Add("Collins");
            ShipNames.Add("Twilight");
            ShipNames.Add("Duey");
            ShipNames.Add("Elizibeth");
            ShipNames.Add("Victory");
            ShipNames.Add("Drake");
            ShipNames.Add("Lincoln");
            ShipNames.Add("StarLight");
            ShipNames.Add("StarBright");
            ShipNames.Add("Vigil");
            ShipNames.Add("Northern");
            ShipNames.Add("Bubbles");
            ShipNames.Add("MarkTwain");
            ShipNames.Add("Braxton");
            ShipNames.Add("Enterprise");
            ShipNames.Add("Lexington");
            ShipNames.Add("Hood");
            ShipNames.Add("Defiant");
            ShipNames.Add("Potemkin");
            ShipNames.Add("Excalibur");
            ShipNames.Add("Valiant");
            ShipNames.Add("Yorktown");
            ShipNames.Add("Exeter");
            ShipNames.Add("Republic");
            ShipNames.Add("JFK");
            ShipNames.Add("Bismarck");
            ShipNames.Add("Arizona");
            ShipNames.Add("BigGun");
            ShipNames.Add("FourFists");
            ShipNames.Add("Buttkicker");
            ShipNames.Add("Guardian");
            ShipNames.Add("Protector");
            ShipNames.Add("Equalizer");
            ShipNames.Add("Justice");
            ShipNames.Add("Karlou");
            ShipNames.Add("Talg");
            ShipNames.Add("Motir");
            ShipNames.Add("Hantrik");
            ShipNames.Add("Duta'k");
            ShipNames.Add("Monmor");
            ShipNames.Add("Hevar");
            ShipNames.Add("Jartik");
            ShipNames.Add("Edra");
            ShipNames.Add("Pat'lk");
            ShipNames.Add("Pagh");
            ShipNames.Add("Kanar");
            ShipNames.Add("Tarlag");
            ShipNames.Add("Tronlar");
            ShipNames.Add("Ednar");
            ShipNames.Add("Marg");
            ShipNames.Add("Rex");
            ShipNames.Add("Ptrih't");
            ShipNames.Add("Revton");
            ShipNames.Add("Roh'Tra");
            ShipNames.Add("Devisor");
            ShipNames.Add("Tirax");
            ShipNames.Add("Kahless");
            ShipNames.Add("Thorn");
            ShipNames.Add("Deathblade");
            ShipNames.Add("Fearless");
            ShipNames.Add("OpenHand");
            ShipNames.Add("Heartfire");
            ShipNames.Add("Borta");
            ShipNames.Add("D'kar");
            ShipNames.Add("Vengence");
            ShipNames.Add("Bloodhound");
            ShipNames.Add("Deathgiver");
            ShipNames.Add("Terror");
            ShipNames.Add("Destructor");
            ShipNames.Add("Agonizer");
            ShipNames.Add("Gorton");
            ShipNames.Add("Roarton");
            ShipNames.Add("Revenge");
            ShipNames.Add("Deathfirst");
            ShipNames.Add("Greywings");
            ShipNames.Add("Redstar");
            ShipNames.Add("Romar");
            ShipNames.Add("Dravus");
            ShipNames.Add("Rilun");
            ShipNames.Add("Dutor");
            ShipNames.Add("Sarton");
            ShipNames.Add("Hawman");
            ShipNames.Add("T'sak");
            ShipNames.Add("Redclaw");
            ShipNames.Add("Talon");
            ShipNames.Add("Ariel");
            ShipNames.Add("StarFlight");
            ShipNames.Add("Demra");
            ShipNames.Add("Harkon");
            ShipNames.Add("Kratan");
            ShipNames.Add("Larpa");
            ShipNames.Add("Pullitar");
            ShipNames.Add("Trev");
            ShipNames.Add("Endar");
            ShipNames.Add("Bloodwing");
            ShipNames.Add("Syrinx");
            ShipNames.Add("FatalArrow");
            ShipNames.Add("Darsus");
            ShipNames.Add("Harkonin");
            ShipNames.Add("Jirpa");
            ShipNames.Add("Revenge");
            ShipNames.Add("Soar");
            ShipNames.Add("EaglesWing");
            ShipNames.Add("Steelhand");
            ShipNames.Add("Predator");
            ShipNames.Add("Avenger");
            ShipNames.Add("Striker");
            ShipNames.Add("Gigantor");
            ShipNames.Add("Killerclaw");
            ShipNames.Add("RedShadow");
            ShipNames.Add("Shield");
            ShipNames.Add("Sword");
            ShipNames.Add("Vanguard");
            ShipNames.Add("Grakar");
        }

        private static void LoadDamages()
        {
            Damages.Add("No");
            Damages.Add("Minimal");
            Damages.Add("Slight");
            Damages.Add("Minor");
            Damages.Add("Moderate");
            Damages.Add("Heavy");
            Damages.Add("Extreme");
            Damages.Add("HULL SHATTERING");
        }

        private static void LoadSystems()
        {
            Systems.Add(new Systems { name = "Warp engines", maxDamagePerTurn = 20, repairRate = .9 });
            Systems.Add(new Systems { name = "Impulse eng.", maxDamagePerTurn = 14, repairRate = 1.1 });
            Systems.Add(new Systems { name = "Sensors", maxDamagePerTurn = 21, repairRate = .8 });
            Systems.Add(new Systems { name = "Phasers", maxDamagePerTurn = 17, repairRate = .75 });
            Systems.Add(new Systems { name = "Photon Tubes", maxDamagePerTurn = 20, repairRate = .6 });
            Systems.Add(new Systems { name = "Superstructure", maxDamagePerTurn = 9, repairRate = .4 });
            Systems.Add(new Systems { name = "Life support", maxDamagePerTurn = 7, repairRate = 1 });
            Systems.Add(new Systems { name = "Shields", maxDamagePerTurn = 0, repairRate = 1.2 });
        }

        private static void LoadShipTypes()
        {
            ShipTypes.Add(new ShipTypes { name = "scoutship", maxWarp = 9, maxPower = 8, requiredDilithium = 2, turnsToBuild = 100 });
            ShipTypes.Add(new ShipTypes { name = "transport", maxWarp = 4, maxPower = 15, requiredDilithium = 0, turnsToBuild = 34 });
            ShipTypes.Add(new ShipTypes { name = "light cruiser", maxWarp = 6, maxPower = 35, requiredDilithium = 4, turnsToBuild = 25 });
            ShipTypes.Add(new ShipTypes { name = "heavy cruiser", maxWarp = 8, maxPower = 60, requiredDilithium = 7, turnsToBuild = 20 });
            ShipTypes.Add(new ShipTypes { name = "destroyer", maxWarp = 7, maxPower = 85, requiredDilithium = 10, turnsToBuild = 15 });
            ShipTypes.Add(new ShipTypes { name = "starbase", maxWarp = 0, maxPower = 115, requiredDilithium = 12, turnsToBuild = 6 });
            ShipTypes.Add(new ShipTypes { name = "dreadnought", maxWarp = 8, maxPower = 105, requiredDilithium = 14, turnsToBuild = 10 });
        }

        public static void HandleBackspace()
        {
            if (InputSB.Length > 0)
            {
                InputSB.Remove(InputSB.Length - 1, 1);
            }
        }

        public static void ClearInputSB()
        {
            InputSB.Clear();
        }

        internal static void SetUpColors()
        {
            PlayerColors = new List<RLColor>();
            PlayerColors.Add(RLColor.Red);
            PlayerColors.Add(RLColor.Green);
            PlayerColors.Add(RLColor.Cyan);
            PlayerColors.Add(RLColor.Magenta);
            PlayerColors.Add(RLColor.Blue);
            PlayerColors.Add(RLColor.LightRed);
        }

        internal static void SetUpPlanets()
        // why internal????
        {
            Planets.Clear();
            // generate coordinates for the planets.
            Planets.Add(new Planet(r.Next(0, 39), r.Next(0, 12), 999, 0)); // first world.

            int playerInitialDi = r.Next(0, 6) + 2; 
            int playerInitialTr = r.Next(0, 5) + 4;

            for (int i = 0; i < NumberOfWorlds - 1; i++) // NW-1 because we already added one above...
            {
                int prop_x = r.Next(0, 39);
                int prop_y = r.Next(0, 12);
                bool passed = true;

                for (int j = 0; j < Planets.Count - 1; j++)
                {
                    if (Planets[j].X == prop_x && Planets[j].Y == prop_y)
                    {
                        passed = false;
                        i--; // force it to do this one again...
                    }
                }

                if (passed)
                {
                    Planet workPlan = new Planet(prop_x, prop_y, 999, i + 1);

                    // in the c64 world int(rnd(0)*6) wuill return numbers in the range of 0 to 5.
                    // consequently
                    // in the c64 int(rnd(1)*6) will also return numbers in the range of 0 to 5.

                    // in the .net world gamedata.r.next(0,6) will give numbers in the range of 0 to 5.

                    // 143 di%(sy)=rnd(1)*6+2:tr%(sy)=rnd(1)*5+4 // tri and di settings for other planets

                    // 84 a %= rnd(1) * 6 + 2:b %= rnd(1) * 5 + 4 // di and tri inital settings for player worlds
                    //r.Next(0, 39)
                    workPlan.Tritanium = r.Next(0, 5) + 4;
                    workPlan.Dilithium = r.Next(0, 6) + 2;
                    workPlan.Technology = r.Next(0, 30) + 10; // overwritten later for player worlds only.
                    workPlan.Defense = r.Next(0, 20) + 10; // overwritten later for player worlds only.

                    Planets.Add(workPlan);
                }
            }

            // now set the owners of the planets and starting number of ships for player worlds
            // Number of Ships depends on position of worlds, which is why we do this after all planets are situated.
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                Planets[i].Owner = i;
                Planets[i].Technology = 20;
                Planets[i].Defense = 20;
                Planets[i].Visited[i] = 1;
                Planets[i].NumShips = 6; // first planets start with 6
                Planets[i].Dilithium = playerInitialDi;
                Planets[i].Tritanium = playerInitialTr;
            }

            // choose a random world for each of the 3 enemy players to hold as a start world.
            // they are indexes 4-6.
            bool done = false;
            int enemy_index = 3;

            while (!done)
            {
                int index = r.Next(0, Planets.Count());

                if (Planets[index].Owner == 999)
                {
                    // take ownership of this one.
                    Planets[index].Owner = enemy_index;
                    enemy_index = enemy_index + 1;
                }

                if (enemy_index == 6)
                {
                    done = true;
                }
            }
        }
    }
}

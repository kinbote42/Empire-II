using RLNET;
using GE3.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;

namespace GE3
{
    public class Program
    {
        private static FiniteGameState currState;
        private static States.States oldState;
        private static Dictionary<States.States, FiniteGameState> stateDictionary;

        static void Main(string[] args)
        {
            SetUpGSD(); // set up the gamestate dictionary.
            GameData.SetUpGameData();

            // Declarations.handle = Process.GetCurrentProcess().MainWindowHandle;


            oldState = States.States.None;
            stateDictionary.TryGetValue(States.States.Intro, out currState);

            Declarations.map = GE3.map;
            Declarations.rootConsole = new RLRootConsole("ascii_16x16.png", 40, 25, 16, 16);
            Declarations.rootConsole.Title = "Galactic Empire IfrtI";
            Declarations.rootConsole.Render += RootConsole_Render;
            Declarations.rootConsole.Update += RootConsole_Update;
            Declarations.rootConsole.Run();

        }

        private static void SetUpGSD()
        {
            // you must include a reference to System.Linq in order to get linq operations for dictionaries.  did not know that.
            stateDictionary = new Dictionary<States.States, FiniteGameState>();

            oldState = States.States.None;
            stateDictionary.Add(States.States.Intro, new IntroState());
            stateDictionary.Add(States.States.MapPreview, new MapPreviewState());
            stateDictionary.Add(States.States.EndOfTurn, new EndTurnState());
            stateDictionary.Add(States.States.NumberOfPlayers, new NumberOfPlayersState());
            stateDictionary.Add(States.States.IntelligenceSelection, new IntelligenceSelectionState());
            stateDictionary.Add(States.States.MainGameLoop, new MainGameLoopState());
            stateDictionary.Add(States.States.NumberOfWorlds, new NumberOfWorldsState());
            stateDictionary.Add(States.States.PlayerNames, new PlayerNamesState());
            stateDictionary.Add(States.States.SystemReviewState, new SystemReviewState());
            stateDictionary.Add(States.States.DeployState, new DeployState());
            stateDictionary.Add(States.States.IntelligenceReportState, new IntelligenceReportState());
            stateDictionary.Add(States.States.FleetReviewState, new FleetReviewState());
            stateDictionary.Add(States.States.StarbaseOpsState, new StarbaseOpsState());
            stateDictionary.Add(States.States.SystemSelectState, new SystemSelectState());
            stateDictionary.Add(States.States.BuildShipState, new BuildShipsState());
            //stateDictionary.Add(States.States.ShowMessage, new ShowMessagesState());
            //stateDictionary.Add(States.States.EndOfGame, new EndOfGameState());
            //stateDictionary.Add(States.States.Instructions, new InstructionState());

            //GameData.AttackSound = new SoundPlayer(EmpireV2.Empire.underattack);
            GameData.ErrorSound = new SoundPlayer(GE3.error);
            GameData.ArriveSound = new SoundPlayer(GE3.arrive);
            GameData.KlaxonSound = new SoundPlayer(GE3.klaxon);
            GameData.BuildSound = new SoundPlayer(GE3.build);
            GameData.PhaserSounds = new SoundPlayer[19];  // space for 0 to 18 (19 total)

            GameData.PhaserSounds[0] = new SoundPlayer(GE3.ph01);
            GameData.PhaserSounds[1] = new SoundPlayer(GE3.ph02);
            GameData.PhaserSounds[2] = new SoundPlayer(GE3.ph03);
            GameData.PhaserSounds[3] = new SoundPlayer(GE3.ph04);
            GameData.PhaserSounds[4] = new SoundPlayer(GE3.ph05);
            GameData.PhaserSounds[5] = new SoundPlayer(GE3.ph06);
            GameData.PhaserSounds[6] = new SoundPlayer(GE3.ph07);
            GameData.PhaserSounds[7] = new SoundPlayer(GE3.ph08);
            GameData.PhaserSounds[8] = new SoundPlayer(GE3.ph09);
            GameData.PhaserSounds[9] = new SoundPlayer(GE3.ph10);
            GameData.PhaserSounds[10] = new SoundPlayer(GE3.ph11);
            GameData.PhaserSounds[11] = new SoundPlayer(GE3.ph12);
            GameData.PhaserSounds[12] = new SoundPlayer(GE3.ph13);
            GameData.PhaserSounds[13] = new SoundPlayer(GE3.ph14);
            GameData.PhaserSounds[14] = new SoundPlayer(GE3.ph15);
            GameData.PhaserSounds[15] = new SoundPlayer(GE3.ph16);
            GameData.PhaserSounds[16] = new SoundPlayer(GE3.ph17);
            GameData.PhaserSounds[17] = new SoundPlayer(GE3.ph18);
            GameData.PhaserSounds[18] = new SoundPlayer(GE3.ph19);

            GameData.TorpSounds = new SoundPlayer[20]; // space for 0 to 19 (20 total)
            GameData.TorpSounds[0] = new SoundPlayer(GE3.t1);
            GameData.TorpSounds[1] = new SoundPlayer(GE3.t2);
            GameData.TorpSounds[2] = new SoundPlayer(GE3.t3);
            GameData.TorpSounds[3] = new SoundPlayer(GE3.t4);
            GameData.TorpSounds[4] = new SoundPlayer(GE3.t5);
            GameData.TorpSounds[5] = new SoundPlayer(GE3.t6);
            GameData.TorpSounds[6] = new SoundPlayer(GE3.t7);
            GameData.TorpSounds[7] = new SoundPlayer(GE3.t8);
            GameData.TorpSounds[8] = new SoundPlayer(GE3.t9);
            GameData.TorpSounds[9] = new SoundPlayer(GE3.t10);
            GameData.TorpSounds[10] = new SoundPlayer(GE3.t11);
            GameData.TorpSounds[11] = new SoundPlayer(GE3.t12);
            GameData.TorpSounds[12] = new SoundPlayer(GE3.t13);
            GameData.TorpSounds[13] = new SoundPlayer(GE3.t14);
            GameData.TorpSounds[14] = new SoundPlayer(GE3.t15);
            GameData.TorpSounds[15] = new SoundPlayer(GE3.t16);
            GameData.TorpSounds[16] = new SoundPlayer(GE3.t17);
            GameData.TorpSounds[17] = new SoundPlayer(GE3.t18);
            GameData.TorpSounds[18] = new SoundPlayer(GE3.t19);
            GameData.TorpSounds[19] = new SoundPlayer(GE3.t20);

            GameData.ExplosionSounds = new SoundPlayer[8, 4];  // space for 0 to 7 (8 total) and 0 to 3 (4 total)

            GameData.ExplosionSounds[0, 0] = new SoundPlayer(GE3.ex1_1);
            GameData.ExplosionSounds[0, 1] = new SoundPlayer(GE3.ex1_2);
            GameData.ExplosionSounds[0, 2] = new SoundPlayer(GE3.ex1_3);
            GameData.ExplosionSounds[0, 3] = new SoundPlayer(GE3.ex1_4);
            GameData.ExplosionSounds[1, 0] = new SoundPlayer(GE3.ex2_1);
            GameData.ExplosionSounds[1, 1] = new SoundPlayer(GE3.ex2_2);
            GameData.ExplosionSounds[1, 2] = new SoundPlayer(GE3.ex2_3);
            GameData.ExplosionSounds[1, 3] = new SoundPlayer(GE3.ex2_4);
            GameData.ExplosionSounds[2, 0] = new SoundPlayer(GE3.ex3_1);
            GameData.ExplosionSounds[2, 1] = new SoundPlayer(GE3.ex3_2);
            GameData.ExplosionSounds[2, 2] = new SoundPlayer(GE3.ex3_3);
            GameData.ExplosionSounds[2, 3] = new SoundPlayer(GE3.ex3_4);
            GameData.ExplosionSounds[3, 0] = new SoundPlayer(GE3.ex4_1);
            GameData.ExplosionSounds[3, 1] = new SoundPlayer(GE3.ex4_2);
            GameData.ExplosionSounds[3, 2] = new SoundPlayer(GE3.ex4_3);
            GameData.ExplosionSounds[3, 3] = new SoundPlayer(GE3.ex4_4);
            GameData.ExplosionSounds[4, 0] = new SoundPlayer(GE3.ex5_1);
            GameData.ExplosionSounds[4, 1] = new SoundPlayer(GE3.ex5_2);
            GameData.ExplosionSounds[4, 2] = new SoundPlayer(GE3.ex5_3);
            GameData.ExplosionSounds[4, 3] = new SoundPlayer(GE3.ex5_4);
            GameData.ExplosionSounds[5, 0] = new SoundPlayer(GE3.ex6_1);
            GameData.ExplosionSounds[5, 1] = new SoundPlayer(GE3.ex6_2);
            GameData.ExplosionSounds[5, 2] = new SoundPlayer(GE3.ex6_3);
            GameData.ExplosionSounds[5, 3] = new SoundPlayer(GE3.ex6_4);
            GameData.ExplosionSounds[6, 0] = new SoundPlayer(GE3.ex7_1);
            GameData.ExplosionSounds[6, 1] = new SoundPlayer(GE3.ex7_2);
            GameData.ExplosionSounds[6, 2] = new SoundPlayer(GE3.ex7_3);
            GameData.ExplosionSounds[6, 3] = new SoundPlayer(GE3.ex7_4);
            GameData.ExplosionSounds[7, 0] = new SoundPlayer(GE3.ex8_1);
            GameData.ExplosionSounds[7, 1] = new SoundPlayer(GE3.ex8_2);
            GameData.ExplosionSounds[7, 2] = new SoundPlayer(GE3.ex8_3);
            GameData.ExplosionSounds[7, 3] = new SoundPlayer(GE3.ex8_4);

            //GameData.HitSound = new SoundPlayer(EmpireV2.Empire.hit);
            //GameData.HitDefSound = new SoundPlayer(EmpireV2.Empire.hitdef);
            //GameData.NoHitSound = new SoundPlayer(EmpireV2.Empire.nohit);
            //GameData.NoHitDefSound = new SoundPlayer(EmpireV2.Empire.nohitdef);
            //GameData.AttackSound.Dispose();
        }

        private static void RootConsole_Render(object sender, UpdateEventArgs e)
        {
            currState.Render(Declarations.rootConsole);
        }

        private static States.States GetStateForFiniteGameState()
        {
            // iterates through all dictionary entries treating them as x, then running the method defined using x.
            // lambda expression is the best (only) way to do this...
            return stateDictionary.FirstOrDefault(x => x.Value == currState).Key; // get key from dictionary by value.
        }

        private static void RootConsole_Update(object sender, UpdateEventArgs e)
        {
            RLKeyPress keyPress = Declarations.rootConsole.Keyboard.GetKeyPress();
            bool allowUpdate = false;

            // end of turn state must be called even if key not pressed.
            if (keyPress != null || GetStateForFiniteGameState() == States.States.EndOfTurn)
            {
                allowUpdate = true;
            }

            if (allowUpdate)
            {
                States.States newState;
                bool stateChanged;
                currState.Update(keyPress, oldState, out newState, out stateChanged); // create the variables here...
                if (stateChanged)
                {
                    oldState = GetStateForFiniteGameState();
                    FiniteGameState oState = currState;
                    stateDictionary.TryGetValue(newState, out currState);
                    if (currState == null)
                    {
                        currState = oState;
                    }
                }
            }
        }
    }
}


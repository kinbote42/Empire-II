using RLNET;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GE3.States
{

    class IntroState : FiniteGameState
    {
        [DllImport("user32.dll")]
        static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        //private static IntPtr WinGetHandle(string wName)
        //{
        //    foreach (Process pList in Process.GetProcesses())
        //        if (pList.MainWindowTitle.Contains(wName))
        //            return pList.MainWindowHandle;

        //    return IntPtr.Zero;
        //}

        public override void Render(RLRootConsole r)
        {
            // this is first state called - get a handle to the window here to use throughout the program (do we need to free this?)
            if (Declarations.handle == IntPtr.Zero)
            {
                Declarations.handle = Process.GetCurrentProcess().MainWindowHandle; //WinGetHandle("Galactic Empire II");
            }

            r.Clear();
            r.Print(11, 5, "GALACTIC EMPIRE II", RLColor.LightBlue);
            r.Print(12, 7, "by Doug Jenkins", RLColor.LightBlue);
            r.Print(8, 11, "Ported to PC from the C64", RLColor.Gray);
            r.Print(13, 13, "by Steve Moody", RLColor.Gray);
            r.Print(9, 20, "Press any key to start", RLColor.White);

            // ==================================
            // prints the window text on the screen using the window handle.
            // ==================================
            //const int nChars = 256;
            //StringBuilder Buff = new StringBuilder(nChars);

            //if (GetWindowText(Declarations.handle, Buff, nChars) > 0)
            //{
            //    r.Print(1, 23, Buff.ToString(), RLColor.LightBlue); 
            //}
            // ==================================
            // to here
            // ==================================

            /* 3930
             * d = .67
             * 
            d=i/j:ifd<1thenk=3
    3935 ifd<.5thenk=2
    3940 ifd<.1thenk=1
    3950 ifd<.05thenk=0
    3955 ifd>=1thenk=4
    3960 ifd>2thenk=5
    3965 ifd>3thenk=6
    3966 ifd>5thenk=7 
    */

            //     pick up at lines 4110 for the rest of the damage code.

            //  r.Print(9, 22, r2.ToString(), RLColor.LightBlue);

            //8,15,35,60,85,115,105
            //i=pw%(at)*.1*(100-sf%(at,4))*(1+ex%(at)/40)*(1-sf%(at,3)/200)

            r.Draw();
        }

        public override void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged)
        {
            nextState = States.NumberOfPlayers;
            stateChanged = true;
        }
    }
}

using RLNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3
{
    class Declarations
    {
        public static string map = string.Empty;
        public static IntPtr handle = IntPtr.Zero;
        public static RLRootConsole rootConsole = null;

        public static double ReturnDistance(int x1, int y1, int x2, int y2)
        {
            return ((Math.Sqrt((Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2))) + .99) / 3);
        }

        public static void DrawPlanets(List<Planet> Planets)
        {
            for (int i = 0; i < Planets.Count; i++)
            {

                if (Planets[i].Owner != 999)
                {
                    // draw the world stats on the right...
                  
                        rootConsole.Print(Planets[i].X, Planets[i].Y, $"{((char)(97 + i))}", Planets[i].Color);
//                        rootConsole.Print(Planets[i].X, Planets[i].Y, $"{((char)(65 + (i - 20)))}", Planets[i].Color);
                }
                else
                {
                    // not owned...
                    rootConsole.Print(Planets[i].X, Planets[i].Y, $"{((char)(97 + i))}", RLColor.LightGray);
                //    rootConsole.Print(Planets[i].X, Planets[i].Y, $"{((char)(65 + (i - 20)))}", RLColor.LightGray);
                }
            }
        }

        public static void DrawScreen()
        {
            int left = 0;
            int top = 0;
            string disp = " ";

            rootConsole.SetBackColor(0, 0, 40, 25, RLColor.Gray);
            if (!string.IsNullOrEmpty(map))
            {
                for (int i = 0; i < map.Length; i++)
                {
                    disp = " ";
                    switch (map[i].ToString())
                    {
                        case "1": disp = ((char)95).ToString(); break; //223
                    }

                    rootConsole.Print(left, top, disp, RLColor.Blue);
                    left++;
                    if (left == 40)
                    {
                        top++;
                        left = 0;
                    }
                }
            }
        }
    }
}

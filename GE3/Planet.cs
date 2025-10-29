using RLNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3
{
    public class Planet
    {
        public int X, Y;
        public int Owner, NumShips;
        public int[] Visited;
        public int Technology, Defense;
        public int Dilithium, Tritanium, System;

        public Planet(int x, int y, int owner, int system) // no void keyword for constructors...
        {
            this.X = x;
            this.Y = y;
            this.Owner = owner;
            this.System = system;
            this.Visited = new int[] { 0, 0, 0 };
            this.Technology = 0;
            this.Defense = 0;
            this.Dilithium = 0; //a%=rnd(1)*6+2
            this.Tritanium = 0; // :b%=rnd(1)*5+4
            this.NumShips = 0;
        }

        public RLColor Color
        {
            get
            {
                return GameData.PlayerColors[this.Owner];
            }
        }

        public List<string> ShipTypesAndNumber()
        {
            List<string> result;
            List<int> shipList;

            result = new List<string>();
            shipList = new List<int>();

            for (int t_index = 0; t_index < GameData.ShipTypes.Count; t_index++)
            {
                shipList.Add(0);
            }

            for (int s_index = 0; s_index < GameData.Ships.Count; s_index++)
            {
                if (GameData.Ships[s_index].system == this.System)
                {
                    if (this.Owner > 2)
                    {
                        if (GameData.Ships[s_index].index > 200)
                        {
                            shipList[5] += 1; // think this is starbases.
                        }
                        else
                        {
                            int workIndex = GameData.Ships[s_index].index % 50;
                            shipList[(int)(workIndex / 10)] += 1;
                        }
                    }
                    else
                    {
                        shipList[GameData.GetShipTypeIndexForIndex(GameData.Ships[s_index].index)] += 1;
                    }
                }
            }

            for (int s_index = 0; s_index < shipList.Count; s_index++)
            {
                if (shipList[s_index] != 0)
                {
                    result.Add($"{GameData.ShipTypes[s_index].name}:{shipList[s_index]}");
                }
            }

            if (this.Defense > 0)
            {
                result.Add($"planet defense:{this.Defense}");
            }
            return result;
        }
    }
}

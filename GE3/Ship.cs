using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3
{
    public class Ship
    {
        public int index;
        public int system;
        public bool alive;
        public int torpedoes;
        public List<int> systems;
        public int experience;
        public int dilithium;
        public int tritanium;
        public List<int> bays;
        public List<int> bayperc;

        //public Ship() => systems = new List<int>(); // constructor?

        public Ship()
        {
            systems = new List<int>();
            for (int i = 0; i < 8; i++)
            {
                systems.Add(0); // the damage each system has taken.
            }
            bays = new List<int>();
            bayperc = new List<int>();
            for (int i = 0; i < 3; i++)
            {
                bays.Add(-1); // the ships in each bay
                bayperc.Add(0); // the percentage complete for each bay.
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3
{
    public class ShipTypes
    {
        private string _name;
        private int _maxWarp;
        private int _maxPower;
        private int _requiredDilithium;
        private int _turnsToBuild; // this is really the percentage added to the total build per turn.

        public string name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int maxWarp
        {
            get { return _maxWarp; }
            set { _maxWarp = value; }
        }

        public int maxPower
        {
            get { return _maxPower; }
            set { _maxPower = value; }
        }

        public int requiredDilithium
        {
            get { return _requiredDilithium; }
            set { _requiredDilithium = value; }
        }

        public int turnsToBuild
        {
            get { return _turnsToBuild; }
            set { _turnsToBuild = value; }
        }
    }
}

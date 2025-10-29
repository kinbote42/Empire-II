using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3
{
    public class Systems
    {
        private string _name;
        private int _maxDamagePerTurn;
        private double _repairRate;

        public string name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int maxDamagePerTurn
        {
            get { return _maxDamagePerTurn; }
            set { _maxDamagePerTurn = value; }
        }

        public double repairRate
        {
            get { return _repairRate; }
            set { _repairRate = value; }

        }
    }
}

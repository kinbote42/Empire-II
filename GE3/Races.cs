using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3
{
    public class Races
    {
        private string _name;
        private int _aggressiveness;
        private int _technology;

        public string name
        {
            get { return _name; }
            set { _name = value;  }
        }

        public int aggressiveness
        {
            get { return _aggressiveness; }
            set { _aggressiveness = value; }
        }

        public int technology
        {
            get { return _technology; }
            set { _technology = value; }
        }

    }
}

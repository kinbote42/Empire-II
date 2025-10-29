using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3
{
    public enum EndOfTurnSubStates
    {
        None = 0,
        Battle = 1,
        Reinforcements = 2,
        PreBattle = 3,
        Results = 4,
        Transports = 5,
        BattleUnclaimed = 6
    }
}

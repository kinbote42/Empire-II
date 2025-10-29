using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RLNET;

namespace GE3.States
{
    public abstract class FiniteGameState
    {
        public abstract void Render(RLRootConsole r);
        public abstract void Update(RLKeyPress key, States oldState, out States nextState, out bool stateChanged);
    }
}

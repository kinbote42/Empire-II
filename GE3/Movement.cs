using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3
{
    public class Movement
    {
        public int Origin, Destination, NumTurns, Owner;
        public List<int> FleetIndices;

        // get nice list of ships that are in this fleet broken down by type.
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

            if (Owner > 2)
            {
                // computer.
                for (int s_index = 0; s_index < FleetIndices.Count; s_index++)
                {
                    // tp = 1 + int((i - 60 * (ae - 4) - 1) / 10)
                    int workIndex = GameData.Ships[FleetIndices[s_index]].index % 50;
                    shipList[(int)(workIndex / 10)] += 1;
                }
            }
            else
            {
                // player.
                for (int s_index = 0; s_index < FleetIndices.Count; s_index++)
                {
                    shipList[GameData.GetShipTypeIndexForIndex(GameData.Ships[FleetIndices[s_index]].index)] += 1;
                }
            }

            for (int s_index = 0; s_index < shipList.Count; s_index++)
            {
                if (shipList[s_index] != 0)
                {
                    result.Add($"{GameData.ShipTypes[s_index].name}:{shipList[s_index]}");
                }
            }
            return result;
        }
    }
}

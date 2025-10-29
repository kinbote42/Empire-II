using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GE3.States
{
    public enum States
    {
        Intro = 0,
        NumberOfPlayers = 1,
        PlayerNames = 2,
        NumberOfWorlds = 3,
        IntelligenceSelection = 4,
        MapPreview = 5,
        MainGameLoop = 6,
        SystemReviewState = 7,
        DeployState = 8,
        EndOfTurn = 9,
        IntelligenceReportState = 10,
        FleetReviewState = 11,
        StarbaseOpsState = 12,
        SystemSelectState = 13,
        BuildShipState = 14,
        //EndOfGame = 9,
        //Instructions = 10,
        None = -1
    }
}

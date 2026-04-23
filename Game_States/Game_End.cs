using PurrNet;
using PurrNet.StateMachine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Game_End : StateNode
{

    public override void Enter(bool asServer)
    {
        base.Enter(asServer);

        if(InstanceHandler.TryGetInstance(out ScoreManager scoreManager))
        {
            Debug.LogError($"Game failed to get score manager, no winner declared", this);
            return;
        }

        var winner = scoreManager.GetWinner();
        if(winner == default)
        {
            Debug.LogError($"Failed to get winner");
            return;
        }
        Debug.Log($"Game is ended, winner is : {winner}");
        
    }
}

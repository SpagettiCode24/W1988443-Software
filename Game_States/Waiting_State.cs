using PurrNet.StateMachine;
using System.Collections;
using UnityEngine;

public class Waiting_State : StateNode
{

    [SerializeField] private int minimumPlayerCount = 2;

    public override void Enter(bool asServer)
    {
        base.Enter(asServer);

        if(!asServer)
        {
            return;
        }

        StartCoroutine(WaitForPlayersToJoin());

    }

    private IEnumerator WaitForPlayersToJoin()
    {
        while (networkManager.players.Count < minimumPlayerCount)
            yield return null;

        machine.Next();
    }


}

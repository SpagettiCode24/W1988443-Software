using PurrNet;
using PurrNet.StateMachine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Round_End : StateNode
{

    [SerializeField] private int maximumRounds = 3;
    [SerializeField] private StateNode spawningState;

    private int roundCount = 0;
    private WaitForSeconds delay = new(3f); // 3 second delay between each round

    public override void Enter(bool asServer)
    {
        base.Enter(asServer);

        if(!asServer)
        {
            return;
        }

        Debug.Log("The round has ended");

        CheckGameEnd();

    }

    private void CheckGameEnd()
    {
        roundCount++;

        if (roundCount >= maximumRounds)
        {
            machine.Next();
            return;
        }

        StartCoroutine(DelayNextState());
    }

    private IEnumerator DelayNextState()
    {
        yield return delay;
        machine.SetState(spawningState);

    }
}

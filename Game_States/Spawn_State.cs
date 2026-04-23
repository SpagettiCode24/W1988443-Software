using NUnit.Framework;
using PurrNet.StateMachine;
using System.Collections.Generic;
using UnityEngine;

public class Spawn_State : StateNode // Inherits from PurrNet State Machine
{

    [SerializeField] private PlayerHealth playerPrefab;
    [SerializeField] private List<Transform> spawnPoints = new();

    public override void Enter(bool asServer)
    {
        base.Enter(asServer);

        if(!asServer)
        {
            return;
        }

        DespawnPlayers();

        var spawnedPlayers = SpawnPlayers();
        machine.Next(spawnedPlayers);

    }

    private List<PlayerHealth> SpawnPlayers()
    {
        var spawnedPlayers = new List<PlayerHealth>();

        int currentSpawnNumber = 0;
        foreach (var player in networkManager.players)
        {
            var spawnPoint = spawnPoints[currentSpawnNumber];
            var newPlayer = Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);
            newPlayer.GiveOwnership(player);
            spawnedPlayers.Add(newPlayer);
            currentSpawnNumber++;

            if (currentSpawnNumber >= spawnPoints.Count)
            {
                currentSpawnNumber = 0;
            }

        }
        return spawnedPlayers;
    }

    private void DespawnPlayers()
    {
        var allPlayers = FindObjectsByType<PlayerHealth>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        foreach (var player in allPlayers)
        {
            Destroy(player.gameObject);
        }

    }


    public override void Exit(bool asServer)
    {
        base.Exit(asServer);
    }


}

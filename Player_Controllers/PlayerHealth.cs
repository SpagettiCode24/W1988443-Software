using JetBrains.Annotations;
using PurrNet;
using System;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    [SerializeField] private SyncVar<int> health = new(100);
    [SerializeField] private int selfLayer, otherlayer;

    public Action<PlayerID> OnDeath_Server;

    public int Health => health;

    protected override void OnSpawned()
    {
        base.OnSpawned();

        var actualLayer = isOwner ? selfLayer : otherlayer;
        SetLayerRecursive(gameObject, actualLayer);

        if(isOwner)
        {
            InstanceHandler.GetInstance<MainGameView>().UpdateHealth(health.value);
            health.onChanged += OnHealthChanged;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        health.onChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(int updatedHealth)
    {
        InstanceHandler.GetInstance<MainGameView>().UpdateHealth(updatedHealth);
    }

    private void SetLayerRecursive(GameObject obj, int layer)
    {
        obj.layer = layer;

        foreach (Transform child in obj.transform)
        {
            SetLayerRecursive(child.gameObject, layer);
        }
    }



    [ServerRpc(requireOwnership:false)] // Everyone can call this , but only the server will execute it - NOTE: THIS IS VERY BAD EXECUTION FOR CHEATING PURPOSES!!!

    public void changeHealth(int amount, RPCInfo info = default)
    {
        health.value += amount;

        if(health <= 0)
        {
            if(InstanceHandler.TryGetInstance(out ScoreManager scoreManager))
            {
                scoreManager.AddKill(info.sender);
                if(owner.HasValue)
                {
                    scoreManager.AddDeath(owner.Value);
                }
            }
            OnDeath_Server?.Invoke(owner.Value);
            Destroy(gameObject);
        }
    }

}

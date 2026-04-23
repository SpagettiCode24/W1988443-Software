using PurrNet;
using System.Collections.Generic;
using UnityEngine;

public class ScoreboardView : View
{

    [SerializeField] private Transform scoreboardEntriesParent;
    [SerializeField] private ScoreboardEntry scoreboardEntryPrefab;

    private GameView gameView;

    private void Start()
    {
        gameView = InstanceHandler.GetInstance<GameView>();
    }


    private void Awake()
    {
        InstanceHandler.RegisterInstance(this);
    }

    private void OnDestroy()
    {
        InstanceHandler.UnregisterInstance<ScoreboardView>();
    }

    public void SetData(Dictionary<PlayerID, ScoreManager.ScoreData> data)
    {

        foreach(Transform child in scoreboardEntriesParent.transform)
        {
            Destroy(child.gameObject);
        }

        foreach(var playerScore in data)
        {
            var entry = Instantiate(scoreboardEntryPrefab, scoreboardEntriesParent);
            entry.SetData(playerScore.Key.id.ToString(), playerScore.Value.kills, playerScore.Value.deaths);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            gameView.ShowView<ScoreboardView>(false);
        }
        if (Input.GetKeyUp(KeyCode.Tab))
        {
            gameView.HideView<ScoreboardView>();
        }
    }

    public override void OnShow()
    {
        
    }

    public override void OnHide()
    {
        
    }

}

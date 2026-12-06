using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance
    {
        get
        {
            return instance;
        }
    }
    private static LevelManager instance = null;
    void Awake()
    {
        if (instance)
        {
            DestroyImmediate(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public int currentLevelID { get; private set; } = 0;

    [SerializeField] private EventMap eventMap;
    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private EnemyManager enemyManager;

    private Event currentEvent;
    private float currentLevelDuration;
    private int currentLevelEnemies;
    private int enemiesKilled = 0;

    private List<Wave> currentWaves;
    private void Start()
    {
        eventMap.GenerateEventMap();
        currentEvent = eventMap.GetCurrentEvent();
    }

    private void SetLevel(BattleEvent battleEvent) 
    {
        currentLevelDuration = battleEvent.TotalDuration();
        currentLevelEnemies = battleEvent.TotalEnemies();
        currentWaves = battleEvent.level.waves;
        while (battleEvent.nbSpawner != mapGenerator.GetEnemySpawns().Count)
        {
            if (battleEvent.nbSpawner > mapGenerator.GetEnemySpawns().Count)
            {
                mapGenerator.AddEnemySpawn();
            }
            else
            {
                mapGenerator.RemoveEnemySpawn(mapGenerator.GetEnemySpawns().FirstOrDefault());
            }
        }
        enemiesKilled = 0;
    }

    private IEnumerator PlayLevel(List<Wave> currentWaves)
    {
        foreach(var wave in currentWaves)
        {
            if(wave.waves.Count == 0)
            {
                enemyManager.SetSpawningRoutine(wave.nbEnemies, wave.duration);
                yield return new WaitForSeconds(wave.duration);
            } else
            {
                StartCoroutine(PlayLevel(wave.waves));
            }
        }
    }

    public EventHandle OnEnemyKilled()
    {
        return AddEnemyKilled;
    }
    
    private void AddEnemyKilled(int a)
    {
        enemiesKilled++;
    }
}

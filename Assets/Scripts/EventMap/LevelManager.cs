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
    [SerializeField] private UIEventMap uiEventMap;
    [SerializeField] private UILevel uiLevel;

    [SerializeField] private SerialHandler serialHandler;

    private Event currentEvent;
    private float currentLevelDuration;
    private int currentLevelEnemies;
    private int enemiesKilled = 0;
    private float timePassed = 0f;
    private bool inLevel = false;

    private List<Wave> currentWaves;
    private void Start()
    {
        mapGenerator.GenerateMap();
        uiEventMap.DisableInterface();
        eventMap.GenerateEventMap();
        //currentEvent = eventMap.GetCurrentEvent();
        //Debug.Log(currentEvent);

        //if (currentEvent.GetType() == typeof(BattleEvent))
        //{
        //    SetLevel((BattleEvent)currentEvent);
        //}
        uiLevel.HideLevelUI();
    }

    private void Update()
    {
        if (inLevel)
        {
            if (enemiesKilled >= currentLevelEnemies || timePassed >= currentLevelDuration)
            {
                inLevel = false;
                enemyManager.DespawnEnemy();
                //uiEventMap.GenerateEventMapInterface(eventMap.GetNextNodes());
                uiLevel.HideLevelUI();
                serialHandler.SetLevelFinished();
            }
            else
            {
                timePassed += Time.deltaTime;

            }
        }
        
    }

    public void OnNextEventSelected(int i)
    {
        MapEventNode nextEvent = eventMap.GetNextNodes().ElementAt(i);
        if (nextEvent != null)
        {
            eventMap.GoToNextLevel(nextEvent);
            currentEvent = eventMap.GetCurrentEvent();
            if (currentEvent.GetType() == typeof(BattleEvent))
            {
                SetLevel((BattleEvent)currentEvent);
            }

        }
        
        uiEventMap.DisableInterface();
        mapGenerator.IncreaseMap();

    }

    public void OnNextEventIoTSelected(BattleEvent battleEvent)
    {
        currentEvent = battleEvent;
        SetLevel((BattleEvent)currentEvent);
        mapGenerator.IncreaseMap();
        uiLevel.ShowLevelUI();

    }

    private void SetLevel(BattleEvent battleEvent) 
    {
        //Debug.Log("set level");
        currentLevelDuration = battleEvent.TotalDuration() + 20f;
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
        timePassed = 0;
        StartCoroutine(PlayLevel(currentWaves));
        inLevel = true;
        uiLevel.ShowLevelUI();
        uiLevel.SetLevelUI(battleEvent);
    }

    

    private IEnumerator PlayLevel(List<Wave> currentWaves)
    {
        foreach(var wave in currentWaves)
        {
            if(wave.waves.Count == 0)
            {
                Debug.Log("nouvelle vague");
                Debug.Log("durée : " + wave.duration);
                uiLevel.SetLevelUIWave(wave);
                enemyManager.SetSpawningRoutine(wave.nbEnemies, wave.duration);
                yield return new WaitForSeconds(wave.duration);
            } else
            {
                StartCoroutine(PlayLevel(wave.waves));
            }
        }
        Debug.Log("end current waves");
    }

    public EventHandle OnEnemyKilled()
    {
        return AddEnemyKilled;
    }
    
    private void AddEnemyKilled(int a)
    {
        enemiesKilled++;
        serialHandler.SetLedInfo(currentLevelEnemies - enemiesKilled);

    }

}

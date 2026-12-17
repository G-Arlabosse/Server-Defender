using UnityEngine;

public static class EventGenerator 
{
    public static Event GenerateEvent(MapEventType eventType, int levelId)
    {
        switch (eventType)
        {
            case MapEventType.BATTLE:
                return GenerateBattleEvent(DifficultyType.NORMAL, levelId);
            case MapEventType.HARD_BATTLE:
                return GenerateBattleEvent(DifficultyType.HARD, levelId);
            case MapEventType.BOSS:
                return GenerateBattleEvent(DifficultyType.BOSS, levelId);
            default:
                return new Event();
        }
    }

    private static BattleEvent GenerateBattleEvent(DifficultyType difficultyType, int levelId)
    {
        BattleEvent battleEvent = (BattleEvent)ScriptableObject.CreateInstance(typeof(BattleEvent));
        battleEvent.difficultyType = difficultyType;
        battleEvent.level = new Wave();
        int nbWaves = 1;
        switch (difficultyType)
        {
            case DifficultyType.NORMAL:
                nbWaves = 1;
                battleEvent.nbSpawner = 1;
                break;
            case DifficultyType.HARD:
                battleEvent.nbSpawner = 3;
                nbWaves = 2;
                break;
                
        }

        for (int i=0; i< nbWaves; i++) 
        {
            battleEvent.level.waves.Add(CreateEmptyWave());
            battleEvent.level.waves.Add(WaveGeneration());
        }
        return battleEvent;
    }

    private static Wave WaveGeneration()
    {
        Wave wave = new Wave();
        wave.duration = Random.Range(10f, 20f);
        wave.enemyType = EnemyType.Melee;
        wave.nbEnemies = Random.Range(10, 30);
        return wave;
    }

    private static Wave CreateEmptyWave()
    {
        Wave wave = new Wave();
        wave.duration = Random.Range(1f, 10f);
        wave.nbEnemies = 0;
        return wave;
    }

    public static BattleEvent CreateIoTEvent(int nbEnnemis = 10)
    {
        BattleEvent battleEvent = new BattleEvent();
        battleEvent.nbSpawner = 2;
        Wave wave = new Wave();
        wave.nbEnemies = nbEnnemis;
        wave.duration = 15f;
        battleEvent.level = new Wave();
        battleEvent.level.waves.Add(wave);
        battleEvent.difficultyType = DifficultyType.IOT;
        return battleEvent;
    } 
}

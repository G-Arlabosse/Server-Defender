using TMPro;
using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class UILevel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelTitle;
    [SerializeField] private TextMeshProUGUI waveTitle;
    [SerializeField] private TextMeshProUGUI levelTimer;
    [SerializeField] private TextMeshProUGUI waveTimer;

    [SerializeField] private Canvas canvas;
    private float timer;
    private float timerWave;
    private int nbWave = 0;

    
    public void HideLevelUI()
    {
        canvas.enabled = false;
    }

    public void ShowLevelUI()
    {
        canvas.enabled = true;
    }

    private void Update()
    {
        if (canvas.enabled)
        {
            timer -= Time.deltaTime;
            timerWave -= Time.deltaTime;
            SetUITimer();
        }
    }

    public void SetLevelUI(BattleEvent battleEvent)
    {
        switch (battleEvent.difficultyType)
        {
            case DifficultyType.NORMAL:
                levelTitle.text = "Normal battle";
                break;
            case DifficultyType.HARD:
                levelTitle.text = "Hard battle";
                break;
            case DifficultyType.IOT:
                levelTitle.text = "Custom IoT battle";
                break;
            default:
                levelTitle.text = "Normal battle";
                break;
        }
        nbWave = 0;
        timer = battleEvent.TotalDuration() + 20f;

    }

    private void SetUITimer()
    {
        int minLevel = Mathf.FloorToInt(timer / 60);
        int secLevel = (int)timer % 60;


        minLevel = Mathf.Clamp(minLevel, 0, 59);
        secLevel = Mathf.Clamp(secLevel, 0, 59);
        levelTimer.text = minLevel.ToString() + ":" + secLevel.ToString() + "s";

        int minWave = Mathf.FloorToInt(timerWave / 60);
        int secWave = (int)timerWave % 60;


        minWave = Mathf.Clamp(minWave, 0, 59);
        secWave = Mathf.Clamp(secWave, 0, 59);
        waveTimer.text = minWave.ToString() + ":" + secWave.ToString() + "s";
        
    }

    public void SetLevelUIWave(Wave wave)
    {
        timerWave = wave.duration;
        if (wave.nbEnemies > 0)
        {
            nbWave++;
            waveTitle.text = "Wave " + nbWave;

        } else
        {
            waveTitle.text = "Rest time";
        }
    }
}

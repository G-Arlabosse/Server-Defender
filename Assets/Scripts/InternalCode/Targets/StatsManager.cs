using UnityEngine;
using UnityEngine.Events;

public class Stats
{
    public float maxHealth;
    public float damage;
    public float speed;
    public float attackSpeed;
    public float critChance;
    public float critMult;
    public Stats(float maxHealth, float damage, float speed, float attackSpeed, float critChance, float critMult)
    {
        this.maxHealth = maxHealth;
        this.damage = damage;
        this.speed = speed;
        this.attackSpeed = attackSpeed;
        this.critChance = critChance;
        this.critMult = critMult;
    }

    public Stats(float value)
    {
        this.maxHealth = value;
        this.damage = value;
        this.speed = value;
        this.attackSpeed = value;
        this.critChance = value;
        this.critMult = value;
    }
}

public class StatsMod
{
    public float maxHealthAdd = 0;
    public float maxHealthMult = 1;

    public float damageAdd = 0;
    public float damageMult = 1;

    public float speedAdd = 0;
    public float speedMult = 1;

    public float attackSpeedAdd = 0;
    public float attackSpeedMult = 1;

    public float critChanceAdd = 0;
    public float critChanceMult = 1;

    public float critMultAdd = 0;
    public float critMultMult = 1;
}

public class StatsManager : MonoBehaviour
{
    public Stats stats = new Stats(0);
    public Stats baseStats = new Stats(0);
    public Stats addModStats = new Stats(0);
    public Stats multModStats = new Stats(1);


    [SerializeField] private float maxHealthBase;

    [SerializeField] private float damageBase;

    [SerializeField] private float speedBase;

    [SerializeField] private float attackSpeedBase;

    [SerializeField] private float critChanceBase;

    [SerializeField] private float critMultBase;


    [HideInInspector] public UnityEvent changeStats;

    private void Awake()
    {
        baseStats.maxHealth = maxHealthBase;
        baseStats.damage = damageBase;
        baseStats.speed = speedBase;
        baseStats.attackSpeed = attackSpeedBase;
        baseStats.critChance = critChanceBase;
        baseStats.critMult = critMultBase;
        changeStats?.Invoke();
    }

    private void Start()
    {
        if (changeStats == null)
        {
            changeStats = new UnityEvent();
        }
    }

    public void SetBaseStats(Stats bs)
    {
        baseStats = bs;

        changeStats?.Invoke();
    }

    public void SetStatMods(StatsMod mods)
    {
        addModStats.maxHealth = mods.maxHealthAdd;
        multModStats.maxHealth = mods.maxHealthMult;
        addModStats.damage = mods.damageAdd;
        multModStats.damage = mods.damageMult;
        addModStats.speed = mods.speedAdd;
        multModStats.speed = mods.speedMult;
        addModStats.attackSpeed = mods.attackSpeedAdd;
        multModStats.attackSpeed = mods.attackSpeedMult;
        addModStats.critChance = mods.critChanceAdd;
        multModStats.critChance = mods.critChanceMult;
        addModStats.critMult = mods.critMultAdd;
        multModStats.critMult = mods.critMultMult;
        changeStats?.Invoke();
    }

    public void CalcStats()
    {
        stats.maxHealth = (baseStats.maxHealth + addModStats.maxHealth) * multModStats.maxHealth;
        stats.damage = (baseStats.damage + addModStats.damage) * multModStats.damage;
        stats.speed = (baseStats.speed + addModStats.speed) * multModStats.speed;
        stats.attackSpeed = (baseStats.attackSpeed + addModStats.attackSpeed) * multModStats.attackSpeed;
        stats.critChance = (baseStats.critChance + addModStats.critChance) * multModStats.critChance;
        stats.critMult = (baseStats.critMult + addModStats.critMult) * multModStats.critMult;

        changeStats?.Invoke();
    }

    public void SetMaxHealth(float value)
    {
        stats.maxHealth = value;
        changeStats?.Invoke();
    }

    public void SetDamage(float value)
    {
        stats.damage = value;
        changeStats?.Invoke();
    }

    public void SetSpeed(float value)
    {
        stats.speed = value;
        changeStats?.Invoke();
    }

    public void SetAttackSpeed(float value)
    {
        stats.attackSpeed = value;
        changeStats?.Invoke();
    }

    public void SetCritChance(float value)
    {
        stats.critChance = value;
        changeStats?.Invoke();
    }

    public void SetCritMult(float value)
    {
        stats.critMult = value;
        changeStats?.Invoke();
    }



}

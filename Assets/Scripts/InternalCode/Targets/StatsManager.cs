using UnityEngine;
using UnityEngine.Events;

public class BaseStats
{
    public float maxHealth;
    public float damage;
    public float speed;
    public float attackSpeed;
    public float critChance;
    public float critMult;
    public BaseStats(float maxHealth, float damage, float speed, float attackSpeed, float critChance, float critMult)
    {
        this.maxHealth = maxHealth;
        this.damage = damage;
        this.speed = speed;
        this.attackSpeed = attackSpeed;
        this.critChance = critChance;
        this.critMult = critMult;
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

    [HideInInspector] public float maxHealth;
    public float maxHealthBase;
    [HideInInspector] public float maxHealthAdd = 0;
    [HideInInspector] public float maxHealthMult = 1;

    [HideInInspector] public float damage;
    public float damageBase;
    [HideInInspector] public float damageAdd = 0;
    [HideInInspector] public float damageMult = 1;

    [HideInInspector] public float speed;
    public float speedBase;
    [HideInInspector] public float speedAdd = 0;
    [HideInInspector] public float speedMult = 1;

    [HideInInspector] public float attackSpeed;
    public float attackSpeedBase;
    [HideInInspector] public float attackSpeedAdd = 0;
    [HideInInspector] public float attackSpeedMult = 1;

    [HideInInspector] public float critChance;
    public float critChanceBase;
    [HideInInspector] public float critChanceAdd = 0;
    [HideInInspector] public float critChanceMult = 1;

    [HideInInspector] public float critMult;
    public float critMultBase;
    [HideInInspector] public float critMultAdd = 0;
    [HideInInspector] public float critMultMult = 1;


    [HideInInspector] public UnityEvent changeStats;

    private void Start()
    {
        if (changeStats == null)
        {
            changeStats = new UnityEvent();
        }
    }

    public void SetBaseStats(BaseStats bs)
    {
        maxHealthBase = bs.maxHealth;
        damageBase = bs.damage;
        speedBase = bs.speed;
        attackSpeedBase = bs.attackSpeed;
        critChanceBase = bs.critChance;
        critMultBase = bs.critMult;

        changeStats?.Invoke();
    }

    public void SetStatMods(StatsMod mods)
    {
        maxHealthAdd = mods.maxHealthAdd;
        maxHealthMult = mods.maxHealthMult;
        damageAdd = mods.damageAdd;
        damageMult = mods.damageMult;
        speedAdd = mods.speedAdd;
        speedMult = mods.speedMult;
        attackSpeedAdd = mods.attackSpeedAdd;
        attackSpeedMult = mods.attackSpeedMult;
        critChanceAdd = mods.critChanceAdd;
        critChanceMult = mods.critChanceMult;
        critMultAdd = mods.critMultAdd;
        critMultMult = mods.critMultMult;
        changeStats?.Invoke();
    }

    public void CalcStats()
    {
        Debug.Log("Calculating stats...");
        Debug.Log("Base stats: MaxHealthBase=" + maxHealthBase + ", DamageBase=" + damageBase + ", SpeedBase=" + speedBase + ", AttackSpeedBase=" + attackSpeedBase + ", CritChanceBase=" + critChanceBase + ", CritMultBase=" + critMultBase);
        maxHealth = (maxHealthBase + maxHealthAdd) * maxHealthMult;
        damage = (damageBase + damageAdd) * damageMult;
        speed = (speedBase + speedAdd) * speedMult;
        attackSpeed = (attackSpeedBase + attackSpeedAdd) * attackSpeedMult;
        critChance = (critChanceBase + critChanceAdd) * critChanceMult;
        critMult = (critMultBase + critMultAdd) * critMultMult;

        Debug.Log("Calculated stats...");
        changeStats?.Invoke();
    }

    public void SetMaxHealth(float value)
    {
        maxHealth = value;
        changeStats?.Invoke();
    }

    public void SetDamage(float value)
    {
        damage = value;
        changeStats?.Invoke();
    }

    public void SetSpeed(float value)
    {
        speed = value;
        changeStats?.Invoke();
    }

    public void SetAttackSpeed(float value)
    {
        attackSpeed = value;
        changeStats?.Invoke();
    }

    public void SetCritChance(float value)
    {
        critChance = value;
        changeStats?.Invoke();
    }

    public void SetCritMult(float value)
    {
        critMult = value;
        changeStats?.Invoke();
    }



}

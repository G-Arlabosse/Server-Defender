using UnityEngine;

public abstract class BehaviorManager : MonoBehaviour
{
    public StatsManager statsManager;

    protected float maxHealth;
    protected float health;
    protected float damage;
    protected float speed;
    protected float attackSpeed;
    protected float critChance;
    protected float critMult;
    protected float range;

    protected float reloadTime = 0f;

    protected abstract void Start();

    protected virtual void OnUpdateStats()
    {
        maxHealth = statsManager.stats.maxHealth;
        health = maxHealth;
        damage = statsManager.stats.damage;
        speed = statsManager.stats.speed;
        attackSpeed = statsManager.stats.attackSpeed;
        reloadTime = 1f/attackSpeed;
        critChance = statsManager.stats.critChance;
        critMult = statsManager.stats.critMult;
        range = statsManager.stats.range;
        //Debug.Log($"Stats updated: MaxHealth={maxHealth}, Damage={damage}, Speed={speed}, AttackSpeed={attackSpeed}, CritChance={critChance}, CritMult={critMult}");
    }

    protected abstract void Attack(EnemyCore target);
}

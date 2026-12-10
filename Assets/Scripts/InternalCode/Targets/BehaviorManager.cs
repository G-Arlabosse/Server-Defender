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

    protected float reloadTime = 0f;

    protected abstract void Start();

    protected void OnUpdateStats()
    {
        maxHealth = statsManager.maxHealth;
        health = maxHealth;
        damage = statsManager.damage;
        speed = statsManager.speed;
        attackSpeed = statsManager.attackSpeed;
        reloadTime = 1f/attackSpeed;
        critChance = statsManager.critChance;
        critMult = statsManager.critMult;
        Debug.Log($"Stats updated: MaxHealth={maxHealth}, Damage={damage}, Speed={speed}, AttackSpeed={attackSpeed}, CritChance={critChance}, CritMult={critMult}");
    }

    protected abstract void Attack(EnemyCore target);
}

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
        Debug.Log("Stats updated for " + gameObject.name);
        maxHealth = statsManager.maxHealth;
        health = maxHealth;
        damage = statsManager.damage;
        speed = statsManager.speed;
        attackSpeed = statsManager.attackSpeed;
        critChance = statsManager.critChance;
        critMult = statsManager.critMult;
    }

    protected abstract void Attack(EnemyCore target);
}

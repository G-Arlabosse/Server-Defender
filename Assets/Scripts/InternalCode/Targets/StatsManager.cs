using UnityEngine;
using UnityEngine.Events;

public class StatsManager : MonoBehaviour
{
    public float maxHealth;
    public float damage;
    public float speed;
    public float attackSpeed;
    public float critChance;
    public float critMult;

    public UnityEvent changeStats;

    private void Start()
    {
        if (changeStats == null)
        {
            changeStats = new UnityEvent();
        }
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

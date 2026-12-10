

using System;
using UnityEngine;

public abstract class ShooterManager : BehaviorManager
{
    [SerializeField] protected TowerCore towerCore;
    [SerializeField] protected Animator animationTower;

    abstract protected void _attack();

    #if UNITY_EDITOR
    [SerializeField] protected bool debug = false;
    #endif

    override protected void Attack(EnemyCore target)
    {

    if (animationTower != null)
        animationTower.SetTrigger("Attack");
        _attack();
    }

    override protected void Start()
    {
        

        if (statsManager == null)
        {
            statsManager = GetComponent<StatsManager>();

            Debug.LogError("StatsManager component is missing on " + gameObject.name);
        }
        statsManager.changeStats.AddListener(OnUpdateStats);
        statsManager.CalcStats(); // Calculate stats on start
        //statsManager.changeStats.Invoke();

        if (towerCore == null)
            towerCore = GetComponent<TowerCore>();

        if (statsManager == null)
            statsManager = GetComponent<StatsManager>();
    }

    void Update()
    {
        #if UNITY_EDITOR
        bool canShoot = (towerCore.GetNmbTarget() != 0 || debug) && reloadTime <= 0;
        #else
        bool canShoot = towerCore.GetNmbTarget() != 0 && reloadTime <= 0;
        #endif

        if (canShoot)
        {
            print("shoot");
            #if UNITY_EDITOR
            if (debug)
                Attack(null);
            else
                Attack(towerCore.GetOneTarget());
            #else
            Attack(towerCore.GetOneTarget());
            #endif
            reloadTime += 1f/attackSpeed;
            print(reloadTime);
        }
        else if (reloadTime > 0)
        {
            reloadTime -= Time.deltaTime;
        }
    }


}
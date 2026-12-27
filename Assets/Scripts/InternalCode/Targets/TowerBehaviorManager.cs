using UnityEngine;
using UnityEngine.Assertions;

public class TowerBehaviorManager : BehaviorManager
{
    [SerializeField] private TowerCore towerCore;

    /// <summary>
    /// Can't be null !
    /// </summary>
    [SerializeField] private GameObject projectile;
    /// <summary>
    /// Can be null. If it's null, the tower shoots from the center of it gameObject.
    /// </summary>
    [SerializeField] private GameObject head;
    private Vector3 shootFrom;

    private Factory<Projectile, ProjectileType> projectileFactory;

    protected override void Start()
    {
        Debug.Log("TowerBehaviorManager Start called on " + gameObject.name);
        statsManager = GetComponent<StatsManager>();
        if (statsManager == null)
        {
            Debug.LogError("StatsManager component is missing on " + gameObject.name);
        }

        statsManager.changeStats.AddListener(OnUpdateStats);
        statsManager.CalcStats(); // Calculate stats on start
        //statsManager.changeStats.Invoke(); // Initialize stats on start

        if (towerCore == null)
        {
            towerCore = GetComponent<TowerCore>();

            Assert.IsNotNull(towerCore);
        }

        Assert.IsNotNull(projectile);
        projectileFactory = Factory<Projectile, ProjectileType>.instance;

        if (head == null)
            shootFrom = transform.position;
        else
            shootFrom = head.transform.position;

    }

    protected override void Attack(EnemyCore target)
    {
        reloadTime += 1f/attackSpeed;
        Projectile new_proj = projectileFactory.GetOne(ProjectileType.DEFAULT);
        new_proj.Activate(target, shootFrom);
        bool isCrit = Random.Range(0f, 1f) < critChance;
        new_proj.Init(damage, isCrit, 1f);
    }

    void Update()
    {
        EnemyCore target = towerCore.GetOneTarget();

        if (target != null && reloadTime <= 0)
        {
            Attack(target);
        }
        else if (reloadTime > 0)
        {
            reloadTime -= Time.deltaTime;
        }
    }
}

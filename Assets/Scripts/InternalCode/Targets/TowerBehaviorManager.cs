using System.Collections;
using UnityEngine;
using UnityEngine.Assertions;

public class TowerBehaviorManager : BehaviorManager
{
    [SerializeField] private TowerCore towerCore;
    [SerializeField] protected Animator towerAnimation; // Can be null

    /// <summary>
    /// Can't be null !
    /// </summary>
    [SerializeField] private GameObject projectile;

    /// <summary>
    /// Can be null. If it's null, the tower shoots from the center of it gameObject.
    /// </summary>
    [SerializeField] private GameObject head;
    private Vector3 shootFrom;

    [SerializeField] private HeadRotation headRotation; // Can be null

    [SerializeField] private BlueprintGraph blueprintGraph; // The tower's blueprint graph. Cannot be null.

    private Factory<Projectile, ProjectileType> projectileFactory;


    protected override void Start()
    {
        Debug.Log("TowerBehaviorManager Start called on " + gameObject.name);
        statsManager = GetComponent<StatsManager>();
        if (statsManager == null)
            Debug.LogError("StatsManager component is missing on " + gameObject.name);

        statsManager.changeStats.AddListener(OnUpdateStats);
        statsManager.CalcStats(); // Calculate stats on start

        if (towerCore == null)
            towerCore = GetComponent<TowerCore>();

        projectileFactory = Factory<Projectile, ProjectileType>.instance;

        if (head == null)
            shootFrom = transform.position;
        else
            shootFrom = head.transform.position;

        if (headRotation == null)
             TryGetComponent<HeadRotation>(out headRotation);

        if (blueprintGraph == null)
            blueprintGraph = GetComponent<BlueprintGraph>();
        if (blueprintGraph == null)
            Debug.LogError("BlueprintGraph component is missing on " + gameObject.name);
    }

    void Update()
    {
        EnemyCore target = towerCore.GetOneTarget();

        if (target != null && reloadTime <= 0)
        {
            Attack(target);
            reloadTime -= Time.deltaTime;
        }
        else if (reloadTime > 0)
        {
            reloadTime -= Time.deltaTime;
        }
    }

    protected override void OnUpdateStats()
    {
        maxHealth = statsManager.stats.maxHealth;
        health = maxHealth;
        damage = statsManager.stats.damage;
        speed = statsManager.stats.speed;
        attackSpeed = statsManager.stats.attackSpeed;
        reloadTime = 1f / attackSpeed;
        critChance = statsManager.stats.critChance;
        critMult = statsManager.stats.critMult;
        range = statsManager.stats.range;

        towerCore.range = range;
        //towerCore.ChangeRange(range);
    }

    protected override void Attack(EnemyCore target)
    {
        Context ctx = new Context();
        ctx.target = gameObject;
        ctx.stats = statsManager;
        ctx.behaviorManager = this;
        blueprintGraph.FireWithGameObject("On Attack", ctx, target.gameObject);

        reloadTime += 1f / attackSpeed;

        if (towerAnimation != null)
            towerAnimation.SetTrigger("Attack");
    }

    public void ProjectileAttack(EnemyCore target)
    {
        if (headRotation != null)
            headRotation.SetLookAt(target);

        Projectile new_proj = projectileFactory.GetOne(ProjectileType.DEFAULT);
        new_proj.Activate(target, shootFrom);
        bool isCrit = Random.Range(0f, 1f) < critChance;
        float projDamage = isCrit ? damage * critMult : damage;
        new_proj.Init(projDamage, isCrit, projDamage*4);
    }

    public void AreaAttackStart()
    {
        StartCoroutine(AreaAttackCoroutine());
        
    }

    private IEnumerator AreaAttackCoroutine()
    {
        Debug.Log("Number of enemies before: " + towerCore.targets.Count.ToString());
        yield return new WaitForSeconds(0.8f);
        Debug.Log("Number of enemies after: " + towerCore.targets.Count.ToString());

        bool isCrit = Random.Range(0f, 1f) < critChance;
        float hitDamage = isCrit ? damage * critMult : damage;

        foreach (EnemyCore enemy in towerCore.targets)
        {
            print($"Tower {gameObject.name} is attacking enemy {enemy.gameObject.name} with damage {hitDamage}");
            enemy.TakeDamage(hitDamage);
        }
    }
}


using System.Collections.Generic;
using UnityEngine;
using Unity.Collections;

public class ShooterSingle : ShooterManager
{

    /// <summary>
    /// Can't be null !
    /// </summary>
    [SerializeField] private ProjectileType projectileType;
    /// <summary>
    /// Can be null. If it's null, the tower shoots from the center of it gameObject.
    /// </summary>
    [SerializeField] private GameObject head;
    [SerializeField] private GameObject pivotHead;

    private Vector3 shootFrom;
    private  EnemyCore lastEnemy;


    private Factory<Projectile, ProjectileType> projectileFactory;

    override protected void Start()
    {
        base.Start();
        projectileFactory = Factory<Projectile, ProjectileType>.instance;

        if (head == null)
            shootFrom = transform.position;
        else
            shootFrom = head.transform.position;

    }

    /// <summary>
    /// Call when need to shoot the next bullet
    /// </summary>
    override protected void _attack()
    {
        lastEnemy = towerCore.GetOneTarget();

        if (projectileFactory == null)
        {
            projectileFactory = ProjectileFactory.instance;
        }

        Projectile new_proj = projectileFactory.GetOne(ProjectileType.DEFAULT);

        new_proj.Activate(lastEnemy, shootFrom);
        
    }

    private void Update()
    {
        if (lastEnemy != null)
        {
            if (pivotHead != null)
            {
                pivotHead.transform.LookAt(lastEnemy.transform.position);
            }
        }
    }

}

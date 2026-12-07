using UnityEngine;
using Unity.Collections;

public class ShooterAreaManager : ShooterManager
{


    override protected void _shoot()
    {
        foreach(EnemyCore target in towerCore.targets)
        {
            target.TakeDamage(dmg);
        }
        
    }
}

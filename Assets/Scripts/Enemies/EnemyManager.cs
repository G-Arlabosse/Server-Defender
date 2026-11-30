using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private List<EnemyCore> activeEnemies = new List<EnemyCore>();
    [SerializeField] private FlowManager flowManager;
    [SerializeField] private TilesManager tilesManager;
    [SerializeField] private EnemyFactory enemyFactory;

    private Vector3 baseGoal; 

    private void Start()
    {
        if (enemyFactory == null)
        {
            enemyFactory = GetComponent<EnemyFactory>();
            Assert.IsNotNull(enemyFactory);
        }

        if (tilesManager != null)
        {
            baseGoal = tilesManager.getPositionBase();
            //StartCoroutine(spawner());
        }
        else
        {
            Debug.LogError("TilesManager is not assigned in EnemyManager.");
        }

        SpawnEnemy();
    }

    private void FixedUpdate()
    {
        foreach (var enemy in activeEnemies)
        {
            if (enemy != null && enemy.alive)
            {
                Vector3 moveDir = flowManager.GetMoveDirection(enemy.transform.position, enemy.type);
                //Debug.Log("Enemy Position: " + enemy.transform.position + ", Move Direction: " + moveDir);
                //Debug.Log(tilesManager.getPositionBase());
                //Debug.Log("Movedir" + moveDir);
                enemy.Move(moveDir);
            }
        }
    }


    public void SpawnEnemy()
    {
        baseGoal = tilesManager.getPositionBase();
        EnemyCore newEnemy = enemyFactory.GetOne();
        //newEnemy.Activate(tilesManager.getPositionSpawner(0));
        newEnemy.Activate(new Vector3(20, 1, 20));
        //newEnemy.GoTo(baseGoal);
        newEnemy.baseLocation = baseGoal;
        newEnemy.type = EnemyType.Flying;
        activeEnemies.Add(newEnemy);
    }

    /*
    private IEnumerator spawner()
    {

        while(true)
        {
            yield return new WaitForSeconds(0.5f);
            SpawnEnemy();
        }
        
    }

    */
}

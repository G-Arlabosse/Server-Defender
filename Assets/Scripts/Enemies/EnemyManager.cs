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
    [SerializeField] private EnemiesCommunicant enemiesCommunicant;

    private Vector3 baseGoal; 

    private void Start()
    {

        if (enemyFactory == null)
        {
            enemyFactory = GetComponent<EnemyFactory>();
            //Assert.IsNotNull(enemyFactory);
        }

        if (tilesManager != null)
        {
            baseGoal = tilesManager.GetPositionBase();
            StartCoroutine(spawner());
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

    int spawnerInd = 0;
    int nmbSpawner = 1;
    public void SpawnEnemy()
    {
        baseGoal = tilesManager.GetPositionBase();
        EnemyCore newEnemy = enemyFactory.GetOne(EnemyType.Melee);
        newEnemy.Activate(tilesManager.GetPositionSpawner(spawnerInd));
        //newEnemy.GoTo(baseGoal);

        newEnemy.baseLocation = baseGoal;
        //newEnemy.type = EnemyType.Flying;
        if(!activeEnemies.Contains(newEnemy))
        {
            activeEnemies.Add(newEnemy);
        }

        newEnemy.OnDeath += enemiesCommunicant.getPlayerMoneyAdding();
        newEnemy.baseLocation = baseGoal;

        spawnerInd += 1;
        if (spawnerInd >= nmbSpawner)
        {
            nmbSpawner = tilesManager.GetNmbSpawner();
            if (nmbSpawner != 0)
                spawnerInd %= nmbSpawner;
            else
                spawnerInd = 0;
        }

    }


    private IEnumerator spawner()
    {

        while(true)
        {
            yield return new WaitForSeconds(5.2f);
            SpawnEnemy();
        }
        
    }


    private void DespawnEnemy()
    {

        enemyFactory.DisableAll();
    }

}

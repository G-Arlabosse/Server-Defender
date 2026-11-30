using System.Threading.Tasks;
using System.Collections;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private TilesManager tilesManager;
    [SerializeField] private EnemyFactory enemyFactory;
    [SerializeField] private EnemiesCommunicant enemiesCommunicant;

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
            StartCoroutine(spawner());
        }
        else
        {
            Debug.LogError("TilesManager is not assigned in EnemyManager.");
        }

        
    }

    int spawnerInd = 0;
    int nmbSpawner = 1;
    public void SpawnEnemy()
    {
        baseGoal = tilesManager.getPositionBase();
        EnemyCore newEnemy = enemyFactory.GetOne();
        newEnemy.Activate(tilesManager.getPositionSpawner(spawnerInd));
        newEnemy.GoTo(baseGoal);
        newEnemy.OnDeath += enemiesCommunicant.getPlayerMoneyAdding();
        newEnemy.baseLocation = baseGoal;

        spawnerInd += 1;
        if (spawnerInd >= nmbSpawner)
        {
            nmbSpawner = tilesManager.getNmbSpawner();
            spawnerInd %= nmbSpawner;
        }
    }


    private IEnumerator spawner()
    {

        while(true)
        {
            yield return new WaitForSeconds(0.5f);
            SpawnEnemy();
        }
        
    }

}

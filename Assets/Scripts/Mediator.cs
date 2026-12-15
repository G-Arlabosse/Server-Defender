using UnityEngine;

public class Mediator : MonoBehaviour
{

    [SerializeField]
    private EnemyManager enemyManager;
    [SerializeField]
    private MapManager mapManager;
    [SerializeField]
    private TowerManager towerManager;
    [SerializeField]
    private PlayerCore player;

    static public Mediator instance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        instance = this;
    }

    public bool CheckTile(Vector3 position)
    {
        return mapManager.CheckTile(position);
    }

    public bool CreateTower(Vector3 position, TowerType type)
    {
        if (mapManager == null) return false;
        if (towerManager == null) return false;

        if (!CheckTile(position)) return false;

        Vector3 positionMiddle = new Vector3( (int) position.x + 0.5f, position.y, (int) position.z + 0.5f );

        if (!mapManager.CreateTower(positionMiddle)) return false;

        return towerManager.CreateTower(positionMiddle, type);
    }

    public void connectEnemyToPlayer(EnemyCore enemy)
    {
        enemy.OnDeath += player.AddMoney;
    }


}

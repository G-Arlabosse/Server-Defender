using UnityEngine;

public enum TowerType {WALL, SHOT, STOMP}

public class TowerManager : MonoBehaviour
{
    
    //[SerializeField] private MapManager mapManager;


    [SerializeField] private TowerFactory towerFactory;


    private void Start()
    {
        /*if (mapManager == null)
        {
            mapManager = GetComponent<MapManager>();
        }*/

        if (towerFactory == null)
        {
            towerFactory = GetComponent<TowerFactory>();
        }
    }

    public TowerCore CreateTower(Vector3 position, TowerType type)
    {

        TowerCore tower = towerFactory.GetOne(type);
        tower.Activate(position + new Vector3(0,0.5f,0));
        BlueprintGraph bg = tower.gameObject.GetComponent<BlueprintGraph>();
        if (bg != null)
        {
            string saveId = "Tower_" + position.x + "_" + position.y + "_" + position.z;
            bg.SetSaveID(saveId);
        }

        return tower;
    }

}

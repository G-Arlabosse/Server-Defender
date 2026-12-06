using UnityEngine;

public class MapCommunicant : MonoBehaviour
{

    [SerializeField] private MapManager mapManager;

    private void Start()
    {
        if (mapManager == null)
        {
            mapManager = GetComponent<MapManager>();
        }
    }

    public bool CreateTower(TowerType type)
    {
        return mapManager.CreateTower(type);
    }

    public bool CheckTile(Vector3 position)
    {
        return mapManager.checkTile(position);
    }

}
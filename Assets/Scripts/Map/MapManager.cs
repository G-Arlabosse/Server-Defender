using UnityEngine;

public class MapManager : MonoBehaviour
{

    [SerializeField] private MapCommunicant mapCommunicant;
    [SerializeField] private TilesManager tilesManager;
    [SerializeField] private TowerManager towerManager;
    [SerializeField] private FlowManager flowManager;

    private Vector3 positionSaved = Vector3.zero;
    public delegate void UpdateTowerFlow();
    public static event UpdateTowerFlow OnUpdateTowerFlow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (mapCommunicant == null)
        {
            mapCommunicant = GetComponent<MapCommunicant>();
            Debug.Assert(mapCommunicant != null, "MapCommunicant component is missing from the GameObject.");
        }
        if (tilesManager == null)
        {
            tilesManager = TilesManager.Instance;
        }
        if (towerManager == null)
        {
            towerManager = GetComponent<TowerManager>();
            Debug.Assert(towerManager != null, "TowerManager component is missing from the GameObject.");
        }

    }

    public bool CreateTower(TowerType type)
    {

        // Can't create a tower if the TilesManager doesn't exist
        if (tilesManager == null) return false;

        if (positionSaved == Vector3.zero) return false;

        if (!tilesManager.CanPlaceTowerAndPlace(positionSaved)) return false;


        towerManager.CreateTower(positionSaved, type);
        //Mounir addition :3 l'event update flow
        OnUpdateTowerFlow?.Invoke();
        //Mounir addition :3 check if the tower placement is legal
        bool test = flowManager.IsTowerLegal();
        return true;
    }

    public bool checkTile(Vector3 position)
    {
        if (tilesManager == null) return false;

        if (tilesManager.CanPlaceTower(position))
        {
            positionSaved = TilesManager.GetCenterPosition(position);

            return true;
        }
        else
        {
            return false;
        }
    }

}

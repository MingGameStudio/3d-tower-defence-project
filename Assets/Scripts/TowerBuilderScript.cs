using UnityEngine;

public class TowerBuilderScript : MonoBehaviour
{
    public GameObject towerGhost;
    public BuildingState buildingState;
    void OnMouseEnter()
    {
        if (buildingState.isInbuildingMode)
        {
            towerGhost.SetActive(true);
        }
    }

    void OnMouseExit()
    {
        if (buildingState.isInbuildingMode)
        {
            towerGhost.SetActive(false);
        }
    }

}

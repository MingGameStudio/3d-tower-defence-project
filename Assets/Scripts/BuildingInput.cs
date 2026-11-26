using UnityEngine;

public class BuildingInput : MonoBehaviour
{
    public BuildingState buildingState;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            buildingState.DisableBuildingMode();
        }
    }
}

using UnityEngine;

[CreateAssetMenu(fileName = "BuildingState", menuName = "Scriptable Objects/BuildingState")]
public class BuildingState : ScriptableObject
{
    public bool isInbuildingMode = false;

    public void EnableBuildingMode()
    {
        isInbuildingMode = true;
    }

    public void DisableBuildingMode()
    {
        isInbuildingMode = false;
    }
}

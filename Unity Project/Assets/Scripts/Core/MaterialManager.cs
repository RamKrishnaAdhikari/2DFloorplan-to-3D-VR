using UnityEngine;

public class MaterialManager : MonoBehaviour
{
    private enum Type{
        Wall,
        Window,
        Door,
        Floor,
        Roof
    }
    
    [SerializeField] private Material wallMaterial = null;
    [SerializeField] private Material windowMaterial = null;
    [SerializeField] private Material doorMaterial = null;
    [SerializeField] private Material floorMaterial = null;
    [SerializeField] private Material roofMaterial = null;
    
    private GameObject[] walls;
    private GameObject[] windows;
    private GameObject[] doors;
    private GameObject[] floors;
    private GameObject[] roofs;

    void OnEnable(){
        FloorPlanGenerator.OnStartFinished += onFloorPlanGenerated;
    }

    void OnDisable(){
        FloorPlanGenerator.OnStartFinished -= onFloorPlanGenerated;
    }

    void setMaterial(GameObject obj, Type type){
        switch(type){
            case Type.Wall:
                obj.GetComponent<Renderer>().material = wallMaterial;
                break;
            case Type.Window:
                obj.GetComponent<Renderer>().material = windowMaterial;
                break;
            case Type.Door:
                obj.GetComponent<Renderer>().material = doorMaterial;
                break;
            case Type.Floor:
                obj.GetComponent<Renderer>().material = floorMaterial;
                break;
            case Type.Roof:
                obj.GetComponent<Renderer>().material = roofMaterial;
                break;
            default:
                break;
        }
    }

    void getHouseObjects(){
        walls = GameObject.FindGameObjectsWithTag("wall");
        windows = GameObject.FindGameObjectsWithTag("window");
        doors = GameObject.FindGameObjectsWithTag("door");
        floors = GameObject.FindGameObjectsWithTag("floor");
        roofs = GameObject.FindGameObjectsWithTag("roof");
    }

    void onFloorPlanGenerated(){
        getHouseObjects();
        foreach(GameObject wall in walls){
            setMaterial(wall, Type.Wall);
        }
        foreach(GameObject window in windows){
            setMaterial(window, Type.Window);
        }
        foreach(GameObject door in doors){
            setMaterial(door, Type.Door);
        }
        foreach(GameObject floor in floors){
            setMaterial(floor, Type.Floor);
        }
        foreach(GameObject roof in roofs){
            setMaterial(roof, Type.Roof);
        }
    }
}

using UnityEngine;


public class SphereInteractions : MonoBehaviour
{
    public int sphereNumber;
    public int clickcount = 0;
    
    private void Awake()
    {
        print(sphereNumber);
    }
    private void OnMouseDown()
    {
        SphereManager.totalClicks++;
        clickcount++;
        print(" Sphere " + sphereNumber + " clicked! ");
        print("you clicked :  " +  clickcount +  "times");
        Debug.Log("Total clicks : " + SphereManager.totalClicks);
        
    }
}

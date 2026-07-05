using UnityEngine;
using UnityEngine.UIElements;

public class SphereManager : MonoBehaviour
{
    [SerializeField]
    private SphereInteractions sphere;

    [SerializeField]
    private Transform SphereParent;

    private int counter = 0;
    public static int totalClicks = 0;

    void Awake()
    {
        print("Awake");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print("Start");
    }


    // Update is called once per frame
    void Update()
    {
        print("Update");
    }

    private void OnEnable()
    {
    }

    [ContextMenu("Test")]
    private void Createspheres()
    {        
        int rows = 5;
        int cols = 5;
      
        for (int z = 0; z < rows; z+=2)       // rows: z-axis
        {
            for (int y = 0; y < cols; y+=2)   // columns: y-axis
            {
                Vector3 position = new Vector3(y, 0, z);
                SphereInteractions sphereScript = Instantiate(sphere, position, Quaternion.identity, SphereParent) ;
                var g = sphereScript;
                SphereInteractions gg = g.GetComponent<SphereInteractions>();
                counter++;
                g.transform.localPosition= position;

                sphereScript.sphereNumber = counter;

            }
        }
    }

}

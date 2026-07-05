using UnityEngine;

public class CylinderState : MonoBehaviour
{
    public bool hasBeenSelected = false;

    [HideInInspector] public bool isMovingUp = false;
    [HideInInspector] public bool isMovingDown = false;
    [HideInInspector] public Vector3 startPos;
    [HideInInspector] public Vector3 upPos;
    [HideInInspector] public float t = 0f;
    [HideInInspector] public float colorTimer = 0f;
    [HideInInspector] public Color originalColor;
    //private AudioSource audioSource;
    public bool isColorChanged = false;

    private void Start()
    {
        
        originalColor = GetComponent<Renderer>().material.color; //initial color
        

    }

    private void OnMouseDown()
    {
        float currentY = transform.localPosition.y;

        if (currentY >= 0.1f && currentY <= 0.5f)
        {
            GetComponent<Renderer>().material.color = Color.red;//gets colored red
            isColorChanged = true;
            colorTimer = 0f;

            CylinderManager.Instance.PlayHitSound();

            CylinderManager.Instance.cylinderHits();

            UiManager.Instance.AddScore(1);

            if (CylinderManager.Instance.animator != null)
            {
                CylinderManager.Instance.animator.SetTrigger("Hit");
            }
        }
    }

}

//https://jsonplaceholder.typicode.com/posts 
// call  this api and show title as text in scroll view 
using System.Collections.Generic;
using UnityEngine;

public class CylinderManager : MonoBehaviour
{
    [SerializeField]
    private Transform[] cylindersArray;

    [SerializeField]
    private AudioSource audioSource;

    [SerializeField] 
    private AudioClip hitClip;

    [SerializeField]
    private float upHeight = 0.334f;

    [SerializeField]
    private float moveSpeed = 6f;
    public Animator animator;

    private int hitCounter = 0;

    public static CylinderManager Instance;

    public void StartGame()
    {
        InvokeRepeating(nameof(PickRandomCylinder), 0, 1.5f);
    }
    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        for (int i = 0; i < cylindersArray.Length; i++)
        {
            Transform cyl = cylindersArray[i];
            CylinderState state = cyl.GetComponent<CylinderState>();

            
            if (state.isMovingUp)
            {
                state.t += Time.deltaTime * moveSpeed;
                cyl.localPosition = Vector3.Lerp(state.startPos, state.upPos, state.t);

                if (state.t >= 1f)
                {
                    state.isMovingUp = false;
                    state.isMovingDown = true;
                    state.t = 0f;
                }
            }
            else if (state.isMovingDown)
            {
                state.t += Time.deltaTime * moveSpeed;
                cyl.localPosition = Vector3.Lerp(state.upPos, state.startPos, state.t);

                if (state.t >= 1f)
                {
                    state.isMovingDown = false;
                    state.hasBeenSelected = false;
                }
            }

            
            if (state.isColorChanged)
            {
                state.colorTimer += Time.deltaTime;
                if (state.colorTimer >= 1f) // color goes back to original after 1f
                {
                    cyl.GetComponent<Renderer>().material.color = state.originalColor;
                    state.isColorChanged = false;
                }
            }
        }
    }


    [ContextMenu("Test")]
    private void PickRandomCylinder()
    {
        List<Transform> availableCylinders = new List<Transform>();

        for (int i = 0; i < cylindersArray.Length; i++)
        {
            CylinderState state = cylindersArray[i].GetComponent<CylinderState>();
            if (!state.hasBeenSelected)
            {
                availableCylinders.Add(cylindersArray[i]);
            }
        }

        if (availableCylinders.Count == 0)
        {
            Debug.Log("All cylinders have been selected!");
            CancelInvoke(nameof(PickRandomCylinder));
            return;
        }

        int index = Random.Range(0, availableCylinders.Count);
        Transform chosenCyl = availableCylinders[index];
        CylinderState chosenState = chosenCyl.GetComponent<CylinderState>();

        chosenState.hasBeenSelected = true;
        chosenState.startPos = chosenCyl.localPosition;
        chosenState.upPos = new Vector3(chosenState.startPos.x, upHeight, chosenState.startPos.z);
        chosenState.t = 0f;
        chosenState.isMovingUp = true;

        Debug.Log("Cylinder " + chosenCyl.name + " started moving up!");

        Transform pomni = chosenCyl.GetComponentInChildren<Transform>();
        if (pomni != null)
        {
            HammerController.Instance.SetTarget(pomni);
        }
    }
    public void cylinderHits()
    {
        hitCounter++;
        Debug.Log("Cylinder hits count = " + hitCounter);
    }
    public void PlayHitSound()
    {
       AudioSourceManager.Instance.PlaySound(hitClip);
    }


}



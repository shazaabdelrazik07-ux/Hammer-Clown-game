using UnityEngine;

public class HammerController : MonoBehaviour
{
    public static HammerController Instance;

    public float moveSpeed = 5f;
    private Vector3? targetPosition = null;
    private Animator animator;

    [SerializeField] private Vector3 offset = new Vector3(0, 0.5f, 0);
    

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    
    public void SetTarget(Transform clown)
    {
        
        targetPosition = clown.position + offset;
    }

    void Update()
    {
        if (targetPosition.HasValue)
        {
            
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition.Value,
                moveSpeed * Time.deltaTime
            );

            
            float dist = Vector3.Distance(transform.position, targetPosition.Value);
            if (dist < 0.05f)
            {
                targetPosition = null;
            }
        }
    }

    private void OnMouseDown()
    {

    }
}

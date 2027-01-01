using UnityEngine;

[RequireComponent(typeof(NpcEngine))]
public class VillagerManagement : MonoBehaviour
{
    private Vector3 anchor;
    [SerializeField] private float radius = 5f;
    [SerializeField] private VillagerStates currentState;
    [SerializeField] private float waitingTime = 6.0f;
    
    private float currentTime = 0f;
    private NpcEngine npcEngine;
    public enum VillagerStates
    {
        Walking,
        Waiting

    }

    private Vector3 DrawANewPosition(Vector3 position)
    {
        Vector2 offset = Random.insideUnitCircle * radius; // Posição aleatória
        position += new Vector3(offset.x, 0f, offset.y); // Posição aleatória somada a posição inicial
        return position;
    }


    void Awake()
    {
        npcEngine = GetComponent<NpcEngine>();

    }

    void Start()
    {   
        currentState = VillagerStates.Waiting;
        anchor = transform.position;
        
    }


    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case VillagerStates.Waiting:
                currentTime += Time.deltaTime;

                if(currentTime > waitingTime)
                {
                    currentTime = 0f;
                    npcEngine.SetDestination(DrawANewPosition(anchor));
                    currentState = VillagerStates.Walking;
                }

                
                break;  
            case VillagerStates.Walking:

                if(!npcEngine.HasDestination)
                {
                    currentState = VillagerStates.Waiting;
                }

                break;
            default:
                break;
            
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(anchor,radius);
    }
}

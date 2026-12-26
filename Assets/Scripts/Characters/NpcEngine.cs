using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class NpcEngine : MonoBehaviour
{
    private Rigidbody rb;
    private ObstacleAvoidance obstacleAvoidance;
    [SerializeField] private Transform targetPoint;
    private Vector3 targetPosition;
    public bool HasDestination {get; private set;}
  

    [Min(0.1f)]
    [SerializeField] private float stoppingDistance = 0.5f;

    [Min(0.1f)]
    [SerializeField] private float decelerationRadius = 4;

    [Min(0.1f)]
    [SerializeField] private float maxSpeed = 5;

    [Min(0.1f)]
    [SerializeField] private float maxAccelleration = 20;

    [Min(0.1f)]
    [SerializeField] private float rotationSpeed = 360.00f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        obstacleAvoidance = GetComponent<ObstacleAvoidance>();
    }

    void OnValidate()
    {
        if(decelerationRadius < stoppingDistance)
        {
            decelerationRadius = stoppingDistance;
        }
    }

    void Start()
    {
        if(targetPoint != null)
        {
            SetDestination(targetPoint.position);
        }
    }

    private Vector3 CalculateVelocity()
    {
        Vector3 desiredVelocity;
        Vector3 toTarget;
        Vector3 avoidance;


        if(!HasDestination)
        {
            return Vector3.zero;
        } 
        
        toTarget = targetPosition - rb.position;
        toTarget.y = 0f;


        float horizontalDistance = Mathf.Sqrt((toTarget.x * toTarget.x) + (toTarget.z * toTarget.z)); // Magnitude(Teorema de Pitogoras)
        
        if(horizontalDistance <= stoppingDistance)
        {
            Stop();
            return Vector3.zero;
        } 
        else if(horizontalDistance <= decelerationRadius)
        {
            desiredVelocity = maxSpeed * (toTarget / decelerationRadius);
        }
        else
        {
            desiredVelocity = new Vector3(toTarget.x / horizontalDistance, toTarget.y / horizontalDistance, toTarget.z / horizontalDistance) * maxSpeed; // Normalização
        }


        if(obstacleAvoidance != null)
        {
            avoidance = obstacleAvoidance.RedirectNpc(desiredVelocity.normalized,horizontalDistance);
            desiredVelocity = desiredVelocity + avoidance;
        }

        desiredVelocity = Vector3.ClampMagnitude(desiredVelocity,maxSpeed);
        return desiredVelocity;
    }

    private Vector3 CalculateAccelleration(Vector3 currentVelocity)
    {
        Vector3 desiredVelocity = CalculateVelocity();
        Vector3 requiredAcceleration = (desiredVelocity - currentVelocity) / Time.fixedDeltaTime;
        requiredAcceleration = Vector3.ClampMagnitude(requiredAcceleration,maxAccelleration);
        return requiredAcceleration;
    }

    private void UpdateRotation(Vector3 currentVelocity)
    {
        if(currentVelocity.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(currentVelocity);
            Quaternion nextRotation = Quaternion.RotateTowards(rb.rotation, targetRotation,rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(nextRotation);
        }
    }


    void FixedUpdate()
    {
        Vector3 currentVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        Vector3 requireAccelleration = CalculateAccelleration(currentVelocity);
        UpdateRotation(currentVelocity);
        rb.AddForce(requireAccelleration, ForceMode.Acceleration);

    }

    public void SetDestination(Vector3 destination)
    {
        targetPosition = destination;
        HasDestination = true;
    }

    public void Stop()
    {
        HasDestination = false;
    }

    void OnDrawGizmosSelected()
    {
        if(HasDestination)
        {
            Gizmos.color = Color.violet;
            Gizmos.DrawLine(transform.position,targetPosition);

            Gizmos.color = new Color(1.5f, 0f, 0f, 0.2f);
            Gizmos.DrawSphere(targetPosition, decelerationRadius);

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(targetPosition,stoppingDistance);
        }
        
    }

}
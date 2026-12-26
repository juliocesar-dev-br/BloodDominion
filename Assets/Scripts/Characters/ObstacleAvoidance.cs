using UnityEngine;

public class ObstacleAvoidance : MonoBehaviour
{
    [SerializeField] private float sensorRadius = 0.5f; // Largura do personagem
    [SerializeField] private LayerMask obstacleLayer;

    [Min(0.5f)] 
    [SerializeField] private float detectDistance = 3f; // Distância da detecção do sensor
    [SerializeField] private float intensity = 8.0f; // Força de desvio
    private Vector3 sensorOrigin;

    public Vector3 RedirectNpc(Vector3 direction, float reachTheDestination)
    {
       
        sensorOrigin = transform.position + Vector3.up;

        float effectiveDistance = Mathf.Min(detectDistance,reachTheDestination); // menor distância entre o alcance do sensor e o destino
        
        if(effectiveDistance <= 0f)
        {
            return Vector3.zero;
        }

        if(direction.sqrMagnitude <= 0.0001f)
        {
            return Vector3.zero;
        }

        if(Physics.SphereCast(sensorOrigin, sensorRadius,direction ,out RaycastHit hit, effectiveDistance, obstacleLayer))
        {
            // Normal horizontal
            Vector3 normal = hit.normal;
            normal.y = 0;
            normal.Normalize(); // Teorema de Pitagoras

            // Conseguindo a tangente com produto vetorial: (Vetor para cima Y * normal)

            
            float newX = (Vector3.up.y * normal.z) - (Vector3.up.z * normal.y);
            float newY = (Vector3.up.z * normal.x) - (Vector3.up.x * normal.z);
            float newZ = (Vector3.up.x * normal.y) - (Vector3.up.y * normal.x);

            Vector3 crossProduct = new Vector3(newX, newY, newZ);

            // Produto escalar (Úm uníco número):

            float dotProduct = (direction.x * crossProduct.x) + (direction.y * crossProduct.y) + (direction.z * crossProduct.z); // (Direção para frente * Produto Vetorial)

            if(dotProduct < 0)
            {
                crossProduct = crossProduct * (-1f); // Mudando o sinal da tangente
            }

            // Calcular urgência:

            float urgency = 1 - Mathf.Clamp01((hit.distance / effectiveDistance)); // R: Porcentagem de urgência para evitar o obstáculo
            
            // Somar dois vetores perpendicurales

            Vector3 sumVectors = normal + crossProduct;
            sumVectors.Normalize();
            sumVectors = sumVectors * urgency;
            
            Debug.DrawRay(hit.point,normal, Color.cyan);
            Debug.DrawRay(hit.point, crossProduct, Color.yellow);
            Debug.DrawRay(hit.point,sumVectors, Color.green);

            return sumVectors * intensity;
           
        }

        return Vector3.zero;

    }

    void OnDrawGizmosSelected()
    {
        sensorOrigin = transform.position + Vector3.up;

        Gizmos.color = Color.red;
        Vector3 destiny = sensorOrigin + transform.forward * detectDistance;
        Gizmos.DrawLine(sensorOrigin, destiny);
        Gizmos.DrawWireSphere(destiny, sensorRadius);
    }
}

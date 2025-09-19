using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform p1, p2;
    public float distance;
    public float radius;
    public Color gizmosColor;

    public Vector3 rotationSpeed = new Vector3(0, 100, 0);
    public Vector3 direction;
    public Quaternion targetRotation;

    void Start()
    {
        
    }

    void Update()
    {
        distance = Vector3.Distance(p1.position, p2.position);
        if (distance <= radius)
        {
            gizmosColor = Color.red;
            direction = p2.position - p1.position;
            targetRotation = Quaternion.LookRotation(direction);
            p1.rotation = targetRotation;
        }
        else
        {
            gizmosColor = Color.green;
            p1.transform.Rotate(rotationSpeed * Time.deltaTime);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmosColor;
        Gizmos.DrawWireSphere(p1.position, radius);
    }
}

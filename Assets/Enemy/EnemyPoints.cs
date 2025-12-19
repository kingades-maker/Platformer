using UnityEngine;

public class EnemyPoints : MonoBehaviour
{
    public Vector3 current, target;  // fixed positions
    public float speed;
    bool isMovingToTarget = true;
   
    void Start()
    {
        transform.position = current;  // start at current
    }

    void Update()
    {
        if (isMovingToTarget)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            
        }

            if (Vector3.Distance(transform.position, target) < 0.1f)
            {
                
                (current, target) = (target, current);
            }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(other.gameObject);
        }
    }


}

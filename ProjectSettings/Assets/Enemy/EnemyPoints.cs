using UnityEngine;

public class EnemyPoints : MonoBehaviour
{
    public Vector3 current, target;  // fixed positions
    public float speed;

    void Start()
    {
        transform.position = current;  // start at current
    }

    void Update()
    {
        // Move toward the target
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // If we reached the target, swap current and target
        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            /*Vector3 oldTarg = target;
            target = current;
            current = oldTarg; */

            (current, target) = (target, current); //makes no difference if values are swapped or not when using Tuple
           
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

using UnityEngine;

public class Hoaming : MonoBehaviour
{
    public Transform Enemy;
    public float speed = 2f;
    private float minDistance = 0.2f;
    private float range;

    void Update()
    {
        Enemy = GameObject.FindWithTag("Enemy").transform;
        range = Vector2.Distance(transform.position, Enemy.position);

        if (range > minDistance)
        {
            Debug.Log(range);
            Enemy = GameObject.FindWithTag("Enemy").transform;
            transform.position = Vector2.MoveTowards(transform.position, Enemy.position, speed * Time.deltaTime);
        }
    }
}

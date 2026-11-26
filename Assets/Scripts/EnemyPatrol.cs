using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float leftDistance = 3f;    // how far left of the start position
    public float rightDistance = 3f;   // how far right of the start position

    private float leftX;
    private float rightX;
    private int direction = 1;         // 1 = right, -1 = left

    private void Start()
    {
        leftX = transform.position.x - leftDistance;
        rightX = transform.position.x + rightDistance;
    }

    private void Update()
    {
        // move on the x axis only
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime, Space.World);

        if (transform.position.x >= rightX)
        {
            direction = -1;
            Flip();
        }
        else if (transform.position.x <= leftX)
        {
            direction = 1;
            Flip();
        }
    }

    private void Flip()
    {
        // optional: make the cat face the way he walks
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.RespawnPlayer(other.gameObject);
        }
    }
}
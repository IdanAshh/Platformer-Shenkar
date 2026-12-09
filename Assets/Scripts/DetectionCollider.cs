using UnityEngine;

public class DetectionCollider : MonoBehaviour
{
    public GameManager manager; 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("item"))
        {
            manager.OnCollected();
            collision.gameObject.SetActive(false);

        }
                if(collision.gameObject.CompareTag("enemy"))
        {
            

        }

    }
}

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int ItemsCollected = 0;
    public int ItemsCollectedMax = 4;
    public Transform StartPoint;
    public GameObject Dog;
    

    private void Awake()
    {
    Instance = this;
    }
    void Start()
    {
        
    }
    void Update()
    {
        
    }

    public void OnCollected()
    {
        ItemsCollected +=1;
        if(ItemsCollected>=ItemsCollectedMax)
        {
            Dog.SetActive(true);
        }
    }
        public void RespawnPlayer(GameObject player)
    {
        player.transform.position = StartPoint.transform.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;   // use rb.velocity on older Unity versions
    }
}

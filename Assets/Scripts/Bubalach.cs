using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public int Health = 0;
    public bool Alive; 
    public string Name;
    public int speed;
    public GameObject MyObject;

   void Update()
    {
        if(Alive == true)
        {
            Plus();
        }
        
    }

    private void Plus( )
    {
        speed ++;
    }

}

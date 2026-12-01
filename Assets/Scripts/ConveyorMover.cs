using UnityEngine;

public class ConveyorMover : MonoBehaviour
{
    public float speed = 1.5f; 

    
    void OnCollisionStay(Collision otherObject)
    {
        
        otherObject.transform.Translate(Vector3.right * speed * Time.deltaTime, Space.World);
    }
}
using UnityEngine;

public class PlayerGarbageCollection : MonoBehaviour
{
    
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.TryGetComponent<Garbage>(out Garbage _))
        {
            Destroy(other.gameObject);
        }    
    }
}
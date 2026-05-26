using UnityEngine;

public class Socket : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            OnSocketOff?.Invoke();
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D other) 
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            OnSocketOff?.Invoke();
            Destroy(this.gameObject);
        }
    }

    public static event System.Action OnSocketOff;
}
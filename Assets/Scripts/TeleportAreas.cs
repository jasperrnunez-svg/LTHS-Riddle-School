using UnityEngine;

public class TeleportAreas : MonoBehaviour
{

    public Transform destination;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {

            if (destination != null && Input.GetKeyDown(KeyCode.E))
            {
               other.transform.position = destination.position; 
            }
            else
            {
                Debug.Log("Destination is empty. Did not teleport");
            }
        }
    }
}

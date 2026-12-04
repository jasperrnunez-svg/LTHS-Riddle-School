using UnityEngine;
using TMPro;

public class ProxiimityText : MonoBehaviour
{
    public GameObject popupText;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (popupText != null)
        {
            popupText.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            popupText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            popupText.SetActive(false);
        }
        
    }
}

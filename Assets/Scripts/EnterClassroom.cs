using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EnterClassroom : MonoBehaviour
{
    public string sceneName;
    private bool isPlayerTouching = false;
    public GameObject popupText;
    public TMP_Text myText;

    void Start()
    {
        myText.text = "E to Enter";
        if (popupText != null)
        {
            popupText.SetActive(false);
        }
    }

    void Update()
    {
        if (isPlayerTouching && Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerTouching = true;
            popupText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerTouching = false;
            popupText.SetActive(false);
        }
        
    }
}

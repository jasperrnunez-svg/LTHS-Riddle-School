using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EnterClassroom : MonoBehaviour
{
    public string sceneName;
    private bool isPlayerTouching = false;

    //static variables between scenes
    public static Vector3 savedPlayerPosition;
    public static bool hasSavedPosition;

    private GameObject playerObj;

    void Update()
    {
        if (isPlayerTouching && Input.GetKeyDown(KeyCode.E))
        {
            if (playerObj != null)
            {
                savedPlayerPosition = playerObj.transform.position;
                hasSavedPosition = true;
            }

            SceneManager.LoadScene(sceneName);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerTouching = true;
            playerObj = other.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerTouching = false;
            playerObj = null;
        }
        
    }
}

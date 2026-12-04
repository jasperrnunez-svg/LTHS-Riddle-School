using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitClassroom : MonoBehaviour
{
    public string sceneName;
    
    private void OnMouseDown()
    {
        SceneManager.LoadScene(sceneName);
    }
}

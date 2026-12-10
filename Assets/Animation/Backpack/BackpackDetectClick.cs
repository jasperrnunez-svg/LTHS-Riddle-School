using UnityEngine;
using UnityEngine.EventSystems;

public class BackpackDetectClick : MonoBehaviour, IPointerClickHandler
{
    public GameObject hotbar;
    public float targetPosition = 3.0f;
    public float slideSpeed = 5.0f;
    private bool isOpen;
    private bool slideUp;
    private bool slideDown;

    public void OnPointerClick(PointerEventData eventData)
    {
        isOpen = !isOpen;
        if(isOpen){
            slideUp = true;
        }
        else{
            slideDown = true;
        }
    }

    void Update()
    {
        if (slideUp){
            Vector3 targetPos = new Vector3(hotbar.transform.position.x, targetPosition, hotbar.transform.position.z);
            slideUp = false;
        }
    }
}
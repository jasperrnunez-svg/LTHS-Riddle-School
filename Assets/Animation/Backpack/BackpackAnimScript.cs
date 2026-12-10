using UnityEngine;
using UnityEngine.EventSystems; // Required for pointer events

[RequireComponent(typeof(Animator), typeof(Collider2D))]
public class BackpackAnimScript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Animator anim;

    void Start()
    {
        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        anim.SetBool("IsHovered", true);
        Debug.Log("Hovered!");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        anim.SetBool("IsHovered", false);
    }
}

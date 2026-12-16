using UnityEngine;
using UnityEngine.EventSystems;

public class ObtentionBubbleDetector : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler
{
    private Animator _iconAnimator;

    void Start()
    {
        _iconAnimator = GetComponentInChildren<Animator>();
        RectTransform descBubblesFather = GameObject.FindGameObjectWithTag("DescBubblesParent").GetComponent<RectTransform>();
        ChangeParent(_iconAnimator.GetComponent<RectTransform>(), descBubblesFather);
    }

    private void ChangeParent(RectTransform rect, RectTransform newParent)
    {
        rect.SetParent(newParent, true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _iconAnimator.SetBool("appear", true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _iconAnimator.SetBool("appear", false);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
#if PLATFORM_ANDROID
        _iconAnimator.SetBool("appear", false);
#endif
    }
}

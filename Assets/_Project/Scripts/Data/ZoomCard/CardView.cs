using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardView : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private CardData data;
    [SerializeField] private Image artworkImage;
    [SerializeField] private CardZoom zoom;
    [SerializeField] private float holdDuration = 0.4f;

    private Coroutine hold;

    private void Start()
    {
        artworkImage.sprite = data.artwork;
    }

    public void OnPointerDown(PointerEventData e)
    {
        Debug.Log("Carte touchée");
        Release();
        hold = StartCoroutine(WaitThenShow());
    }

    public void OnPointerUp(PointerEventData e) => Release();

    public void OnPointerExit(PointerEventData e) => Release();

    private IEnumerator WaitThenShow()
    {
        yield return new WaitForSeconds(holdDuration);
        zoom.Show(data);
    }

    private void Release()
    {
        if (hold != null) StopCoroutine(hold);
        hold = null;
        zoom.Hide();
    }
}

using System;                   // Action (événements)
using System.Collections;       // coroutines
using UnityEngine;              // fonctions de base de Unity
using UnityEngine.EventSystems; // clics, toucher, glisser-déposer
using UnityEngine.UI;           // Image

// La carte visible à l'écran : appui long = zoom, glisser = jouer depuis la main
public class CardView : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public static event Action<CardView> Clicked;           // une carte a été touchée
    public static event Action<CardView, CardView> DroppedOn; // (carte lâchée, carte visée)

    [SerializeField] private Image artworkImage;        // image de l'illustration
    [SerializeField] private float holdDuration = 0.4f; // durée d'un appui long

    public CardData Data { get; private set; }  // fiche de la carte
    public HandZone Hand { get; set; }          // non nul = carte de la main du joueur

    private CanvasGroup group;   // sert à laisser passer les clics pendant le glisser
    private Coroutine hold;      // minuteur de l'appui long
    private bool zoomed;         // le zoom s'est ouvert pendant cet appui
    private bool dragging;       // on est en train de glisser
    private Transform home;      // parent d'origine (la main)
    private int homeIndex;       // place d'origine dans la main

    private void Awake()
    {
        if (!TryGetComponent(out group)) group = gameObject.AddComponent<CanvasGroup>(); // crée le groupe si absent
    }

    public void Setup(CardData card) // appelé à la création
    {
        Data = card;                        // mémorise la fiche
        artworkImage.sprite = card.artwork; // affiche l'illustration
    }

    // ---------- Zoom (appui long) ----------
    public void OnPointerDown(PointerEventData e)
    {
        Release();                             // annule un minuteur éventuel
        zoomed = false;
        hold = StartCoroutine(WaitThenShow()); // lance le minuteur
    }

    public void OnPointerUp(PointerEventData e) => Release();   // le doigt se lève
    public void OnPointerExit(PointerEventData e) => Release(); // le doigt sort

    public void OnPointerClick(PointerEventData e)
    {
        if (!zoomed) Clicked?.Invoke(this); // un appui court est un clic (pas après un zoom)
    }

    private IEnumerator WaitThenShow()
    {
        yield return new WaitForSeconds(holdDuration);        // attend l'appui long
        zoomed = true;
        if (CardZoom.Instance != null) CardZoom.Instance.Show(Data); // affiche en grand
    }

    private void Release() // fin de l'appui
    {
        if (hold != null) StopCoroutine(hold);
        hold = null;
        if (CardZoom.Instance != null) CardZoom.Instance.Hide(); // ferme le zoom
    }

    // ---------- Glisser-déposer ----------
    public void OnBeginDrag(PointerEventData e)
    {
        if (Hand == null || !Hand.Interactable) return; // seules les cartes de la main, pendant ton tour
        dragging = true;
        Release();                                       // ferme le zoom
        home = transform.parent;                         // retient la place dans la main
        homeIndex = transform.GetSiblingIndex();
        transform.SetParent(GetComponentInParent<Canvas>().rootCanvas.transform, true); // passe au-dessus de tout
        transform.SetAsLastSibling();
        group.blocksRaycasts = false; // la carte glissée ne bloque plus les zones dessous
        group.alpha = 0.85f;          // légèrement transparente
    }

    public void OnDrag(PointerEventData e)
    {
        if (dragging) transform.position = e.position; // suit le doigt
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!dragging) return;
        dragging = false;
        group.blocksRaycasts = true;           // redevient touchable
        group.alpha = 1f;
        transform.SetParent(home, false);      // retourne dans la main
        transform.SetSiblingIndex(homeIndex);  // (si la carte a été jouée, elle est détruite juste après)
    }

    public void OnDrop(PointerEventData e) // une autre carte est lâchée sur celle-ci
    {
        CardView dragged = e.pointerDrag != null ? e.pointerDrag.GetComponent<CardView>() : null;
        if (dragged != null && dragged != this) DroppedOn?.Invoke(dragged, this);
    }
}

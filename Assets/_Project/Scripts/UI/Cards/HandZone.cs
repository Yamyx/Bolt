using UnityEngine; // fonctions de base de Unity

// La main du joueur. Besoin d'un CanvasGroup sur le même objet.
public class HandZone : MonoBehaviour
{
    [SerializeField] private CardView cardPrefab; // modèle de carte

    private CanvasGroup group; // active ou non les interactions

    public bool Interactable => group.interactable; // les cartes peuvent-elles être glissées ?

    private void Awake()
    {
        if (!TryGetComponent(out group)) group = gameObject.AddComponent<CanvasGroup>();
        for (int i = transform.childCount - 1; i >= 0; i--) // nettoie les cartes de l'éditeur
        {
            GameObject child = transform.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }
        SetInteractable(false); // bloquée tant que ce n'est pas ton tour
    }

    public CardView Add(CardData card) // une carte arrive dans la main
    {
        CardView view = Instantiate(cardPrefab, transform);
        view.Setup(card);
        view.Hand = this; // cette carte peut être glissée
        return view;
    }

    public void Remove(CardView view) // la carte quitte la main
    {
        view.gameObject.SetActive(false);
        Destroy(view.gameObject);
    }

    public void SetInteractable(bool on) => GroupUtil.SetInteractable(group, on); // ton tour ou non
}

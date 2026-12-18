using UnityEngine; // fonctions de base de Unity

// Petits outils pour piloter les CanvasGroup
public static class GroupUtil
{
    // Active ou désactive les interactions (le groupe est grisé quand il est désactivé)
    public static void SetInteractable(CanvasGroup g, bool on)
    {
        if (g == null) return;      // groupe non assigné : rien à faire
        g.interactable = on;        // boutons utilisables ou non
        g.alpha = on ? 1f : 0.6f;   // grisé quand inactif
    }

    // Affiche ou cache un panneau sans le désactiver (il ne bloque jamais les clics)
    public static void SetVisible(CanvasGroup g, bool on)
    {
        g.alpha = on ? 1f : 0f;     // visible ou invisible
        g.interactable = false;     // rien à cliquer dedans
        g.blocksRaycasts = false;   // laisse passer les clics
    }
}

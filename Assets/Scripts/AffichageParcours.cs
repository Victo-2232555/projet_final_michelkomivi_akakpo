using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Affiche le menu de départ, les compteurs et le résultat de la partie.
/// </summary>

public class AffichageParcours : MonoBehaviour
{
    [Header("Interface en jeu (HUD)")]
    [Tooltip("Affiche le nombre de pièces collectées par le joueur.")]
    [SerializeField] private TMP_Text textePieces;

    [Tooltip("Affiche le nombre de vies restantes du joueur.")]
    [SerializeField] private TMP_Text texteVies;

    [Tooltip("Affiche le chronomètre ou le temps restant de la partie.")]
    [SerializeField] private TMP_Text texteTemps;

    [Header("Démarrage et aide")]
    [Tooltip("Panneau affiché à l'écran titre avant le début de la partie.")]
    [SerializeField] private GameObject panneauDemarrage;

    [Tooltip("Bouton permettant d'ouvrir le menu d'aide pendant la partie.")]
    [SerializeField] private GameObject boutonAideEnJeu;

    [Tooltip("Panneau contenant les instructions et les contrôles du jeu.")]
    [SerializeField] private GameObject panneauAide;

    [Header("Fin de partie")]
    [Tooltip("Panneau affiché lorsque la partie est gagnée ou perdue.")]
    [SerializeField] private GameObject panneauFin;

    [Tooltip("Affiche le titre du résultat (ex. : Victoire ou Défaite).")]
    [SerializeField] private TMP_Text texteResultat;

    [Tooltip("Explique la cause de la fin de partie (ex. : Temps écoulé, Plus de vies).")]
    [SerializeField] private TMP_Text texteRaison;

    [Tooltip("Affiche le score final obtenu à la fin de la partie.")]
    [SerializeField] private TMP_Text texteScore;

    [Tooltip("Bouton permettant de relancer une nouvelle partie.")]
    [SerializeField] private Button boutonRejouer;


    /// <summary>
    /// Affiche le menu avant le départ ou le bouton d’aide pendant le jeu.
    /// </summary>
    /// <param name="visible">Vrai pour afficher le menu, faux pour passer au parcours.</param>
    public void AfficherDemarrage(bool visible)
    {
        panneauDemarrage.SetActive(visible);
        boutonAideEnJeu.SetActive(!visible);
    }

    /// <summary>
    /// Affiche le nombre de pièces en main et l’objectif à atteindre.
    /// </summary>
    /// <param name="nombre">Total transmis à l’initialisation, après un ramassage ou après une perte.</param>
    public void AfficherPieces(int nombre)
    {
        textePieces.text = $"Pièces : {nombre} / {GestionPartie.ObjectifPieces}";
    }

    /// <summary>
    /// Met à jour le nombre de vies à l’écran.
    /// </summary>
    /// <param name="nombre">Nombre de vies encore disponibles.</param>
    public void AfficherVies(int nombre)
    {
        texteVies.text = $"Vies : {nombre}";
    }

    /// <summary>
    /// Présente le temps restant sous la forme minutes et secondes, avec deux chiffres par valeur.
    /// </summary>
    /// <param name="secondesRestantes">Nombre de secondes arrondi à l’entier supérieur par le chronomètre.</param>
    public void AfficherTemps(int secondesRestantes)
    {
        int minutes = secondesRestantes / 60;
        int secondes = secondesRestantes % 60;
        texteTemps.text = $"{minutes:00}:{secondes:00}";
    }

    /// <summary>
    /// Ferme l’aide et affiche le bilan de la partie avec le bouton Rejouer.
    /// </summary>
    /// <param name="titre">Victoire ou défaite.</param>
    /// <param name="raison">Événement qui a mis fin à la partie.</param>
    /// <param name="pieces">Nombre de pièces que le joueur possède à la fin.</param>
    public void AfficherFin(string titre, string raison, int pieces)
    {
        // Le temps peut s’écouler pendant la lecture des consignes en pleine partie.
        panneauAide.SetActive(false);
        texteResultat.text = titre;
        texteRaison.text = raison;
        texteScore.text = $"Pièces : {pieces} / {GestionPartie.ObjectifPieces}";
        panneauFin.SetActive(true);
        boutonRejouer.Select();
    }
}

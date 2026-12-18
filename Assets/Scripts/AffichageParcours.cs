using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Affiche les compteurs pendant le parcours et le résultat de la partie.
/// </summary>
/// <remarks>
/// Gestion de l'affichage de fin générée avec ChatGPT (OpenAI), le 17 décembre 2026.
/// </remarks>
public class AffichageParcours : MonoBehaviour
{
    [SerializeField] private TMP_Text textePieces;
    [SerializeField] private TMP_Text texteVies;
    [SerializeField] private TMP_Text texteTemps;

    [Header("Fin de partie")]
    [SerializeField] private GameObject panneauAide;
    [SerializeField] private GameObject panneauFin;
    [SerializeField] private TMP_Text texteResultat;
    [SerializeField] private TMP_Text texteRaison;
    [SerializeField] private TMP_Text texteScore;
    [SerializeField] private Button boutonRejouer;

    public void AfficherPieces(int nombre)
    {
        textePieces.text = $"Pièces : {nombre} / {GestionPartie.ObjectifPieces}";
    }

    public void AfficherVies(int nombre)
    {
        texteVies.text = $"Vies : {nombre}";
    }

    public void AfficherTemps(int secondesRestantes)
    {
        int minutes = secondesRestantes / 60;
        int secondes = secondesRestantes % 60;
        texteTemps.text = $"{minutes:00}:{secondes:00}";
    }

    public void AfficherFin(string titre, string raison, int pieces)
    {
        // Le temps peut s'écouler pendant que le joueur consulte l'aide.
        panneauAide.SetActive(false);
        texteResultat.text = titre;
        texteRaison.text = raison;
        texteScore.text = $"Pièces : {pieces} / {GestionPartie.ObjectifPieces}";
        panneauFin.SetActive(true);
        boutonRejouer.Select();
    }
}

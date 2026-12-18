using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Gère le temps de la partie et ses trois conditions de fin.
/// </summary>
/// <remarks>
/// Code généré avec ChatGPT (OpenAI), le 17 décembre 2026.
/// Événements du cours : https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/evenements/
/// </remarks>
public class GestionPartie : MonoBehaviour
{
    public const int ObjectifPieces = 6;

    [SerializeField, Min(1f)] private float duree = 120f;
    [SerializeField] private PlayerInput controles;
    [SerializeField] private AudioSource musique;
    [SerializeField] private AffichageParcours affichage;

    private int nombrePieces;
    public float TempsRestant { get; private set; }
    public bool EstTerminee { get; private set; }

    private void Awake()
    {
        TempsRestant = duree;
        affichage.AfficherTemps(Mathf.CeilToInt(TempsRestant));
    }

    private void Update()
    {
        if (EstTerminee) return;

        // Actualise le texte seulement lorsque la seconde affichée change.
        int secondesAvant = Mathf.CeilToInt(TempsRestant);
        TempsRestant = Mathf.Max(0f, TempsRestant - Time.deltaTime);
        int secondes = Mathf.CeilToInt(TempsRestant);

        if (secondes != secondesAvant)
            affichage.AfficherTemps(secondes);

        if (TempsRestant <= 0f)
            TerminerPartie("Défaite", "Le temps est écoulé.");
    }

    // Abonnée à l'événement piecesModifiees de CompteurPieces.
    public void VerifierPieces(int nombre)
    {
        nombrePieces = nombre;
        if (nombrePieces >= ObjectifPieces)
            TerminerPartie("Victoire !", "Tu as ramassé les six pièces.");
    }

    // Abonnée à l'événement viesModifiees de GestionVies.
    public void VerifierVies(int nombre)
    {
        if (nombre <= 0)
            TerminerPartie("Défaite", "Tu as perdu ta dernière vie.");
    }

    private void TerminerPartie(string titre, string raison)
    {
        // Seule la première condition atteinte détermine le résultat.
        if (EstTerminee) return;
        EstTerminee = true;

        // La physique, les animations et les pièges s'arrêtent.
        // L'interface conserve ses propres contrôles pour le bouton Rejouer.
        controles.DeactivateInput();
        musique.Pause();
        Time.timeScale = 0f;
        affichage.AfficherFin(titre, raison, nombrePieces);
    }

    // Appelée par le bouton Rejouer du panneau de fin.
    public void Rejouer()
    {
        if (EstTerminee)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        // Le temps est global dans Unity. La scène suivante doit pouvoir démarrer.
        if (EstTerminee)
            Time.timeScale = 1f;
    }
}

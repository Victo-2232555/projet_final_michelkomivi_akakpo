using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Gère le départ, le chronomètre et les trois conditions de fin de partie.
/// </summary>

public class GestionPartie : MonoBehaviour
{
    /// <summary>
    /// Nombre de pièces que le joueur doit posséder en même temps pour gagner.
    /// </summary>
    public const int ObjectifPieces = 6;

    [SerializeField, Min(1f), Tooltip("Durée totale de la partie en secondes (minimum 1 seconde).")]
    private float duree = 120f;

    [SerializeField, Tooltip("Composant gérant les entrées clavier/souris du joueur.")]
    private PlayerInput controles;

    [SerializeField, Tooltip("Source audio diffusant la musique de fond pendant la partie.")]
    private AudioSource musique;

    [SerializeField, Tooltip("Référence au script gérant l'affichage de l'interface du parcours (HUD, écrans de début/fin).")]
    private AffichageParcours affichage;


    private bool partieDemarree;
    private int nombrePieces;

    /// <summary>
    /// Temps de jeu restant, en secondes, également utilisé pour régler la vitesse des blocs.
    /// </summary>
    public float TempsRestant { get; private set; }

    /// <summary>
    /// Indique si une condition de victoire ou de défaite a déjà mis fin à la partie.
    /// </summary>
    public bool EstTerminee { get; private set; }

    /// <summary>
    /// Suspend le jeu et affiche le menu avec la durée initiale de la partie.
    /// </summary>
    private void Awake()
    {
        Time.timeScale = 0f;
        affichage.AfficherDemarrage(true);
        TempsRestant = duree;
        affichage.AfficherTemps(Mathf.CeilToInt(TempsRestant));
    }

    /// <summary>
    /// Désactive les commandes du personnage une fois le composant Player Input initialisé.
    /// </summary>
    private void Start()
    {
        // L’interface reste utilisable pour consulter l’aide et démarrer la partie.
        controles.DeactivateInput();
    }

    /// <summary>
    /// Répond au bouton Démarrer en activant les commandes, la musique et le décompte.
    /// </summary>
    public void Demarrer()
    {
        if (partieDemarree) return;

        partieDemarree = true;
        affichage.AfficherDemarrage(false);
        controles.ActivateInput();
        musique.Play();
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Décompte le temps de jeu et déclenche la défaite quand il atteint zéro.
    /// </summary>
    private void Update()
    {
        if (!partieDemarree || EstTerminee) return;

        // L’arrondi supérieur évite d’afficher zéro pendant la dernière fraction de seconde.
        int secondesAvant = Mathf.CeilToInt(TempsRestant);
        TempsRestant = Mathf.Max(0f, TempsRestant - Time.deltaTime);
        int secondes = Mathf.CeilToInt(TempsRestant);

        // Évite de réécrire le même texte à chaque image.
        if (secondes != secondesAvant)
            affichage.AfficherTemps(secondes);

        if (TempsRestant <= 0f)
            TerminerPartie("Défaite", "Le temps est écoulé.");
    }

    /// <summary>
    /// Actualise le score et vérifie la victoire à chaque appel de l’événement piecesModifiees.
    /// </summary>
    /// <param name="nombre">Nombre de pièces actuellement détenues par le joueur.</param>
    public void VerifierPieces(int nombre)
    {
        nombrePieces = nombre;
        if (nombrePieces >= ObjectifPieces)
            TerminerPartie("Victoire !", "Tu as ramassé les six pièces.");
    }

    /// <summary>
    /// Vérifie si le joueur a épuisé ses vies à chaque appel de l’événement viesModifiees.
    /// </summary>
    /// <param name="nombre">Nombre de vies que le joueur possède encore.</param>
    public void VerifierVies(int nombre)
    {
        if (nombre <= 0)
            TerminerPartie("Défaite", "Tu as perdu ta dernière vie.");
    }

    /// <summary>
    /// Arrête le jeu et affiche le résultat de la première condition de fin atteinte.
    /// </summary>
    /// <param name="titre">Titre du panneau de victoire ou de défaite.</param>
    /// <param name="raison">Explication du résultat à présenter au joueur.</param>
    private void TerminerPartie(string titre, string raison)
    {
        if (!partieDemarree || EstTerminee) return;
        EstTerminee = true;

        // Les boutons ont leurs propres commandes. Rejouer reste accessible à l’arrêt.
        controles.DeactivateInput();
        musique.Pause();
        Time.timeScale = 0f;
        affichage.AfficherFin(titre, raison, nombrePieces);
    }

    /// <summary>
    /// Recharge la scène depuis le bouton Rejouer pour retrouver le menu et les compteurs initiaux.
    /// </summary>
    public void Rejouer()
    {
        if (EstTerminee)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Rétablit le passage du temps si le joueur quitte la scène depuis le menu ou le bilan.
    /// </summary>
    private void OnDestroy()
    {
        if (!partieDemarree || EstTerminee)
            Time.timeScale = 1f;
    }
}

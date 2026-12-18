using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Tient le compte des pièces du joueur et gère leur réapparition après un choc.
/// Notes de cours d'Alexandre Ouellet.
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/evenements/
/// </summary>

public class CompteurPieces : MonoBehaviour
{
    [SerializeField, Tooltip("Nombre actuel de pièces possédées par le joueur.")]
    private int nombrePieces = 0;

    [SerializeField, Tooltip("Transform de l'objet suivi par la caméra.")]
    private Transform cibleCamera;

    [SerializeField, Tooltip("Temps d'invulnérabilité (en secondes) entre deux pertes de pièces.")]
    private float delaiEntrePertes = 1f;

    [SerializeField, Tooltip("Source audio jouée lors de la collecte d'une pièce.")]
    private AudioSource sonRamassage;

    // Clip audio d'origine utilisé pour réinitialiser le son de ramassage
    private AudioClip clipRamassageParDefaut;

    // Hauteur sonore (pitch) d'origine sauvegardée pour la réinitialisation
    private float tonaliteRamassageParDefaut;

    // L’ordre de la liste détermine quelle pièce réapparaît après un choc.
    private List<GameObject> piecesRamassees = new List<GameObject>();

    // Référence au composant physique du joueur
    private Rigidbody joueur;

    // Position initiale du joueur au lancement (pour la réapparition)
    private Vector3 positionDepart;

    // Rotation initiale du joueur au lancement
    private Quaternion rotationDepart;

    // Position initiale de la cible de la caméra
    private Vector3 positionCameraDepart;

    // Temps (Time.time) à partir duquel le joueur peut de nouveau perdre des pièces
    private float prochainePerteAutorisee;


    // Le même total sert à mettre à jour l’affichage et à vérifier la victoire.
    [SerializeField]
    private UnityEvent<int> piecesModifiees = new UnityEvent<int>();

    /// <summary>
    /// Transmet le total initial à l’interface et au gestionnaire de partie.
    /// </summary>
    private void Start()
    {
        piecesModifiees.Invoke(nombrePieces);
    }

    /// <summary>
    /// Initialise le compteur à zéro et mémorise les positions et les réglages sonores de départ.
    /// </summary>
    private void Awake()
    {
        joueur = GetComponent<Rigidbody>();

        positionDepart = joueur.position;
        rotationDepart = joueur.rotation;
        positionCameraDepart = cibleCamera.position;

        nombrePieces = 0;

        if (sonRamassage != null)
        {
            clipRamassageParDefaut = sonRamassage.clip;
            tonaliteRamassageParDefaut = sonRamassage.pitch;
        }
    }

    /// <summary>
    /// Enregistre la pièce, transmet le nouveau total et joue le son de ramassage.
    /// </summary>
    /// <param name="piece">Objet à masquer jusqu’à une éventuelle perte.</param>
    /// <param name="profilSon">Clip et tonalité de la pièce. Sans profil, les réglages de départ sont utilisés.</param>
    public void AjouterPiece(GameObject piece, SonRamassage profilSon = null)
    {
        if (Time.timeScale == 0f || piecesRamassees.Contains(piece)) return;

        piecesRamassees.Add(piece);
        nombrePieces = piecesRamassees.Count;
        piecesModifiees.Invoke(nombrePieces);

        // La pièce reste dans la scène pour pouvoir réapparaître à sa place.
        piece.SetActive(false);

        if (sonRamassage != null)
        {
            // Une pièce sans profil retrouve les réglages d’origine, même après la pièce du coffre.
            sonRamassage.clip = profilSon != null && profilSon.Clip != null
                ? profilSon.Clip
                : clipRamassageParDefaut;
            sonRamassage.pitch = profilSon != null ? profilSon.Tonalite : tonaliteRamassageParDefaut;
            sonRamassage.Play();
        }
    }

    /// <summary>
    /// Fait réapparaître la dernière pièce ramassée après un choc avec un bloc.
    /// Le joueur revient au départ si son compteur est vide après le choc.
    /// </summary>
    public void PerdrePiece()
    {
        if (Time.timeScale == 0f || Time.time < prochainePerteAutorisee) return;

        // Deux chocs rapprochés ne doivent pas retirer plusieurs pièces.
        prochainePerteAutorisee = Time.time + delaiEntrePertes;

        if (piecesRamassees.Count > 0)
        {
            int index = piecesRamassees.Count - 1;
            GameObject piecePerdue = piecesRamassees[index];

            piecesRamassees.RemoveAt(index);

            piecePerdue.SetActive(true);
        }

        nombrePieces = piecesRamassees.Count;
        piecesModifiees.Invoke(nombrePieces);

        if (nombrePieces == 0)
        {
            RevenirAuDepart();
        }
    }

    /// <summary>
    /// Rétablit la position et l’orientation du joueur ainsi que la position de la cible de caméra.
    /// Le joueur conserve les pièces qu’il possède encore.
    /// </summary>
    public void RevenirAuDepart()
    {
        // Annule l’élan de la chute avant de replacer le joueur.
        joueur.linearVelocity = Vector3.zero;
        joueur.angularVelocity = Vector3.zero;

        joueur.position = positionDepart;
        joueur.rotation = rotationDepart;

        cibleCamera.position = positionCameraDepart;
    }
}

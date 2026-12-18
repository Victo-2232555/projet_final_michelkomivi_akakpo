using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CompteurPieces : MonoBehaviour
{
    [SerializeField]
    private int nombrePieces = 0;

    [SerializeField]
    private Transform cibleCamera;

    [SerializeField]
    private float delaiEntrePertes = 1f;

    [SerializeField]
    private AudioSource sonRamassage;

    private AudioClip clipRamassageParDefaut;
    private float tonaliteRamassageParDefaut;

    // Mémorise les pièces possédées, dans leur ordre de ramassage.
    private List<GameObject> piecesRamassees = new List<GameObject>();

    private Rigidbody joueur;
    private Vector3 positionDepart;
    private Quaternion rotationDepart;
    private Vector3 positionCameraDepart;
    private float prochainePerteAutorisee;


    [SerializeField]
    private UnityEvent<int> piecesModifiees = new UnityEvent<int>();

    private void Start()
    {
        piecesModifiees.Invoke(nombrePieces);
    }

    private void Awake()
    {
        joueur = GetComponent<Rigidbody>();

        // Mémorise les positions au démarrage du jeu.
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

    public void AjouterPiece(GameObject piece, SonRamassage profilSon = null)
    {
        // Empêche de compter deux fois la même pièce.
        if (Time.timeScale == 0f || piecesRamassees.Contains(piece)) return;

        piecesRamassees.Add(piece);
        nombrePieces = piecesRamassees.Count;
        piecesModifiees.Invoke(nombrePieces);

        // Cache la pièce tout en permettant sa réapparition.
        piece.SetActive(false);

        if (sonRamassage != null)
        {
            // Le profil de la pièce fournit le clip et la tonalité du ramassage.
            sonRamassage.clip = profilSon != null && profilSon.Clip != null
                ? profilSon.Clip
                : clipRamassageParDefaut;
            sonRamassage.pitch = profilSon != null ? profilSon.Tonalite : tonaliteRamassageParDefaut;
            sonRamassage.Play();
        }

        Debug.Log("Pièces ramassées : " + nombrePieces + " / " + GestionPartie.ObjectifPieces);
    }

    public void PerdrePiece()
    {
        // Évite plusieurs pertes presque simultanées.
        if (Time.timeScale == 0f || Time.time < prochainePerteAutorisee) return;

        prochainePerteAutorisee = Time.time + delaiEntrePertes;

        if (piecesRamassees.Count > 0)
        {
            // Retrouve et retire la dernière pièce ramassée.
            int index = piecesRamassees.Count - 1;
            GameObject piecePerdue = piecesRamassees[index];

            piecesRamassees.RemoveAt(index);

            // La pièce redevient disponible sur le parcours.
            piecePerdue.SetActive(true);
        }

        nombrePieces = piecesRamassees.Count;
        piecesModifiees.Invoke(nombrePieces);
        Debug.Log("Pièces restantes : " + nombrePieces + " / " + GestionPartie.ObjectifPieces);

        if (nombrePieces == 0)
        {
            RevenirAuDepart();
            Debug.Log("Aucune pièce : retour au départ.");
        }


    }

    public void RevenirAuDepart()
    {
        // Annule le mouvement avant de replacer le joueur.
        joueur.linearVelocity = Vector3.zero;
        joueur.angularVelocity = Vector3.zero;

        joueur.position = positionDepart;
        joueur.rotation = rotationDepart;

        cibleCamera.position = positionCameraDepart;
    }
}
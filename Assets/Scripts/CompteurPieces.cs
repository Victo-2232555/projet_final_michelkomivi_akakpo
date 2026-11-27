using System.Collections.Generic;
using UnityEngine;

public class CompteurPieces : MonoBehaviour
{
    [SerializeField]
    private int nombrePieces = 0;

    [SerializeField]
    private Transform cibleCamera;

    [SerializeField]
    private float delaiEntrePertes = 1f;

    // Mémorise les pièces possédées, dans leur ordre de ramassage.
    private List<GameObject> piecesRamassees = new List<GameObject>();

    private Rigidbody joueur;
    private Vector3 positionDepart;
    private Quaternion rotationDepart;
    private Vector3 positionCameraDepart;
    private float prochainePerteAutorisee;

    private void Awake()
    {
        joueur = GetComponent<Rigidbody>();

        // Mémorise les positions au démarrage du jeu.
        positionDepart = joueur.position;
        rotationDepart = joueur.rotation;
        positionCameraDepart = cibleCamera.position;

        nombrePieces = 0;
    }

    public void AjouterPiece(GameObject piece)
    {
        // Empêche de compter deux fois la même pièce.
        if (piecesRamassees.Contains(piece)) return;

        piecesRamassees.Add(piece);
        nombrePieces = piecesRamassees.Count;

        // Cache la pièce tout en permettant sa réapparition.
        piece.SetActive(false);

        Debug.Log("Pièces ramassées : " + nombrePieces + " / 6");
    }

    public void PerdrePiece()
    {
        // Évite plusieurs pertes presque simultanées.
        if (Time.time < prochainePerteAutorisee) return;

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
        Debug.Log("Pièces restantes : " + nombrePieces + " / 6");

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
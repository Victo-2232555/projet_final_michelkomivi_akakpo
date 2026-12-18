using UnityEngine;

/// <summary>
/// Associe une pièce du parcours à son profil sonore de ramassage.
/// </summary>

public class Piece : MonoBehaviour
{
    [SerializeField] private SonRamassage profilSon;

    /// <summary>
    /// Demande au compteur d’ajouter cette pièce quand le joueur la touche.
    /// </summary>
    /// <param name="autre">Collider entré dans la zone de ramassage.</param>
    private void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            CompteurPieces compteur = autre.GetComponent<CompteurPieces>();
            compteur.AjouterPiece(gameObject, profilSon);
        }
    }
}

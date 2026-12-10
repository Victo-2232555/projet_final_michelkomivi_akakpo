using UnityEngine;

public class Piece : MonoBehaviour
{
    [SerializeField] private SonRamassage profilSon;

    private void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            CompteurPieces compteur = autre.GetComponent<CompteurPieces>();
            compteur.AjouterPiece(gameObject, profilSon);
        }
    }
}
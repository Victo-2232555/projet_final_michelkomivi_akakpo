using UnityEngine;

public class BlocDangereux : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // Retire une pièce lorsque le bloc heurte le joueur.
        if (collision.gameObject.CompareTag("Player"))
        {
            CompteurPieces compteur =
                collision.gameObject.GetComponent<CompteurPieces>();

            compteur.PerdrePiece();
        }
    }
}
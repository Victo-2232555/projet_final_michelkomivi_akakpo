using UnityEngine;

/// <summary>
/// Signale au compteur du joueur les chocs avec un bloc mobile.
/// </summary>
/// <remarks>
/// Notes de cours d'Alexandre Ouellet.
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/collisions/
/// </remarks>
public class BlocDangereux : MonoBehaviour
{
    /// <summary>
    /// Demande le retrait d’une pièce au début du contact avec le joueur.
    /// </summary>
    /// <param name="collision">Contact entre le bloc mobile et l’objet heurté.</param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CompteurPieces compteur =
                collision.gameObject.GetComponent<CompteurPieces>();

            compteur.PerdrePiece();
        }
    }
}

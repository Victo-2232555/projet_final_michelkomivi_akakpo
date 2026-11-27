using UnityEngine;

public class GestionVies : MonoBehaviour
{
    [SerializeField]
    private int nombreVies = 3;

    private CompteurPieces compteur;

    private void Awake()
    {
        compteur = GetComponent<CompteurPieces>();
    }

    public void PerdreVie()
    {
        // Empêche de descendre sous zéro.
        if (nombreVies <= 0) return;

        nombreVies--;
        Debug.Log("Vies restantes : " + nombreVies);

        if (nombreVies > 0)
        {
            // Réutilise le retour au départ sans modifier les pièces.
            compteur.RevenirAuDepart();
        }
        else
        {
            Debug.Log("Partie terminée.");

            // Désactive le joueur et ses contrôles.
            gameObject.SetActive(false);
        }
    }
}
using UnityEngine;
using UnityEngine.Events;

public class GestionVies : MonoBehaviour
{
    [SerializeField]
    private int nombreVies = 3;

    private CompteurPieces compteur;

    [SerializeField]
    private UnityEvent<int> viesModifiees = new UnityEvent<int>();

    private void Start()
    {
        viesModifiees.Invoke(nombreVies);
    }

    private void Awake()
    {
        compteur = GetComponent<CompteurPieces>();
    }

    public void PerdreVie()
    {
        // Empêche de descendre sous zéro.
        if (nombreVies <= 0) return;

        nombreVies--;
        viesModifiees.Invoke(nombreVies);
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
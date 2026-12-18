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
        // Ignore une collision reçue au même instant que la fin de partie.
        if (Time.timeScale == 0f || nombreVies <= 0) return;

        nombreVies--;
        viesModifiees.Invoke(nombreVies);
        Debug.Log("Vies restantes : " + nombreVies);

        if (nombreVies > 0)
        {
            // Réutilise le retour au départ sans modifier les pièces.
            compteur.RevenirAuDepart();
        }
    }
}

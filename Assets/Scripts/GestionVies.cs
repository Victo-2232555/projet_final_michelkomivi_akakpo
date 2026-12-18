using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Compte les vies du joueur et le ramène au départ s’il survit à une chute.
/// </summary>

public class GestionVies : MonoBehaviour
{
    [SerializeField]
    private int nombreVies = 3;

    private CompteurPieces compteur;

    // Le même événement met à jour l’affichage et permet de vérifier la défaite.
    [SerializeField]
    private UnityEvent<int> viesModifiees = new UnityEvent<int>();

    /// <summary>
    /// Transmet le nombre initial de vies à l’interface et au gestionnaire de partie.
    /// </summary>
    private void Start()
    {
        viesModifiees.Invoke(nombreVies);
    }

    /// <summary>
    /// Repère le composant CompteurPieces qui gère le retour au départ.
    /// </summary>
    private void Awake()
    {
        compteur = GetComponent<CompteurPieces>();
    }

    /// <summary>
    /// Retire une vie et avertit les abonnés du nouveau total.
    /// Le joueur revient au départ s’il lui reste au moins une vie.
    /// </summary>
    public void PerdreVie()
    {
        if (Time.timeScale == 0f || nombreVies <= 0) return;

        nombreVies--;
        viesModifiees.Invoke(nombreVies);

        if (nombreVies > 0)
        {
            // Une chute coûte une vie. Les pièces restent acquises.
            compteur.RevenirAuDepart();
        }
    }
}

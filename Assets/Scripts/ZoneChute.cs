using UnityEngine;

/// <summary>
/// Détecte le joueur lorsqu’il tombe sous le parcours.
/// </summary>

public class ZoneChute : MonoBehaviour
{
    /// <summary>
    /// Demande le retrait d’une vie quand le joueur atteint la zone de chute.
    /// </summary>
    /// <param name="autre">Collider entré dans la zone située sous les plateformes.</param>
    private void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            GestionVies vies = autre.GetComponent<GestionVies>();
            vies.PerdreVie();
        }
    }
}

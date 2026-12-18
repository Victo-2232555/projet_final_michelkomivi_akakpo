using System.Collections;
using UnityEngine;

/// <summary>
/// Fait céder la dalle rayée si le joueur y reste jusqu’à la fin du décompte.
/// </summary>

public class ZoneDanger : MonoBehaviour
{
    [Tooltip("Référence à l'objet de la plateforme qui va s'effondrer.")]
    [SerializeField]
    private GameObject plateformeFragile;

    // Temps d'attente en secondes avant que la plateforme ne tombe après le contact
    [SerializeField, HideInInspector]
    private float dureeAvantChute = 3f;

    // Temps en secondes avant que la plateforme ne réapparaisse après sa chute
    [SerializeField, HideInInspector]
    private float dureeDisparition = 5f;

    // Composant gérant l'affichage visuel de la zone
    private MeshRenderer visuelZone;

    // Composant détectant l'entrée du joueur sur la plateforme
    private BoxCollider detectionZone;


    // Conserve le décompte en cours pour l’annuler si le joueur sort à temps.
    private Coroutine decompte;

    private bool effondree;

    /// <summary>
    /// Prépare la détection sur la dalle rayée et charge les durées du profil ZoneDanger.
    /// </summary>
    private void Awake()
    {
        visuelZone = GetComponent<MeshRenderer>();
        detectionZone = GetComponent<BoxCollider>();

        DureesPiege profil = Resources.Load<DureesPiege>("Pieges/ZoneDanger");

        // Si le profil est absent, les durées enregistrées dans la scène restent valides.
        if (profil != null)
        {
            dureeAvantChute = profil.DelaiAvantEffet;
            dureeDisparition = profil.DureeEffet;
        }
    }

    /// <summary>
    /// Lance le décompte au premier contact du joueur avec la dalle encore en place.
    /// </summary>
    /// <param name="autre">Collider entré dans la zone de danger.</param>
    private void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player")
            && !effondree
            && decompte == null)
        {
            decompte = StartCoroutine(EffondrerPlateforme());
        }
    }

    /// <summary>
    /// Annule le décompte si le joueur quitte la dalle avant son effondrement.
    /// </summary>
    /// <param name="autre">Collider sorti de la zone de danger.</param>
    private void OnTriggerExit(Collider autre)
    {
        if (autre.CompareTag("Player")
            && !effondree
            && decompte != null)
        {
            StopCoroutine(decompte);
            decompte = null;
        }
    }

    /// <summary>
    /// Retire le sol après une présence continue du joueur, puis rétablit la dalle et sa détection.
    /// </summary>
    /// <returns>Les deux temps d’attente avant l’effondrement et avant le retour du sol.</returns>
    private IEnumerator EffondrerPlateforme()
    {
        yield return new WaitForSeconds(dureeAvantChute);

        // La désactivation du détecteur ne doit pas annuler la suite de la coroutine.
        effondree = true;

        visuelZone.enabled = false;
        detectionZone.enabled = false;
        plateformeFragile.SetActive(false);

        yield return new WaitForSeconds(dureeDisparition);

        plateformeFragile.SetActive(true);
        visuelZone.enabled = true;

        effondree = false;
        // La prochaine entrée du joueur pourra déclencher un nouveau décompte.
        decompte = null;
        detectionZone.enabled = true;
    }
}

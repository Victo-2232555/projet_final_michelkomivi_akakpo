using System.Collections;
using UnityEngine;

public class ZoneDanger : MonoBehaviour
{
    [SerializeField]
    private GameObject plateformeFragile;

    [SerializeField]
    private float dureeAvantChute = 3f;

    [SerializeField]
    private float dureeDisparition = 5f;

    private MeshRenderer visuelZone;
    private BoxCollider detectionZone;

    // Garde la référence du décompte pour pouvoir l'annuler.
    private Coroutine decompte;

    private bool effondree;

    private void Awake()
    {
        visuelZone = GetComponent<MeshRenderer>();
        detectionZone = GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider autre)
    {
        // Lance un seul décompte lorsque le joueur entre.
        if (autre.CompareTag("Player")
            && !effondree
            && decompte == null)
        {
            decompte = StartCoroutine(EffondrerPlateforme());
        }
    }

    private void OnTriggerExit(Collider autre)
    {
        // Sortir avant l'effondrement annule le décompte.
        if (autre.CompareTag("Player")
            && !effondree
            && decompte != null)
        {
            StopCoroutine(decompte);
            decompte = null;
        }
    }

    private IEnumerator EffondrerPlateforme()
    {
        // Attend trois secondes de présence continue.
        yield return new WaitForSeconds(dureeAvantChute);

        effondree = true;

        // Cache la zone et retire le sol sous le joueur.
        visuelZone.enabled = false;
        detectionZone.enabled = false;
        plateformeFragile.SetActive(false);

        // Laisse le trou ouvert pendant cinq secondes.
        yield return new WaitForSeconds(dureeDisparition);

        // Remet la plateforme et prépare une nouvelle tentative.
        plateformeFragile.SetActive(true);
        visuelZone.enabled = true;

        effondree = false;
        decompte = null;
        detectionZone.enabled = true;
    }
}
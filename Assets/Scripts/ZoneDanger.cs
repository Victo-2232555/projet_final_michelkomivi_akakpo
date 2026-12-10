using System.Collections;
using UnityEngine;

public class ZoneDanger : MonoBehaviour
{
    [SerializeField]
    private GameObject plateformeFragile;

    [SerializeField, HideInInspector]
    private float dureeAvantChute = 3f;

    [SerializeField, HideInInspector]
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

        DureesPiege profil = Resources.Load<DureesPiege>("Pieges/ZoneDanger");
        if (profil == null)
        {
            Debug.LogWarning("Profil Pieges/ZoneDanger introuvable. Utilisation des durées de la scène.", this);
        }
        else
        {
            dureeAvantChute = profil.DelaiAvantEffet;
            dureeDisparition = profil.DureeEffet;
        }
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
        // Attend le délai de présence continue défini par le profil.
        yield return new WaitForSeconds(dureeAvantChute);

        effondree = true;

        // Cache la zone et retire le sol sous le joueur.
        visuelZone.enabled = false;
        detectionZone.enabled = false;
        plateformeFragile.SetActive(false);

        // Laisse le trou ouvert pendant la durée définie par le profil.
        yield return new WaitForSeconds(dureeDisparition);

        // Remet la plateforme et prépare une nouvelle tentative.
        plateformeFragile.SetActive(true);
        visuelZone.enabled = true;

        effondree = false;
        decompte = null;
        detectionZone.enabled = true;
    }
}
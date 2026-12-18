using System.Collections;
using UnityEngine;

/// <summary>
/// Alterne les périodes de repos et de tir des lasers sous l’anneau.
/// Un joueur touché revient devant l’anneau avec ses vies et ses pièces.
/// </summary>

public class PiegeLasers : MonoBehaviour
{
    // Les trois barres rouges partagent la même zone de détection.
    [SerializeField]
    private GameObject visuelLasers;

    // Temps d'attente en secondes pendant lequel le piège ou l'élément reste inactif
    [SerializeField, HideInInspector]
    private float dureeRepos = 5f;

    // Temps en secondes pendant lequel le piège ou l'élément reste actif
    [SerializeField, HideInInspector]
    private float dureeActive = 2f;


    private BoxCollider zoneLaser;

    // Le point de reprise fixe la position et l’orientation du joueur devant l’anneau.
    [SerializeField]
    private Transform pointReprise;

    [SerializeField]
    private Transform cibleCamera;

    /// <summary>
    /// Prépare la zone de détection, lit les durées du profil Laser et lance le cycle des tirs.
    /// </summary>
    private void Start()
    {
        zoneLaser = GetComponent<BoxCollider>();

        DureesPiege profil = Resources.Load<DureesPiege>("Pieges/Laser");

        // En l’absence de profil, le piège conserve les durées enregistrées dans la scène.
        if (profil != null)
        {
            dureeRepos = profil.DelaiAvantEffet;
            dureeActive = profil.DureeEffet;
        }

        StartCoroutine(CycleLasers());
    }

    /// <summary>
    /// Synchronise les barres rouges et la détection du joueur pendant chaque tir.
    /// </summary>
    /// <returns>Une suite d’attentes qui alternent entre la période de repos et le tir.</returns>
    private IEnumerator CycleLasers()
    {
        while (true)
        {
            visuelLasers.SetActive(false);
            zoneLaser.enabled = false;

            yield return new WaitForSeconds(dureeRepos);

            visuelLasers.SetActive(true);
            zoneLaser.enabled = true;

            yield return new WaitForSeconds(dureeActive);
        }
    }

    /// <summary>
    /// Replace le joueur devant l’anneau lorsqu’il traverse un rayon actif.
    /// </summary>
    /// <param name="autre">Collider entré dans la zone couverte par les lasers.</param>
    private void OnTriggerEnter(Collider autre)
    {
        if (Time.timeScale > 0f && zoneLaser.enabled && autre.CompareTag("Player"))
        {
            Rigidbody joueur = autre.GetComponent<Rigidbody>();

            Vector3 decalage = pointReprise.position - joueur.position;

            // La cible suit le décalage horizontal du joueur tout en conservant sa hauteur.
            decalage.y = 0f;

            // Annule l’élan du joueur pour éviter qu’il reparte aussitôt dans les lasers.
            joueur.linearVelocity = Vector3.zero;
            joueur.angularVelocity = Vector3.zero;

            joueur.position = pointReprise.position;
            joueur.rotation = pointReprise.rotation;

            cibleCamera.position += decalage;
        }
    }
}

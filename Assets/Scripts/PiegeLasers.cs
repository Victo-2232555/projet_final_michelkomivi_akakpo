using System.Collections;
using UnityEngine;

public class PiegeLasers : MonoBehaviour
{
    // Objet qui contient les trois barres rouges.
    [SerializeField]
    private GameObject visuelLasers;

    [SerializeField, HideInInspector]
    private float dureeRepos = 5f;

    [SerializeField, HideInInspector]
    private float dureeActive = 2f;

    // Zone qui détectera le joueur lorsque les lasers sont actifs.
    private BoxCollider zoneLaser;

    // Position et orientation du joueur après avoir touché les lasers.
    [SerializeField]
    private Transform pointReprise;

    // Cible utilisée par la caméra.
    [SerializeField]
    private Transform cibleCamera;

    private void Start()
    {
        zoneLaser = GetComponent<BoxCollider>();

        DureesPiege profil = Resources.Load<DureesPiege>("Pieges/Laser");
        if (profil == null)
        {
            Debug.LogWarning("Profil Pieges/Laser introuvable. Utilisation des durées de la scène.", this);
        }
        else
        {
            dureeRepos = profil.DelaiAvantEffet;
            dureeActive = profil.DureeEffet;
        }

        // Lance la coroutine qui répète le cycle du piège.
        StartCoroutine(CycleLasers());
    }

    private IEnumerator CycleLasers()
    {
        while (true)
        {
            // Pendant le repos, les barres et la détection sont désactivées.
            visuelLasers.SetActive(false);
            zoneLaser.enabled = false;

            // Attend la fin du repos défini par le profil.
            yield return new WaitForSeconds(dureeRepos);

            // Rend les lasers visibles et active leur détection.
            visuelLasers.SetActive(true);
            zoneLaser.enabled = true;

            // Garde les lasers actifs pendant la durée définie par le profil.
            yield return new WaitForSeconds(dureeActive);
        }
    }

    private void OnTriggerEnter(Collider autre)
    {
        // Réagit seulement au joueur lorsque la zone laser est active.
        if (Time.timeScale > 0f && zoneLaser.enabled && autre.CompareTag("Player"))
        {
            // Récupère le Rigidbody du joueur.
            Rigidbody joueur = autre.GetComponent<Rigidbody>();

            // Calcule le déplacement vers le point de reprise.
            Vector3 decalage = pointReprise.position - joueur.position;

            // La cible caméra conserve sa hauteur.
            decalage.y = 0f;

            // Annule la vitesse actuelle, notamment celle d'une chute.
            joueur.linearVelocity = Vector3.zero;
            joueur.angularVelocity = Vector3.zero;

            // Replace le joueur et l'oriente vers le passage.
            joueur.position = pointReprise.position;
            joueur.rotation = pointReprise.rotation;

            // Déplace aussi la cible caméra pour conserver le cadrage.
            cibleCamera.position += decalage;

            Debug.Log("Laser touché : retour devant l'anneau.");
        }
    }
}
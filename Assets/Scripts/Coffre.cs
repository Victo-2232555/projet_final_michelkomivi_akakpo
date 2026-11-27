using UnityEngine;
using UnityEngine.InputSystem;

public class Coffre : MonoBehaviour
{
    [SerializeField]
    private Transform couvercle;

    [SerializeField]
    private GameObject coin04;

    private bool joueurProche;
    private bool ouvert;

    private void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            joueurProche = true;
        }
    }

    private void OnTriggerExit(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            joueurProche = false;
        }
    }

    public void Ouvrir(InputAction.CallbackContext contexte)
    {
        if (contexte.performed && joueurProche && !ouvert)
        {
            // Empêche une deuxième ouverture.
            ouvert = true;

            // Soulève le couvercle autour de sa charnière.
            couvercle.localRotation = Quaternion.Euler(-100f, 0f, 0f);

            // Place la pièce à portée du joueur et la rend disponible.
            coin04.transform.localPosition = new Vector3(0f, 0.6f, -1.2f);
            coin04.SetActive(true);
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Permet au joueur d’ouvrir le coffre une seule fois pour accéder à la pièce qu’il contient.
/// Notes de cours d'Alexandre Ouellet.
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/collisions/
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/input-system/
/// </summary>
public class Coffre : MonoBehaviour
{
    [SerializeField, Tooltip("Référence au Transform du couvercle du coffre pour gérer sa rotation/ouverture.")]
    private Transform couvercle;

    [SerializeField, Tooltip("Référence à la pièce (ou récompense) contenue à l'intérieur.")]
    private GameObject coin04;

    // Indique si le joueur se trouve actuellement dans la zone d'interaction
    private bool joueurProche;

    // Indique si le coffre a déjà été ouvert
    private bool ouvert;

    /// <summary>
    /// Autorise l’ouverture quand le joueur entre dans la zone du coffre.
    /// </summary>
    /// <param name="autre">Collider qui vient d’entrer dans la zone d’ouverture.</param>
    private void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            joueurProche = true;
        }
    }

    /// <summary>
    /// Empêche le joueur d’ouvrir le coffre à distance après s’en être éloigné.
    /// </summary>
    /// <param name="autre">Collider qui vient de sortir de la zone d’ouverture.</param>
    private void OnTriggerExit(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            joueurProche = false;
        }
    }

    /// <summary>
    /// Soulève le couvercle et rend la pièce accessible si le joueur est près du coffre fermé.
    /// </summary>
    /// <param name="contexte">Phase de l’action OuvrirCoffre associée à la touche O.</param>
    public void Ouvrir(InputAction.CallbackContext contexte)
    {
        if (contexte.performed && joueurProche && !ouvert)
        {
            ouvert = true;

            couvercle.localRotation = Quaternion.Euler(-100f, 0f, 0f);

            // La pièce apparaît à portée du joueur. Il doit encore la toucher pour la ramasser.
            coin04.transform.localPosition = new Vector3(0f, 0.6f, -1.2f);
            coin04.SetActive(true);
        }
    }
}

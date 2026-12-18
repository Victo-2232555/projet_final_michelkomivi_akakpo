using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Déplace la cible de la caméra Cinemachine dans les limites du parcours.
/// La molette règle la distance de la caméra en conservant son angle.
/// Adaptation du contrôleur de caméra d'Alexandre Ouellet pour un parcours à angle fixe.
/// https://cours-alexandre-ouellet.github.io/jeux-3d/abc/gestion-camera/
/// </summary>
public class CibleCamera : MonoBehaviour
{
    [Header("Parametres de deplacement")]
    [SerializeField, Tooltip("Vitesse de déplacement en m/s")]
    private float vitesseDeplacement = 4f;

    [SerializeField, Tooltip("Pas du zoom à la molette")]
    private float vitesseZoom = 2f;

    [SerializeField, Tooltip("Distances minimale (X) et maximale (Y) autorisées pour le zoom.")]
    private Vector2 limitesZoom = new Vector2(5f, 75f);

    [Header("References aux objets de jeu")]
    [SerializeField, Tooltip("Composant gérant les entrées clavier/souris du joueur.")]
    private PlayerInput controles;

    [SerializeField, Tooltip("Zone délimitant l'espace dans lequel la caméra a le droit de se déplacer.")]
    private BoxCollider volumeCamera;

    [SerializeField, Tooltip("La caméra qui suit la cible")]
    private CinemachineCamera cameraGeree;


    // Vitesse de la cible sur les axes latéral et longitudinal du joueur.
    private Vector2 deplacement;

    /// <summary>
    /// Abonne la cible aux actions de déplacement et de zoom du joueur.
    /// </summary>
    private void Start()
    {
        InputAction actionDeplacement = controles.actions.FindAction("Player/DeplacerCamera", true);
        actionDeplacement.performed += CommencerDeplacement;
        actionDeplacement.canceled += TerminerDeplacement;

        InputAction actionZoom = controles.actions.FindAction("Player/ZoomerCamera", true);
        actionZoom.performed += ZoomerCamera;
    }

    /// <summary>
    /// Déplace la cible à chaque image tant que le joueur maintient une direction.
    /// </summary>
    private void Update()
    {
        DeplacerCamera();
    }

    /// <summary>
    /// Désabonne la cible pour que les entrées ne visent plus la caméra de la scène quittée.
    /// </summary>
    private void OnDestroy()
    {
        if (controles == null || controles.actions == null) return;

        InputAction actionDeplacement = controles.actions.FindAction("Player/DeplacerCamera");
        if (actionDeplacement != null)
        {
            actionDeplacement.performed -= CommencerDeplacement;
            actionDeplacement.canceled -= TerminerDeplacement;
        }

        InputAction actionZoom = controles.actions.FindAction("Player/ZoomerCamera");
        if (actionZoom != null)
            actionZoom.performed -= ZoomerCamera;
    }

    #region Déplacement
    /// <summary>
    /// Calcule la vitesse de la cible dans la direction demandée.
    /// </summary>
    /// <param name="contexte">Axes de l’action DeplacerCamera, lus avec les touches W, A, S, D ou les flèches.</param>
    private void CommencerDeplacement(InputAction.CallbackContext contexte)
    {
        deplacement = vitesseDeplacement * contexte.ReadValue<Vector2>().normalized;
    }

    /// <summary>
    /// Immobilise la cible quand le joueur relâche les touches de déplacement.
    /// </summary>
    /// <param name="contexte">Annulation de l’action DeplacerCamera.</param>
    private void TerminerDeplacement(InputAction.CallbackContext contexte)
    {
        deplacement = Vector2.zero;
    }

    /// <summary>
    /// Déplace la cible sur le plan horizontal si sa prochaine position reste dans le volume
    /// autorisé.
    /// </summary>
    private void DeplacerCamera()
    {
        if (deplacement.sqrMagnitude > 0f)
        {
            // La cible suit les axes du joueur, même après un demi-tour.
            Vector3 prochainDeplacement = controles.transform.right * deplacement.x + controles.transform.forward * deplacement.y;
            prochainDeplacement = Vector3.Scale(prochainDeplacement, new Vector3(1f, 0f, 1f));
            Vector3 prochainePosition = transform.position + prochainDeplacement * Time.deltaTime;

            if (volumeCamera.bounds.Contains(prochainePosition))
                transform.position = prochainePosition;
        }
    }

    /// <summary>
    /// Rapproche ou éloigne la caméra entre les deux limites de zoom.
    /// </summary>
    /// <param name="contexte">Valeur signée de l’action ZoomerCamera associée à la molette.</param>
    private void ZoomerCamera(InputAction.CallbackContext contexte)
    {
        // Un cran vers le haut rapproche la caméra. Un cran vers le bas l’éloigne.
        float molette = Mathf.Clamp(contexte.ReadValue<float>(), -1f, 1f);
        CinemachinePositionComposer positionComposer = cameraGeree.GetComponent<CinemachinePositionComposer>();
        Vector3 offsetCamera = positionComposer.TargetOffset;
        float distanceCamera = Mathf.Clamp(offsetCamera.magnitude + molette * vitesseZoom, limitesZoom.x, limitesZoom.y);

        // La direction du décalage reste la même pour garder l’angle de vue.
        positionComposer.TargetOffset = offsetCamera.normalized * distanceCamera;
    }
    #endregion
}

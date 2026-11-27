// Ce script est adaptation du code du cours de l'enseignant Alexandre Ouellet :

using UnityEngine;
using UnityEngine.InputSystem;

public class DeplacementJoueur : MonoBehaviour
{
    [SerializeField, Min(0f), Tooltip("Vitesse de déplacement du joueur en m/s")]
    private float vitesse = 4f;

    [SerializeField, Min(0f), Tooltip("Vitesse de rotation du joueur")] 
    private float vitesseRotation = 120f;

    [SerializeField]
    private float forceSaut = 6f;

    private bool sautDemande;
    private Collider colliderJoueur;

    // Couches physiques autorisées pour la détection du sol.
    [SerializeField]
    private LayerMask couchesSol;

    // Variables privées pour la gestion du déplacement
    /// <summary>
    /// Le deplacement actuel du joueur
    /// </summary>
    private Vector2 deplacement;

    // La rotation actuel du joueur
    private float rotation;

    // Référence au Rigidbody pour gérer le déplacement physique.
    private Rigidbody rigidbody;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        colliderJoueur = GetComponent<Collider>();
    }

    // Reliee a Player/Deplacer dans les Unity Events du Player Input.
    public void Deplacer(InputAction.CallbackContext contexte)
    {
        if (!isActiveAndEnabled) return;

        // performed actualise les axes quand une deuxieme touche change.
        if (contexte.started || contexte.performed)
        {
            deplacement = contexte.ReadValue<Vector2>();
        }

        if (contexte.canceled)
        {
            deplacement = Vector2.zero;
        }
    }

    // Reliee a Player/RotationJoueur dans les Unity Events du Player Input.
    public void Tourner(InputAction.CallbackContext contexte)
    {
        if (!isActiveAndEnabled) return;

        if (contexte.started || contexte.performed)
        {
            rotation = contexte.ReadValue<float>();
        }

        if (contexte.canceled)
        {
            rotation = 0f;
        }
    }


    /// <summary>
    /// Réinitialise toutes les valeurs de mouvement pour éviter que le joueur ne continue
    /// de bouger ou de tourner lors de sa réactivation.
    /// </summary>
    private void OnDisable()
    {
        deplacement = Vector2.zero;
        rotation = 0f;
        sautDemande = false;
    }


    /// <summary>
    /// Applique continuellement le déplacement et la rotation à partir des valeurs reçues.
    /// </summary>
    private void FixedUpdate()
    {
        Vector3 direction = transform.right * deplacement.x
                          + transform.forward * deplacement.y;

        // Vitesse souhaitée, identique en diagonale.
        Vector3 vitesseSouhaitee = direction.normalized * vitesse;

        // On ajuste seulement la vitesse horizontale mais la vitesse verticale reste gérée par la gravité.
        Vector3 vitesseActuelle = rigidbody.linearVelocity;
        Vector3 changementVitesse = new Vector3(
            vitesseSouhaitee.x - vitesseActuelle.x,
            0f,
            vitesseSouhaitee.z - vitesseActuelle.z
        );

        rigidbody.AddForce(changementVitesse, ForceMode.VelocityChange);

        // Rotation du joueur autour de l'axe Y.
        Quaternion changementRotation = Quaternion.Euler(
            0f,
            rotation * vitesseRotation * Time.fixedDeltaTime,
            0f
        );

        rigidbody.MoveRotation(rigidbody.rotation * changementRotation);

        if (sautDemande)
        {
            if (EstAuSol())
            {
                rigidbody.AddForce(
                    Vector3.up * forceSaut,
                    ForceMode.Impulse
                );
            }

            sautDemande = false;
        }
    }

    public void Sauter(InputAction.CallbackContext contexte)
    {
        if (contexte.performed && isActiveAndEnabled)
        {
            sautDemande = true;
        }
    }

    /// <summary>
    /// Vérifie si une surface autorisée est présente sous les pieds du joueur.
    /// </summary>
    private bool EstAuSol()
    {
        // Récupère la boîte qui englobe le collider du joueur en coordonnées du monde
        Bounds limites = colliderJoueur.bounds;

        // BoxCast demande les DEMI-dimensions de sa boîte.
        // "extents" contient déjà la moitié des dimensions du collider.
        Vector3 demiDimensions = new Vector3(
            limites.extents.x * 0.7f, // Demi-largeur réduite pour rester sous le joueur.
            0.05f,                   // Demi-hauteur : la boîte mesure donc 10 cm de haut.
            limites.extents.z * 0.7f  // Demi-profondeur réduite.
        );

        // Place le centre de la boîte au-dessus des pieds.
        Vector3 origine = new Vector3(
            limites.center.x,    // Centre horizontal du joueur sur X.
            limites.min.y + 0.1f, // Centre situé 10 cm au-dessus des pieds.
            limites.center.z     // Centre horizontal du joueur sur Z.
        );

        // Déplace virtuellement cette boîte vers le bas.
        return Physics.BoxCast(
            origine,                        // Centre de départ de la boîte.
            demiDimensions,                 // Moitié de sa taille sur chaque axe.
            Vector3.down,                   // Direction du balayage : vers le bas.
            Quaternion.identity,            // Boîte alignée avec les axes du monde.
            0.15f,                          // Distance parcourue : 15 cm.
            couchesSol,                     // Couches autorisées à être détectées.
            QueryTriggerInteraction.Ignore  // Ignore les triggers, comme les pièces.
        );
    }
}

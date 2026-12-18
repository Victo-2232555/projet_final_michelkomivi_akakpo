using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reçoit les commandes du joueur et les applique au Rigidbody pendant les mises à jour physiques.
/// Adaptation des exemples d'Alexandre Ouellet sur les actions du joueur et le BoxCast.
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/input-system/
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/raycast/#le-box-cast-le-capsule-cast-et-le-sphere-cast
/// </summary>

public class DeplacementJoueur : MonoBehaviour
{
    [SerializeField, Min(0f), Tooltip("Vitesse de déplacement du joueur en m/s")]
    private float vitesse = 4f;

    [SerializeField, Min(0f), Tooltip("Vitesse de rotation du joueur")]
    private float vitesseRotation = 120f;

    [SerializeField, Tooltip("Force appliquée vers le haut lors du saut.")]
    private float forceSaut = 6f;

    // Une pression sur Espace peut survenir entre deux mises à jour physiques.
    private bool sautDemande;

    // Composant de collision utilisé pour détecter le contact avec le sol
    private Collider colliderJoueur;

    // La couche Sol regroupe notamment les plateformes et les marches de l’escalier.
    [SerializeField, Tooltip("Couches physiques considérées comme un sol sur lequel le joueur peut sauter.")]
    private LayerMask couchesSol;

    // L’axe X correspond au déplacement latéral et l’axe Y à la marche avant ou arrière.
    private Vector2 deplacement;

    // Q donne une valeur négative et E une valeur positive autour de l’axe vertical.
    private float rotation;

    // Référence au composant physique gérant les mouvements et la gravité du joueur
    private Rigidbody rigidbody;


    /// <summary>
    /// Récupère le corps physique du joueur et le collider qui sert à situer ses pieds.
    /// </summary>
    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        colliderJoueur = GetComponent<Collider>();
    }

    /// <summary>
    /// Mémorise les deux axes de déplacement jusqu’au relâchement des touches.
    /// </summary>
    /// <param name="contexte">Phase et direction de l’action Deplacer transmise par Player Input.</param>
    public void Deplacer(InputAction.CallbackContext contexte)
    {
        if (!isActiveAndEnabled) return;

        // La phase performed actualise la direction quand une deuxième touche change d’état.
        if (contexte.started || contexte.performed)
        {
            deplacement = contexte.ReadValue<Vector2>();
        }

        if (contexte.canceled)
        {
            deplacement = Vector2.zero;
        }
    }

    /// <summary>
    /// Mémorise le sens de rotation et l’annule lorsque le joueur relâche la touche.
    /// </summary>
    /// <param name="contexte">Phase et valeur de l’action RotationJoueur associée aux touches Q et E.</param>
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
    /// Efface les commandes en attente pour éviter un mouvement à la réactivation du joueur.
    /// </summary>
    private void OnDisable()
    {
        deplacement = Vector2.zero;
        rotation = 0f;
        sautDemande = false;
    }

    /// <summary>
    /// Applique la marche et la rotation à chaque pas de physique.
    /// Une demande de saut produit une impulsion si les pieds touchent le sol.
    /// </summary>
    private void FixedUpdate()
    {
        Vector3 direction = transform.right * deplacement.x
                          + transform.forward * deplacement.y;

        // Normaliser la direction évite de marcher plus vite en diagonale.
        Vector3 vitesseSouhaitee = direction.normalized * vitesse;

        Vector3 vitesseActuelle = rigidbody.linearVelocity;

        // Une correction nulle sur Y préserve la vitesse du saut et de la chute.
        Vector3 changementVitesse = new Vector3(
            vitesseSouhaitee.x - vitesseActuelle.x,
            0f,
            vitesseSouhaitee.z - vitesseActuelle.z
        );

        rigidbody.AddForce(changementVitesse, ForceMode.VelocityChange);

        // La vitesse de rotation est exprimée en degrés par seconde.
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

            // Même en l’air, la demande est consommée pour éviter un saut automatique à
            // l’atterrissage.
            sautDemande = false;
        }
    }

    /// <summary>
    /// Retient la demande de saut jusqu’au prochain pas de physique.
    /// </summary>
    /// <param name="contexte">Phase de l’action Sauter déclenchée par la barre d’espace.</param>
    public void Sauter(InputAction.CallbackContext contexte)
    {
        if (contexte.performed && isActiveAndEnabled)
        {
            sautDemande = true;
        }
    }

    /// <summary>
    /// Projette une boîte vers le bas à partir des pieds du joueur.
    /// </summary>
    /// <returns>Vrai si la boîte rencontre un collider du sol qui n’est pas un déclencheur.</returns>
    private bool EstAuSol()
    {
        Bounds limites = colliderJoueur.bounds;

        // Les composantes de limites.extents représentent déjà les demi-dimensions du collider.
        // Réduire la largeur et la profondeur limite les détections au bord d’une marche.
        Vector3 demiDimensions = new Vector3(
            limites.extents.x * 0.7f,
            0.05f,
            limites.extents.z * 0.7f
        );

        // La boîte mesure 10 cm de haut et son centre se trouve 10 cm au-dessus des pieds.
        Vector3 centreBoite = new Vector3(
            limites.center.x,
            limites.min.y + 0.1f,
            limites.center.z
        );

        // Le balayage descend de 15 cm et ignore les zones de déclenchement des pièces.
        return Physics.BoxCast(
            center: centreBoite,
            halfExtents: demiDimensions,
            direction: Vector3.down,
            orientation: Quaternion.identity,
            maxDistance: 0.15f,
            layerMask: couchesSol.value,
            queryTriggerInteraction: QueryTriggerInteraction.Ignore
        );
    }
}

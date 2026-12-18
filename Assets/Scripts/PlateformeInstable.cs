using System.Collections;
using UnityEngine;

/// <summary>
/// Fait disparaître temporairement une plateforme bleue après un atterrissage.
/// </summary>
[RequireComponent(typeof(BoxCollider), typeof(MeshRenderer))]
public class PlateformeInstable : MonoBehaviour
{
    [SerializeField, Tooltip("Paramètres de temporisation du piège (délais d'activation, d'alerte ou de réinitialisation).")]
    private DureesPiege durees;

    [SerializeField, Tooltip("Matériau appliqué au piège pour avertir visuellement le joueur avant son déclenchement.")]
    private Material materiauAlerte;

    // Composant gérant le rendu visuel du piège
    private MeshRenderer visuel;

    // Composant de collision représentant la surface solide du piège
    private BoxCollider sol;

    // Matériau d'origine sauvegardé pour restaurer l'apparence normale du piège
    private Material materiauInitial;

    // Indique si le compte à rebours avant le déclenchement du piège est déjà actif
    private bool decompteEnCours;


    /// <summary>
    /// Repère le collider et le rendu de la plateforme, puis mémorise son matériau d’origine.
    /// </summary>
    private void Awake()
    {
        visuel = GetComponent<MeshRenderer>();
        sol = GetComponent<BoxCollider>();
        materiauInitial = visuel.sharedMaterial;
    }

    /// <summary>
    /// Lance un seul décompte quand le joueur atterrit sur le dessus de la plateforme.
    /// </summary>
    /// <param name="collision">Contact dont la normale permet de distinguer un atterrissage d’un choc latéral.</param>
    private void OnCollisionEnter(Collision collision)
    {
        if (decompteEnCours || !collision.gameObject.CompareTag("Player")) return;

        // Vue depuis la plateforme, la normale du contact pointe vers le bas lors d’un atterrissage.
        if (collision.GetContact(0).normal.y < -0.5f)
            StartCoroutine(EffondrerPlateforme());
    }

    /// <summary>
    /// Colore la plateforme à mi-parcours du décompte, la fait disparaître puis la rétablit.
    /// </summary>
    /// <returns>Les attentes successives avant l’alerte, la chute et le retour de la plateforme.</returns>
    private IEnumerator EffondrerPlateforme()
    {
        // Le décompte continue même si le joueur saute aussitôt sur la plateforme suivante.
        decompteEnCours = true;
        float demiDelai = durees.DelaiAvantEffet / 2f;
        yield return new WaitForSeconds(demiDelai);
        visuel.sharedMaterial = materiauAlerte;

        yield return new WaitForSeconds(demiDelai);

        // Le script reste actif pendant la disparition pour pouvoir rétablir le sol.
        sol.enabled = false;
        visuel.enabled = false;

        yield return new WaitForSeconds(durees.DureeEffet);
        visuel.sharedMaterial = materiauInitial;
        visuel.enabled = true;
        sol.enabled = true;
        decompteEnCours = false;
    }
}

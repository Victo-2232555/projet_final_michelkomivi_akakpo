using System.Collections;
using UnityEngine;

/// <summary>
/// Un atterrissage déclenche le compte à rebours de cette plateforme.
/// </summary>
/// <remarks>
/// Code généré avec ChatGPT (OpenAI), le 17 décembre 2026.
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/coroutines/
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/collisions/
/// </remarks>
[RequireComponent(typeof(BoxCollider), typeof(MeshRenderer))]
public class PlateformeInstable : MonoBehaviour
{
    [SerializeField] private DureesPiege durees;
    [SerializeField] private Material materiauAlerte;

    private MeshRenderer visuel;
    private BoxCollider sol;
    private Material materiauInitial;
    private bool decompteEnCours;

    private void Awake()
    {
        visuel = GetComponent<MeshRenderer>();
        sol = GetComponent<BoxCollider>();
        materiauInitial = visuel.sharedMaterial;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (decompteEnCours || !collision.gameObject.CompareTag("Player")) return;

        // Du côté de la plateforme, la normale pointe vers le bas
        // quand le joueur atterrit dessus. Un choc latéral ne compte pas.
        if (collision.GetContact(0).normal.y < -0.5f)
            StartCoroutine(EffondrerPlateforme());
    }

    private IEnumerator EffondrerPlateforme()
    {
        // Le décompte continue même si le joueur saute vers la dalle suivante.
        decompteEnCours = true;
        float demiDelai = durees.DelaiAvantEffet / 2f;
        yield return new WaitForSeconds(demiDelai);
        visuel.sharedMaterial = materiauAlerte;

        yield return new WaitForSeconds(demiDelai);
        // Le script reste actif pour pouvoir rétablir le sol après la chute.
        sol.enabled = false;
        visuel.enabled = false;

        yield return new WaitForSeconds(durees.DureeEffet);
        visuel.sharedMaterial = materiauInitial;
        visuel.enabled = true;
        sol.enabled = true;
        decompteEnCours = false;
    }
}

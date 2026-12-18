using UnityEngine;

/// <summary>
/// Adapte la vitesse des deux blocs au temps restant dans la partie.
/// </summary>
/// <remarks>
/// Structure adaptée du cours d'Alexandre Ouellet sur les machines à états.
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/
/// Adaptation réalisée avec ChatGPT (OpenAI), le 18 décembre 2026.
/// </remarks>
[RequireComponent(typeof(Animator))]
public class EtatsBlocs : MonoBehaviour
{
    [SerializeField] private GestionPartie partie;

    private const float SeuilNormal = 60f;
    private const float SeuilRapide = 30f;

    private Animator animateur;
    private EtatBloc etatPrecedent;
    private EtatBloc prochainEtat;

    private void Start()
    {
        animateur = GetComponent<Animator>();
        etatPrecedent = null;
        prochainEtat = new EtatLent();
    }

    private void Update()
    {
        if (partie.EstTerminee) return;

        // La première image de la partie compte aussi comme une entrée.
        if (etatPrecedent != prochainEtat)
            prochainEtat.OnEntrer(this);

        // L'état actif choisit celui qui sera exécuté à l'image suivante.
        etatPrecedent = prochainEtat;
        prochainEtat = etatPrecedent.OnExecuter(this);

        // On quitte l'état actif seulement si un autre état a été choisi.
        if (etatPrecedent != prochainEtat)
            etatPrecedent.OnSortir(this);
    }

    private abstract class EtatBloc
    {
        public virtual void OnEntrer(EtatsBlocs blocs)
        {
        }

        public virtual EtatBloc OnExecuter(EtatsBlocs blocs)
        {
            // Par défaut, on conserve le même état, notamment en mode rapide.
            return this;
        }

        public virtual void OnSortir(EtatsBlocs blocs)
        {
            // L'animation continue entre deux états, sans repartir du début.
        }
    }

    private class EtatLent : EtatBloc
    {
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 0.75f;
            Debug.Log("Blocs en mode Lent", blocs);
        }

        public override EtatBloc OnExecuter(EtatsBlocs blocs)
        {
            if (blocs.partie.TempsRestant <= SeuilNormal)
                return new EtatNormal();

            return this;
        }
    }

    private class EtatNormal : EtatBloc
    {
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 1f;
            Debug.Log("Blocs en mode Normal", blocs);
        }

        public override EtatBloc OnExecuter(EtatsBlocs blocs)
        {
            if (blocs.partie.TempsRestant <= SeuilRapide)
                return new EtatRapide();

            return this;
        }
    }

    private class EtatRapide : EtatBloc
    {
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 1.5f;
            Debug.Log("Blocs en mode Rapide", blocs);
        }
    }
}

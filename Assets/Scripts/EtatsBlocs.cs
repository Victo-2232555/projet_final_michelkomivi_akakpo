using UnityEngine;

/// <summary>
/// Règle la vitesse d’animation des deux blocs en fonction du temps restant.
/// </summary>
[RequireComponent(typeof(Animator))]
public class EtatsBlocs : MonoBehaviour
{
    [SerializeField, Tooltip("Référence au gestionnaire principal de la partie (pour consulter le temps restant ou l'état du jeu).")]
    private GestionPartie partie;

    // Seuil de temps (en secondes) en dessous duquel le bloc passe en comportement normal
    private const float SeuilNormal = 60f;

    // Seuil de temps (en secondes) en dessous duquel le bloc accélère son animation/mouvement
    private const float SeuilRapide = 30f;

    // Composant contrôlant les animations du bloc
    private Animator animateur;

    // État dans lequel se trouvait le bloc lors de la vérification précédente
    private EtatBloc etatPrecedent;

    // Nouvel état vers lequel le bloc s'apprête à transitionner
    private EtatBloc prochainEtat;


    /// <summary>
    /// Récupère l’Animator commun aux deux blocs et prépare le premier état lent.
    /// </summary>
    private void Start()
    {
        animateur = GetComponent<Animator>();
        etatPrecedent = null;
        prochainEtat = new EtatLent();
    }

    /// <summary>
    /// Exécute l’état actif. Chaque transition déclenche une sortie, puis une entrée à l’image
    /// suivante.
    /// </summary>
    private void Update()
    {
        if (partie.EstTerminee) return;

        // À la première image, etatPrecedent vaut null. L’état lent reçoit donc OnEntrer.
        if (etatPrecedent != prochainEtat)
            prochainEtat.OnEntrer(this);

        // Mémorise l’état actif pour le comparer à celui que renvoie OnExecuter.
        etatPrecedent = prochainEtat;
        prochainEtat = etatPrecedent.OnExecuter(this);

        // L’ancien état se termine ici. Le suivant entrera à la prochaine image.
        if (etatPrecedent != prochainEtat)
            etatPrecedent.OnSortir(this);
    }

    /// <summary>
    /// Définit les opérations communes aux trois vitesses des blocs.
    /// </summary>
    private abstract class EtatBloc
    {
        /// <summary>
        /// Prépare l’état lors de sa première image.
        /// </summary>
        /// <param name="blocs">Machine qui pilote l’animation des deux blocs.</param>
        public virtual void OnEntrer(EtatsBlocs blocs)
        {
        }

        /// <summary>
        /// Détermine l’état à exécuter à l’image suivante.
        /// </summary>
        /// <param name="blocs">Machine qui donne accès au chronomètre de la partie.</param>
        /// <returns>L’état actuel tant qu’aucune transition n’est demandée.</returns>
        public virtual EtatBloc OnExecuter(EtatsBlocs blocs)
        {
            return this;
        }

        /// <summary>
        /// Termine l’état après sa dernière exécution, juste avant le changement de vitesse.
        /// </summary>
        /// <param name="blocs">Machine qui quitte l’état actuel.</param>
        public virtual void OnSortir(EtatsBlocs blocs)
        {
            // Les blocs continuent leur trajet. Le nouvel état règle seulement la vitesse.
        }
    }

    /// <summary>
    /// Ralentit les blocs en début de partie, tant qu’il reste plus d’une minute.
    /// </summary>
    private class EtatLent : EtatBloc
    {
        /// <summary>
        /// Ralentit l’animation à 75 % de sa vitesse normale.
        /// </summary>
        /// <param name="blocs">Machine dont l’Animator commande les deux blocs.</param>
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 0.75f;
        }

        /// <summary>
        /// Vérifie s’il reste au plus une minute de jeu.
        /// </summary>
        /// <param name="blocs">Machine qui donne accès au temps restant.</param>
        /// <returns>L’état normal au seuil d’une minute, sinon l’état lent.</returns>
        public override EtatBloc OnExecuter(EtatsBlocs blocs)
        {
            if (blocs.partie.TempsRestant <= SeuilNormal)
                return new EtatNormal();

            return this;
        }
    }

    /// <summary>
    /// Gère les oscillations à vitesse normale avant les trente dernières secondes.
    /// </summary>
    private class EtatNormal : EtatBloc
    {
        /// <summary>
        /// Rétablit la vitesse d’origine des clips d’animation.
        /// </summary>
        /// <param name="blocs">Machine dont l’Animator commande les deux blocs.</param>
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 1f;
        }

        /// <summary>
        /// Vérifie si le chronomètre a atteint le seuil d’accélération.
        /// </summary>
        /// <param name="blocs">Machine qui donne accès au temps restant.</param>
        /// <returns>L’état rapide s’il reste au plus trente secondes, sinon l’état normal.</returns>
        public override EtatBloc OnExecuter(EtatsBlocs blocs)
        {
            if (blocs.partie.TempsRestant <= SeuilRapide)
                return new EtatRapide();

            return this;
        }
    }

    /// <summary>
    /// Garde la vitesse maximale jusqu’à la fin en héritant de la méthode OnExecuter.
    /// </summary>
    private class EtatRapide : EtatBloc
    {
        /// <summary>
        /// Accélère les oscillations à 150 % de leur vitesse normale.
        /// </summary>
        /// <param name="blocs">Machine dont l’Animator commande les deux blocs.</param>
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 1.5f;
        }
    }
}

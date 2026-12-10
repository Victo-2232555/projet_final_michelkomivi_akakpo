using TMPro;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EtatsBlocs : MonoBehaviour
{
    [SerializeField, Min(61f)] private float duree = 120f;
    [SerializeField] private TMP_Text texteTemps;

    private const float SeuilNormal = 60f;
    private const float SeuilRapide = 30f;

    private Animator animateur;
    private EtatBloc etatActuel;
    private float tempsRestant;

    private void Start()
    {
        animateur = GetComponent<Animator>();
        tempsRestant = duree;
        ChangerEtat(new EtatLent());
        AfficherTemps(Mathf.CeilToInt(tempsRestant));
    }

    private void Update()
    {
        int secondesAvant = Mathf.CeilToInt(tempsRestant);
        tempsRestant = Mathf.Max(0f, tempsRestant - Time.deltaTime);
        int secondesRestantes = Mathf.CeilToInt(tempsRestant);

        if (secondesRestantes != secondesAvant)
            AfficherTemps(secondesRestantes);

        etatActuel.OnExecuter(this);
    }

    private void ChangerEtat(EtatBloc nouvelEtat)
    {
        // L'ancien état se termine avant l'initialisation du nouvel état.
        etatActuel?.OnSortir(this);
        etatActuel = nouvelEtat;
        etatActuel.OnEntrer(this);
    }

    private void AfficherTemps(int secondesRestantes)
    {
        if (texteTemps == null) return;

        int minutes = secondesRestantes / 60;
        int secondes = secondesRestantes % 60;
        texteTemps.text = $"{minutes:00}:{secondes:00}";
    }

    private abstract class EtatBloc
    {
        public abstract void OnEntrer(EtatsBlocs blocs);
        public abstract void OnExecuter(EtatsBlocs blocs);

        public virtual void OnSortir(EtatsBlocs blocs)
        {
            // Les blocs poursuivent leur oscillation depuis la position actuelle.
        }
    }

    private class EtatLent : EtatBloc
    {
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 0.75f;
            Debug.Log("Blocs en mode Lent", blocs);
        }

        public override void OnExecuter(EtatsBlocs blocs)
        {
            if (blocs.tempsRestant <= SeuilNormal)
                blocs.ChangerEtat(new EtatNormal());
        }
    }

    private class EtatNormal : EtatBloc
    {
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 1f;
            Debug.Log("Blocs en mode Normal", blocs);
        }

        public override void OnExecuter(EtatsBlocs blocs)
        {
            if (blocs.tempsRestant <= SeuilRapide)
                blocs.ChangerEtat(new EtatRapide());
        }
    }

    private class EtatRapide : EtatBloc
    {
        public override void OnEntrer(EtatsBlocs blocs)
        {
            blocs.animateur.speed = 1.5f;
            Debug.Log("Blocs en mode Rapide", blocs);
        }

        public override void OnExecuter(EtatsBlocs blocs)
        {
            // Les blocs gardent cette vitesse jusqu'au prochain lancement.
        }
    }
}

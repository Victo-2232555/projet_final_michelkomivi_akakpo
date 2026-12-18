using UnityEngine;

/// <summary>
/// Définit, en secondes, le délai de déclenchement et la durée d’un piège.
/// Notes de cours d'Alexandre Ouellet.
/// https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/scriptable-objects/
/// </summary>
/// 
[CreateAssetMenu(fileName = "DureesPiege", menuName = "Parcours/Durees de piege")]
public class DureesPiege : ScriptableObject
{
    [SerializeField, Min(0f)] private float delaiAvantEffet = 3f;

    /// <summary>
    /// Temps d’attente avant le tir des lasers ou la disparition du sol, en secondes.
    /// </summary>
    public float DelaiAvantEffet => delaiAvantEffet;

    [SerializeField, Min(0f)] private float dureeEffet = 2f;

    /// <summary>
    /// Temps pendant lequel les lasers sont actifs ou le sol est absent, en secondes.
    /// </summary>
    public float DureeEffet => dureeEffet;
}

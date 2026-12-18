using UnityEngine;

/// <summary>
/// Associe un extrait sonore et une tonalité à un type de pièce.
/// </summary>

[CreateAssetMenu(fileName = "SonRamassage", menuName = "Parcours/Son de ramassage")]
public class SonRamassage : ScriptableObject
{
    [SerializeField] private AudioClip clip;

    /// <summary>
    /// Extrait sonore à jouer au ramassage de la pièce.
    /// </summary>
    public AudioClip Clip => clip;

    [SerializeField, Range(0.1f, 3f)] private float tonalite = 1f;

    /// <summary>
    /// Facteur appliqué à la hauteur du son. La valeur 1 conserve la hauteur d’origine.
    /// </summary>
    public float Tonalite => tonalite;
}

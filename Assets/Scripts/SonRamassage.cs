using UnityEngine;

[CreateAssetMenu(fileName = "SonRamassage", menuName = "Parcours/Son de ramassage")]
public class SonRamassage : ScriptableObject
{
    [SerializeField] private AudioClip clip;
    public AudioClip Clip => clip;

    [SerializeField, Range(0.1f, 3f)] private float tonalite = 1f;
    public float Tonalite => tonalite;
}

using UnityEngine;

[CreateAssetMenu(fileName = "DureesPiege", menuName = "Parcours/Durees de piege")]
public class DureesPiege : ScriptableObject
{
    [SerializeField, Min(0f)] private float delaiAvantEffet = 3f;
    public float DelaiAvantEffet => delaiAvantEffet;

    [SerializeField, Min(0f)] private float dureeEffet = 2f;
    public float DureeEffet => dureeEffet;
}

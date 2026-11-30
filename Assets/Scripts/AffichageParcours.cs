using TMPro;
using UnityEngine;

public class AffichageParcours : MonoBehaviour
{
    [SerializeField] private TMP_Text textePieces;
    [SerializeField] private TMP_Text texteVies;

    public void AfficherPieces(int nombre)
    {
        textePieces.text = $"Pièces : {nombre} / 6";
    }

    public void AfficherVies(int nombre)
    {
        texteVies.text = $"Vies : {nombre}";
    }
}
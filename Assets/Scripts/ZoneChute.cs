using UnityEngine;

public class ZoneChute : MonoBehaviour
{
    private void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            GestionVies vies = autre.GetComponent<GestionVies>();
            vies.PerdreVie();
        }
    }
}
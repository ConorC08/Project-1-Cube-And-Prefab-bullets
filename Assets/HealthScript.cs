using UnityEngine;

public class HealthScript : MonoBehaviour
{
    public int currentHitPoints = 100;

    internal void TakeDamage(int damageAmount)
    {
        currentHitPoints -= damageAmount;

        if (currentHitPoints <= 0)
        {
            Destroy(gameObject);
        }
    }
    void OnCollsisionEnter(Collision collision)
    {
        HealthScript possibleVictim = collision.transform.GetComponent<HealthScript>();
        if (possibleVictim != null)
        {
            possibleVictim.TakeDamage(25);
        }
    }
}
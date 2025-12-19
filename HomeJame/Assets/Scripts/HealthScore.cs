using UnityEngine;

public class HealthScore : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject, 5.6f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            Health character = collision.GetComponent<Health>();

            if (character != null)
            {
                character.AddHealth(1);
                Destroy(gameObject);
            }
        }
    }
}

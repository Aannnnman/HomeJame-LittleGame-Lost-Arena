using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask _whatCanToHit;
    [SerializeField] private int _damage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            if (((1 << collision.gameObject.layer) & _whatCanToHit) != 0f)
            {
                if (collision.gameObject.layer == LayerMask.NameToLayer("Shield"))
                {
                    Destroy(gameObject);
                    return;
                }

                Health playerHealth = collision.GetComponent<Health>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(_damage);
                }

                Destroy(gameObject);
            }
        }
    }
}

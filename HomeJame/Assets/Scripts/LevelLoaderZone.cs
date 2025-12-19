using UnityEngine;

public class LevelLoaderZone : MonoBehaviour
{
    [SerializeField] private string _levelName;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                LevelManager.Instance.LoadLevel(_levelName);
            }
        }
    }
}

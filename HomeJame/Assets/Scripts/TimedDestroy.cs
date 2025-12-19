using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _destroyTime;

    private void Awake()
    {
        Destroy(gameObject, _destroyTime);
    }
}

using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private Transform _shakeCenter;
    [SerializeField] private Transform _cameraOriginPosition;

    public void ShakeCamera(float shakeDuration, float shakeMagnitude)
    {
        StartCoroutine(Shake(shakeDuration, shakeMagnitude));
    }

    private IEnumerator Shake(float shakeDuration, float shakeMagnitude)
    {
        float elapsed = 0.0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            _mainCamera.transform.localPosition = new Vector3(_shakeCenter.position.x + x, _shakeCenter.position.y + y, -1f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        _mainCamera.transform.localPosition = _cameraOriginPosition.transform.localPosition;
    }
}

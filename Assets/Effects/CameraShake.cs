using System.Collections;
using UnityEngine;

// Hace temblar la cámara en impactos y explosiones grandes
// UE: Start Camera Shake
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private Vector3 startPosition;

    private void Awake()
    {
        Instance = this;
        startPosition = transform.localPosition;
    }

    public void Shake(float duration, float magnitude)
    {
        // Si ya estaba temblando, empieza de nuevo
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Punto al azar dentro de un círculo de radio 1
            // UE: Random Unit Vector
            Vector2 offset = Random.insideUnitCircle * magnitude;
            transform.localPosition = startPosition + (Vector3)offset;

            // unscaledDeltaTime: sigue contando aunque el juego esté en pausa
            // UE: Get Real Time Seconds
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localPosition = startPosition;
    }
}
using System.Collections;
using UnityEngine;

// Muestra las instrucciones de controles al empezar y las oculta con un fundido.
// RequireComponent añade un CanvasGroup automáticamente si no lo tiene.
[RequireComponent(typeof(CanvasGroup))]
public class ControlsHint : MonoBehaviour
{
    [Header("Timing")]
    // Segundos que las instrucciones se ven completas.
    [SerializeField] private float visibleTime = 4f;
    // Segundos que tarda en desvanecerse.
    [SerializeField] private float fadeTime = 1f;

    // CanvasGroup controla la transparencia (alpha) de un panel y de todos sus hijos a la vez.
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    // Start puede ser una corrutina si devuelve IEnumerator: Unity la arranca sola.
    private IEnumerator Start()
    {
        canvasGroup.alpha = 1f;
        yield return new WaitForSeconds(visibleTime);

        float elapsed = 0f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            // Mathf.Lerp(a, b, t) da un valor entre a y b según t (de 0 a 1):
            // al avanzar el tiempo, el alpha pasa de 1 (opaco) a 0 (invisible).
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            // yield return null = esperar al siguiente frame y seguir el bucle.
            yield return null;
        }

        gameObject.SetActive(false);
    }
}
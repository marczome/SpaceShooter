using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance { get; private set; }

    [SerializeField] private float fadeTime = 0.5f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        Instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
        // La escena empieza en negro
        canvasGroup.alpha = 1f;
    }

    private void Start()
    {
        StartCoroutine(Fade(1f, 0f));
    }

    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeAndLoad(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        yield return StartCoroutine(Fade(0f, 1f));
        Time.timeScale = 1f;
        // UE: Open Level (by Name)
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator Fade(float from, float to)
    {
        // Bloquea los clics mientras dura el fundido
        canvasGroup.blocksRaycasts = true;
        float elapsed = 0f;

        while (elapsed < fadeTime)
        {
            canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeTime);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        canvasGroup.alpha = to;
        canvasGroup.blocksRaycasts = to > 0f;
    }
}
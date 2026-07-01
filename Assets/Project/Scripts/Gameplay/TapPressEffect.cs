using UnityEngine;
using System.Collections;

public class TapPressEffect : MonoBehaviour
{
    [Header("Efeito de Pressão")]
    [SerializeField] private float pressScaleAmount = 0.9f;
    [SerializeField] private float pressDuration    = 0.08f;

    private Vector3   originalScale;
    private Coroutine pressRoutine;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnTap()
    {
        if (pressRoutine != null)
            StopCoroutine(pressRoutine);
        pressRoutine = StartCoroutine(PressRoutine());
    }

    private IEnumerator PressRoutine()
    {
        float elapsed = 0f;
        float half    = pressDuration / 2f;

        // Encolher o botão para dar o "press" feeling
        while (elapsed < half)
        {
            float t = elapsed / half;
            transform.localScale = Vector3.Lerp(originalScale, originalScale * pressScaleAmount, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        elapsed = 0f;

        // Volta ao tamanho normal
        while (elapsed < half)
        {
            float t = elapsed / half;
            transform.localScale = Vector3.Lerp(originalScale * pressScaleAmount, originalScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = originalScale;
        pressRoutine = null;
    }
}
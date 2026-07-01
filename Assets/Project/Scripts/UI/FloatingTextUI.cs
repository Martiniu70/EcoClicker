using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class FloatingTextUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;

    [Header("Animação")]
    [SerializeField] private float floatDistance = 180f;
    [SerializeField] private float duration      = 0.75f;

    private RectTransform   rectTransform;
    private Action<FloatingTextUI> returnToPool;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Show(string message, Vector2 canvasPosition, Action<FloatingTextUI> onComplete)
    {
        label.text                        = message;
        rectTransform.anchoredPosition    = canvasPosition;
        label.color                       = Color.white;
        gameObject.SetActive(true);
        returnToPool                      = onComplete;
        StartCoroutine(AnimateRoutine());
    }

    private IEnumerator AnimateRoutine()
    {
        float   elapsed  = 0f;
        Vector2 startPos = rectTransform.anchoredPosition;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            // Sobe gradualmente
            rectTransform.anchoredPosition = startPos + Vector2.up * (floatDistance * t);

            // Fade só na segunda metade
            float alpha = t < 0.5f ? 1f : 1f - (t - 0.5f) * 2f;
            label.color = new Color(1f, 1f, 1f, alpha);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Devolver ao pool
        label.color = Color.white;
        gameObject.SetActive(false);
        returnToPool?.Invoke(this);
    }
}
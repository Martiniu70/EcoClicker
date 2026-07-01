using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class TutorialOverlayUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private CanvasGroup     canvasGroup;
    [SerializeField] private RectTransform   highlightBorder;
    [SerializeField] private TextMeshProUGUI tooltipText;
    [SerializeField] private Button          btnNext;
    [SerializeField] private Button          btnSkip;
    [SerializeField] private Canvas          parentCanvas;

    public event Action OnNextClicked;
    public event Action OnSkipClicked;

    private Coroutine pulseRoutine;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        btnNext.onClick.AddListener(() => OnNextClicked?.Invoke());
        btnSkip.onClick.AddListener(() => OnSkipClicked?.Invoke());
        gameObject.SetActive(false);
    }

    // Mostra o overlay com highlight num elemento específico
    public void Show(string text, RectTransform target, bool showNext, bool showSkip)
    {
        gameObject.SetActive(true);
        tooltipText.text      = text;
        btnNext.gameObject.SetActive(showNext);
        btnSkip.gameObject.SetActive(showSkip);

        if (target != null)
            PositionHighlight(target);
        else
            highlightBorder.gameObject.SetActive(false);

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeIn());

        if (pulseRoutine != null) StopCoroutine(pulseRoutine);
        pulseRoutine = StartCoroutine(PulseHighlight());
    }

    public void Hide()
    {
        if (pulseRoutine != null) { StopCoroutine(pulseRoutine); pulseRoutine = null; }
        if (fadeRoutine  != null) { StopCoroutine(fadeRoutine);  fadeRoutine  = null; }
        gameObject.SetActive(false);
    }

    private void PositionHighlight(RectTransform target)
    {
        highlightBorder.gameObject.SetActive(true);

        // Converter posição do target para posição no canvas
        Vector3[] corners = new Vector3[4];
        target.GetWorldCorners(corners);

        // Calcular centro e tamanho em espaço de ecrã
        Vector2 screenMin = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
        Vector2 screenMax = RectTransformUtility.WorldToScreenPoint(null, corners[2]);

        Vector2 screenCenter = (screenMin + screenMax) / 2f;
        Vector2 screenSize   = screenMax - screenMin;

        // Converter para posição local no canvas
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentCanvas.GetComponent<RectTransform>(),
            screenCenter,
            parentCanvas.worldCamera,
            out Vector2 localPos
        );

        highlightBorder.anchoredPosition = localPos;
        highlightBorder.sizeDelta        = screenSize + new Vector2(20, 20); // padding
    }

    private IEnumerator FadeIn()
    {
        canvasGroup.alpha = 0f;
        float elapsed = 0f;
        while (elapsed < 0.3f)
        {
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / 0.3f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private IEnumerator PulseHighlight()
    {
        while (true)
        {
            float elapsed = 0f;
            while (elapsed < 0.6f)
            {
                float t = elapsed / 0.6f;
                float scale = Mathf.Lerp(1f, 1.06f, Mathf.Sin(t * Mathf.PI));
                highlightBorder.localScale = Vector3.one * scale;
                elapsed += Time.deltaTime;
                yield return null;
            }
        }
    }

    private void OnDestroy()
    {
        btnNext.onClick.RemoveAllListeners();
        btnSkip.onClick.RemoveAllListeners();
    }
}
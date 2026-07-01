using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class TapController : MonoBehaviour, IPointerDownHandler
{
    [Header("Floating Text")]
    [SerializeField] private GameObject floatingTextPrefab;
    [SerializeField] private RectTransform canvasRectTransform;
    [SerializeField] private Canvas canvas;

    [Header("Generator")]
    [SerializeField] private TapPressEffect tapPressEffect; 

    [Header("Pool")]
    [SerializeField] private int poolSize = 12;
    

    private readonly Queue<FloatingTextUI> pool = new Queue<FloatingTextUI>();
    private bool visualsEnabled = true;

    private void Start()
    {
        // Pré-criar o pool de floating texts
        for (int i = 0; i < poolSize; i++)
        {
            GameObject go  = Instantiate(floatingTextPrefab, canvasRectTransform);
            FloatingTextUI ft = go.GetComponent<FloatingTextUI>();
            go.SetActive(false);
            pool.Enqueue(ft);
        }

        visualsEnabled = PlayerPrefs.GetInt("VisualsEnabled", 1) == 1;
        SettingsUI.OnVisualsChanged += OnVisualsSettingChanged;
    }

    // IPointerDownHandler é mais responsivo que Button.onClick para tap rápido
    public void OnPointerDown(PointerEventData eventData)
    {
        if (EnergyManager.Instance == null) return;

        EnergyManager.Instance.AddWattsFromTap();

        TutorialManager.Instance?.NotifyTap();

        if (visualsEnabled)
            SpawnFloatingText(eventData.position);

        // Animação do gerador
        tapPressEffect?.OnTap();

        // SFX
        AudioManager.Instance?.PlayTap();

        // Haptic
        HapticManager.Light();

        if (visualsEnabled)
            SpawnFloatingText(eventData.position);
    }

    private void SpawnFloatingText(Vector2 screenPosition)
    {
        if (floatingTextPrefab == null || canvasRectTransform == null) return;

        FloatingTextUI ft = GetFromPool();
        if (ft == null) return;

        // Converter posição de ecrã para posição no Canvas
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform,
            screenPosition,
            canvas.worldCamera,
            out Vector2 localPos
        );

        string message = $"+{UIManager.FormatWatts(EnergyManager.Instance.wattsPerTap * EnergyManager.Instance.tapMultiplier)}";
        ft.Show(message, localPos, ReturnToPool);
    }

    private FloatingTextUI GetFromPool()
    {
        if (pool.Count > 0)
            return pool.Dequeue();

        // Pool esgotado — cria um novo (acontece raramente)
        GameObject go = Instantiate(floatingTextPrefab, canvasRectTransform);
        return go.GetComponent<FloatingTextUI>();
    }

    private void ReturnToPool(FloatingTextUI ft)
    {
        pool.Enqueue(ft);
    }

    private void OnDestroy()
    {
        SettingsUI.OnVisualsChanged -= OnVisualsSettingChanged;
    }

    private void OnVisualsSettingChanged(bool enabled)
    {
        visualsEnabled = enabled;
    }
}
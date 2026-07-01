using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleImageSwap : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;

    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(UpdateVisual);
    }

    private void Start()
    {
        UpdateVisual(toggle.isOn);
    }

    private void UpdateVisual(bool isOn)
    {
        backgroundImage.sprite = isOn ? onSprite : offSprite;
    }

    private void OnDestroy()
    {
        toggle.onValueChanged.RemoveListener(UpdateVisual);
    }
}
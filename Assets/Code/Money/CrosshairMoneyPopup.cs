using UnityEngine;
using TMPro;

public class CrosshairMoneyPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform rect;

    [Header("Timing")]
    [SerializeField] private float holdTime = 0.4f;
    [SerializeField] private float fadeTime = 0.4f;

    [Header("Juice")]
    [SerializeField] private float popScale = 1.5f;
    [SerializeField] private float popReturnSpeed = 12f;

    private float _timer;
    private Vector3 _baseScale;

    void Awake()
    {
        _baseScale = rect.localScale;
        if (canvasGroup != null) canvasGroup.alpha = 0f;
    }

    // bei jedem Geldeingang aufrufen
    public void Show(int amount)
    {
        text.text = "+" + amount;        // ueberschreibt die alte Zahl
        canvasGroup.alpha = 1f;
        rect.localScale = _baseScale * popScale;
        _timer = holdTime + fadeTime;
    }

    void Update()
    {
        // Pop zurueckfedern
        rect.localScale = Vector3.Lerp(rect.localScale, _baseScale,
                                       popReturnSpeed * Time.deltaTime);

        if (_timer <= 0f) return;
        _timer -= Time.deltaTime;

        if (_timer <= fadeTime)
            canvasGroup.alpha = Mathf.Clamp01(_timer / fadeTime);
    }
}
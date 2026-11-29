using UnityEngine;
using TMPro;
using System;

public class MoneyPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private float lifetime = 1.5f;   // wie lange sichtbar
    [SerializeField] private float fadeTime = 0.5f;   // Ausfaden am Ende
    [SerializeField] private float popScale = 1.4f;
    [SerializeField] private float popReturnSpeed = 8f;

    private Transform _transform;
    private Vector3 _baseScale;
    private float _timer;
    private Action<MoneyPopup> _onDone;

    void Awake()
    {
        _transform = transform;
        _baseScale = _transform.localScale; // einmalig, Originalgröße
    }

    public void Show(int amount, Action<MoneyPopup> onDone)
    {
        _onDone = onDone;

        text.text = "+" + amount;
        canvasGroup.alpha = 1f;
        _transform.localScale = _baseScale * popScale; // aufpoppen
        _timer = lifetime;

        gameObject.SetActive(true);
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // Scale sanft zurück
        _transform.localScale = Vector3.Lerp(_transform.localScale, _baseScale, dt * popReturnSpeed);

        _timer -= dt;

        // die letzten Sekunden ausfaden
        if (_timer <= fadeTime)
            canvasGroup.alpha = Mathf.Clamp01(_timer / fadeTime);

        if (_timer <= 0f && _onDone != null)
        {
            Action<MoneyPopup> done = _onDone;
            _onDone = null;   // verhindert mehrfaches Zurückgeben im selben Zustand
            done(this);
        }
    }
}
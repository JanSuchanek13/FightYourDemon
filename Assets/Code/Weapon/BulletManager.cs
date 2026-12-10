using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class BulletManager : MonoBehaviour
{
    public static BulletManager Instance;

    [Header("UI")]
    public GameObject ui_bullet;
    [SerializeField] private MoneyPopup popupPrefab;
    [SerializeField] private Transform popupContainer;  // vertikales Layout

    [Header("Effect")]
    [SerializeField] private float popScale = 1.3f;
    [SerializeField] private float popReturnSpeed = 8f;
    [SerializeField] private int maxPopups = 6;
    private Vector3 _totalBaseScale;
    private readonly Queue<MoneyPopup> _pool = new Queue<MoneyPopup>();
    private readonly List<MoneyPopup> _active = new List<MoneyPopup>();


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject);

        _totalBaseScale = ui_bullet.transform.localScale;
    }

    private void Update()
    {
        ui_bullet.transform.localScale = Vector3.Lerp(
            ui_bullet.transform.localScale, _totalBaseScale,
            Time.deltaTime * popReturnSpeed);
    }

    public void AddBullet(int amount)
    {
        // Gesamtanzeige aufpoppen
        ui_bullet.transform.localScale = _totalBaseScale * popScale;
        WeaponController.Instance.currentmaxAmmo += amount;
        SpawnPopup(amount);
    }


    private void SpawnPopup(int amount)
    {
        // aeltestes entfernen, wenn zu viele
        if (_active.Count >= maxPopups)
        {
            var oldest = _active[0];
            _active.RemoveAt(0);
            ReturnPopup(oldest);
        }

        MoneyPopup popup = _pool.Count > 0 ? _pool.Dequeue()
                                           : Instantiate(popupPrefab, popupContainer);

        _active.Add(popup);
        popup.Show(amount, ReturnPopup);
    }

    private void ReturnPopup(MoneyPopup popup)
    {
        if (_active.Contains(popup)) _active.Remove(popup);
        popup.gameObject.SetActive(false);
        _pool.Enqueue(popup);   // recyceln statt zerstoeren
    }
}
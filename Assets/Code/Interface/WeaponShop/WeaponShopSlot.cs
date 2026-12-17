using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponShopSlot : MonoBehaviour
{
    [SerializeField] private WeaponData weapon;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI buttonLabel;

    private bool _bought;

    void Start()
    {
        if (nameText != null) nameText.text = weapon.weaponName;
        if (priceText != null) priceText.text = weapon.price.ToString();

        buyButton.onClick.AddListener(OnButtonClicked);
        UpdateButton();
    }

    private void OnButtonClicked()
    {
        if (_bought)
        {
            // schon gekauft -> nur ausruesten, kein Geld
            Equip();
            return;
        }

        // kaufen: SpendMoney prueft UND zieht ab, gibt true bei Erfolg
        if (MoneyManager.Instance.SpendMoney(weapon.price))
        {
            _bought = true;
            UpdateButton();
            Equip();
        }
        // sonst: nicht genug Geld -> nichts passiert
    }

    private void Equip()
    {
        WeaponController.Instance.ChangeWeapon(weapon);
    }

    private void UpdateButton()
    {
        if (buttonLabel != null)
            buttonLabel.text = _bought ? "Ausrüsten" : "Kaufen";
    }
}
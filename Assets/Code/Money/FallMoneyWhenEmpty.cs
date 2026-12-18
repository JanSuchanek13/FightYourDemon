using UnityEngine;

public class FallMoneyWhenEmpty : MonoBehaviour
{
    public static FallMoneyWhenEmpty Instance;

    [SerializeField] private Transform player;
    [SerializeField] private WeaponController weapon;

    [Tooltip("Geld pro gefallenem Meter")]
    [SerializeField] private int moneyPerMeter = 1;
    private bool active;

    private float lastY;
    private float fallAccumulator;   // gesammelte Fallstrecke unter 1m

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        lastY = player.position.y;
    }

    public void Activate()
    {
        active = true;
    }

    void Update()
    {
        if (active)
        {
            float currentY = player.position.y;
            float deltaDown = lastY - currentY;   // positiv, wenn gefallen
            lastY = currentY;

            // nur wenn Ammo komplett leer ist
            bool empty = weapon.currentAmmo == 0 && weapon.currentmaxAmmo == 0;
            if (!empty || deltaDown <= 0f)
                return;

            // gefallene Strecke sammeln und ganze Meter auszahlen
            fallAccumulator += deltaDown;
            if (fallAccumulator >= 1f)
            {
                int meters = Mathf.FloorToInt(fallAccumulator);
                fallAccumulator -= meters;
                MoneyManager.Instance.AddMoney(meters * moneyPerMeter, false);
            }
        }
        
    }
}
using UnityEngine;
using System;

public class LightningBolt : MonoBehaviour
{
    [SerializeField] private LineRenderer line;
    [SerializeField] private int segments = 8;         // wie fein gezackt
    [SerializeField] private float jaggedness = 0.3f;  // wie weit die Zacken ausschlagen
    [SerializeField] private float lifetime = 0.12f;   // sehr kurz = Blitz

    private float timer;
    private Action<LightningBolt> onDone;

    public void Show(Vector3 from, Vector3 to, Action<LightningBolt> done)
    {
        onDone = done;
        line.positionCount = segments + 1;
        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector3 p = Vector3.Lerp(from, to, t);
            if (i != 0 && i != segments)   // Endpunkte sitzen fest
                p += UnityEngine.Random.insideUnitSphere * jaggedness;
            line.SetPosition(i, p);
        }
        timer = lifetime;
        gameObject.SetActive(true);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        line.widthMultiplier = Mathf.Clamp01(timer / lifetime);  // ausduennen
        if (timer <= 0f) onDone?.Invoke(this);
    }
}
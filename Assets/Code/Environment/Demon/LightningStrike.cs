using UnityEngine;
using System.Collections.Generic;

public class LightningStrike : MonoBehaviour
{
    [Header("Schaden")]
    [SerializeField] private float damage = 20f;
    [SerializeField] private LayerMask demonLayers = ~0;

    [Header("Erster Schlag (Fan-out)")]
    [Tooltip("Wie viele Demonen direkt vom Blitz-Demon getroffen werden")]
    [SerializeField] private int initialTargets = 3;
    [SerializeField] private float initialRadius = 6f;

    [Header("Weitersprung pro Strang")]
    [Tooltip("Wie oft ein Strang danach noch weiterspringt")]
    [SerializeField] private int maxJumps = 4;
    [SerializeField] private float jumpRadius = 4f;
    [Tooltip("0 = egal wohin, 1 = strikt geradeaus")]
    [Range(0f, 1f)] [SerializeField] private float directionBias = 0.6f;

    [Header("Juice")]
    [SerializeField] private LightningBoltPool boltPool;
    [SerializeField] private AudioClip lightingSound;

    private readonly HashSet<GameObject> _hit = new HashSet<GameObject>();

    public void Strike(Vector3 origin)
    {
        AudioManager.Instance.Play3D(lightingSound, transform.position, 1, 1);
        _hit.Clear();

        // initiale Ziele: nach Distanz + fester Zufalls-Stoerung pro Dämon
        var scored = new List<(Collider col, float score)>();
        foreach (var col in GetDemonsInRadius(origin, initialRadius))
        {
            float dist = Vector3.SqrMagnitude(col.transform.position - origin);
            scored.Add((col, dist + Random.value * 4f));   // Zufall EINMAL pro Dämon
        }
        scored.Sort((a, b) => a.score.CompareTo(b.score));  // stabil: score aendert sich nicht

        int taken = 0;
        foreach (var entry in scored)
        {
            if (taken >= initialTargets) break;

            var col = entry.col;
            Vector3 targetPos = col.transform.position;
            HitDemon(col);
            if (boltPool != null) boltPool.Spawn(origin, targetPos);
            Jump(targetPos, (targetPos - origin).normalized, maxJumps);
            taken++;
        }
    }

    private void Jump(Vector3 fromPos, Vector3 dir, int jumpsLeft)
    {
        if (jumpsLeft <= 0) return;

        Collider best = null;
        float bestScore = -999f;

        foreach (var col in GetDemonsInRadius(fromPos, jumpRadius))
        {
            Vector3 toCand = (col.transform.position - fromPos).normalized;
            float alignment = Vector3.Dot(toCand, dir);   // 1 = geradeaus
            if (alignment < 0f) continue;                 // nicht zurueckspringen

            float score = alignment * directionBias + Random.value * (1f - directionBias);
            if (score > bestScore) { bestScore = score; best = col; }
        }

        if (best == null) return;   // kein Demon in Richtung -> Strang endet

        Vector3 nextPos = best.transform.position;
        HitDemon(best);
        if (boltPool != null) boltPool.Spawn(fromPos, nextPos);

        Jump(nextPos, (nextPos - fromPos).normalized, jumpsLeft - 1);
    }

    private List<Collider> GetDemonsInRadius(Vector3 pos, float radius)
    {
        var result = new List<Collider>();
        foreach (var col in Physics.OverlapSphere(pos, radius, demonLayers))
        {
            if (col.gameObject == gameObject) continue;
            // schon getroffen? (ueber den Wurzel-GameObject des Damageable)
            var dmgRoot = col.GetComponentInParent<DestructibleCrate>();
            if (dmgRoot == null || _hit.Contains(dmgRoot.gameObject)) continue;
            result.Add(col);
        }
        return result;
    }

    private void HitDemon(Collider col)
    {
        var crate = col.GetComponentInParent<DestructibleCrate>();
        if (crate == null) return;
        _hit.Add(crate.gameObject);
        crate.TakeDamage(damage);
    }
}
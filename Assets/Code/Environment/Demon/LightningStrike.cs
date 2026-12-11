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

    [Header("Optik")]
    [SerializeField] private LightningBoltPool boltPool;

    private readonly HashSet<GameObject> _hit = new HashSet<GameObject>();

    public void Strike(Vector3 origin)
    {
        _hit.Clear();

        // initiale Ziele: nach Distanz, mit leichter Zufallsstoerung
        var near = GetDemonsInRadius(origin, initialRadius);
        near.Sort((a, b) =>
            (Vector3.SqrMagnitude(a.transform.position - origin) + Random.value * 4f)
            .CompareTo(Vector3.SqrMagnitude(b.transform.position - origin) + Random.value * 4f));

        int taken = 0;
        foreach (var col in near)
        {
            if (taken >= initialTargets) break;

            Vector3 targetPos = col.transform.position;
            HitDemon(col);
            if (boltPool != null) boltPool.Spawn(origin, targetPos);

            // von hier aus einzeln weiterspringen, Richtung = origin -> target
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
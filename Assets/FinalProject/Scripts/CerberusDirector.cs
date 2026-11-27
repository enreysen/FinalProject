using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CerberusDirector : MonoBehaviour
{
    public CerberusHead[] heads;
    public Vector2 gapRange = new Vector2(1f, 2f); // pause between attacks
    public float startDelay = 2f;
    public bool fightActive = true;

    CerberusHead lastAttacker;
    int deadCount;

    private void Start()
    {
        StartCoroutine(Run());
    }

    private void OnHeadDied(CerberusHead h)
    {
        deadCount++;
        if (deadCount >= heads.Length) fightActive = false;
    }

    private IEnumerator Run()
    {
        yield return new WaitForSeconds(startDelay);
        CerberusHead pressured = null;

        while (fightActive)
        {
            var candidates = new List<CerberusHead>();
            foreach (var h in heads)
            {
                if (!h.IsDead && h.UnderPressure) { pressured = h; break; }
                if (h.CanAttack && h != lastAttacker && h != pressured) candidates.Add(h); // available heads are ones that can attack, did not attack last, and are not currently pressured by player
            }

            // if only the last attacker is available --> go again
            if (candidates.Count == 0)
                foreach (var h in heads)
                    if (h.CanAttack) candidates.Add(h);

            if (candidates.Count == 0)
            {
                yield return null;
                continue;
            }

            var next = candidates[Random.Range(0, candidates.Count)];
            lastAttacker = next;

            if (pressured != null) // head is under pressure, have other head perform a slam
            {
                Debug.Log("HEAD PRESSURED");
                pressured.ClearPressure();
                yield return next.PerformAttack(true);
                yield return new WaitForSeconds(gapRange.x);
                continue;
            }
            else // no heads under pressure
            {
                yield return next.PerformAttack();
                yield return new WaitForSeconds(Random.Range(gapRange.x, gapRange.y));
            }

        }
    }

    // Update is called once per frame
    private void Update()
    {

    }
}

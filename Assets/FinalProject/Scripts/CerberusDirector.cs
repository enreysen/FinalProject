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

        while (fightActive)
        {
            var candidates = new List<CerberusHead>();
            foreach (var h in heads)
            {
                if (h.CanAttack && h != lastAttacker) candidates.Add(h);
            }

            foreach (var h in heads) Debug.Log($"  {h.name} state={h.State} canAttack={h.CanAttack}");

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

            yield return next.PerformAttack();
            yield return new WaitForSeconds(Random.Range(gapRange.x, gapRange.y));
        }
    }

    // Update is called once per frame
    private void Update()
    {

    }
}

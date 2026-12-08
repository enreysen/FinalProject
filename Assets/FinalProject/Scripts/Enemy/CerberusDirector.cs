using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CerberusDirector : MonoBehaviour
{
    public CerberusHead[] heads;
    public Vector2 gapRange = new Vector2(1f, 2f); // pause between attacks
    public float startDelay = 2f;
    public bool fightActive = true;
    public GameObject portal;
    public WormSpawner spawner;
    public GameObject healthHUD;

    CerberusHead lastAttacker;
    int deadCount;

    // 
    public float punishCooldown = 3f;
    float nextPunish;

    private void Start()
    {
        foreach (var h in heads) h.onDied += OnHeadDied;
        StartCoroutine(Run());
    }

    // if a particular head is pressured, the other heads will punish player
    private void Update()
    {
        if (!fightActive || Time.time < nextPunish) return;

        //foreach (var h in heads) Debug.Log($"{h.name} state={h.State} busy={h.busy} canAttack={h.CanAttack} last attacker = {h == lastAttacker}");

        CerberusHead pressured = null;
        foreach (var h in heads)
        {
            if (!h.IsDead && h.State != HeadState.Stunned && h.pressure > h.pressureThreshold)
            {
                pressured = h;
                break;
            }
        }

        if (pressured == null) return;

        Debug.Log("PRESSURED");

        var options = new List<CerberusHead>();
        foreach (var h in heads) if (h != pressured && h.CanAttack) options.Add(h);
        if (options.Count == 0) return;

        pressured.ClearPressure();
        nextPunish = Time.time + punishCooldown;

        StartCoroutine(options[Random.Range(0, options.Count)].PerformAttack(isOnlySlam: true));
    }

    private void OnHeadDied(CerberusHead h)
    {
        deadCount++;
        StartCoroutine(Run());
        if (deadCount >= heads.Length)
        {
            fightActive = false;
            spawner.StopSpawning();
            portal.SetActive(true);
            healthHUD.SetActive(false);
            FindAnyObjectByType<MusicPlayer>()?.FadeOut(3f);
        }

    }

    private IEnumerator Run()
    {
        yield return new WaitForSeconds(startDelay);

        while (fightActive)
        {
            var candidates = new List<CerberusHead>();
            foreach (var h in heads)
            {
                if (!h.IsDead && h.UnderPressure) break;
                h.onRecovered += x => { if (lastAttacker == x) lastAttacker = null; }; // reset lastatatcker to null after head recovers

                if (h.CanAttack && h != lastAttacker) candidates.Add(h); // available heads are ones that can attack, did not attack last, and are not currently pressured by player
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
            yield return next.PerformAttack();
            yield return new WaitForSeconds(Random.Range(gapRange.x, gapRange.y));
        }
    }


}

using UnityEngine;

public class PlayerProgress : MonoBehaviour
{
    PigGrowth growth;
    PigHealth health;
    PigDash dash;
    PigStomp stomp;
    PigFoodShoot foodShoot;

    void Awake()
    {
        growth = GetComponent<PigGrowth>();
        health = GetComponent<PigHealth>();
        dash = GetComponent<PigDash>();
        stomp = GetComponent<PigStomp>();
        foodShoot = GetComponent<PigFoodShoot>();
    }

    void Start()
    {
        // restore progress
        if (!GameProgress.HasData) return;
        growth.SetSizeInstant(GameProgress.Size);
        health.SetHealth(GameProgress.Health);
        dash.unlocked = GameProgress.Dash;
        stomp.unlocked = GameProgress.Stomp;
        foodShoot.unlocked = GameProgress.FoodShoot;

        if (GameProgress.SpawnId != "")
        {
            foreach (var sp in FindObjectsByType<SpawnPoint>())
            {
                if (sp.id != GameProgress.SpawnId) continue;
                var cc = GetComponent<CharacterController>();

                cc.enabled = false;
                transform.SetPositionAndRotation(sp.transform.position, sp.transform.rotation);
                cc.enabled = true;

                break;
            }
            GameProgress.SpawnId = "";
        }
    }

    public void SaveProgress()
    {
        GameProgress.HasData = true;
        GameProgress.HasData = true;
        GameProgress.Size = growth.TargetSize;
        GameProgress.Health = health.Current;
        GameProgress.Dash = dash.unlocked;
        GameProgress.Stomp = stomp.unlocked;
        GameProgress.FoodShoot = foodShoot.unlocked;
    }
}
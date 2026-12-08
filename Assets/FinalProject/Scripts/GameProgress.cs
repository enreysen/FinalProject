using System.Collections.Generic;
public static class GameProgress
{
    public static bool HasData;
    public static float Size = -1f;
    public static float Health = -1f;
    public static bool Dash, Stomp, FoodShoot;
    public static bool TutorialComplete, Puzzle2Complete, Puzzle3Complete;
    public static string SpawnId = "";
    public static HashSet<string> Completed = new HashSet<string>();
    public static void Complete(string id) => Completed.Add(id);
    public static bool IsDone(string id) => !string.IsNullOrEmpty(id) && Completed.Contains(id);

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() => Reset();

    public static void Reset()
    {
        HasData = false;
        Size = Health = -1f;
        Dash = Stomp = FoodShoot = TutorialComplete = Puzzle2Complete = Puzzle3Complete = false;
        Completed.Clear();
    }
}
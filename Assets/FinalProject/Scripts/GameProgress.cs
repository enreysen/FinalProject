public static class GameProgress
{
    public static bool HasData;
    public static float Size = -1f;
    public static float Health = -1f;
    public static bool Dash, Stomp, FoodShoot;
    public static string SpawnId = "";

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() => Reset();

    public static void Reset()
    {
        HasData = false;
        Size = Health = -1f;
        Dash = Stomp = FoodShoot = false;
    }
}
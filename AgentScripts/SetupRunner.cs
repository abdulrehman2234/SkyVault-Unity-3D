using UnityEngine;

public static class SetupRunner
{
    public static string Configure()
    {
        var result = StylizedPlatformer.EditorTools.GameSetupBuilder.ConfigureProject();
        Debug.Log("[Setup] " + result);
        return result;
    }

    public static string Prefabs()
    {
        var result = StylizedPlatformer.EditorTools.GameSetupBuilder.BuildPrefabs();
        Debug.Log("[Setup] " + result);
        return result;
    }
}

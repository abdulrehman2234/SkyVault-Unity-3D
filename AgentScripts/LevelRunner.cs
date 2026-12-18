using UnityEngine;

public static class LevelRunner
{
    public static string Build01()
    {
        var r = StylizedPlatformer.EditorTools.LevelBuilder.BuildLevel01();
        Debug.Log("[Levels] " + r);
        return r;
    }

    public static string BuildRest()
    {
        var r = StylizedPlatformer.EditorTools.LevelBuilder.BuildLevels02to10();
        Debug.Log("[Levels] " + r);
        return r;
    }

    public static string BuildMenus()
    {
        var r = StylizedPlatformer.EditorTools.LevelBuilder.BuildMenuScenes();
        Debug.Log("[Levels] " + r);
        return r;
    }

    public static string Register()
    {
        var r = StylizedPlatformer.EditorTools.LevelBuilder.RegisterScenes();
        Debug.Log("[Levels] " + r);
        return r;
    }
}

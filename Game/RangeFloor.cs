namespace SE2LightFix.Game;

/// <summary>
/// Keeps point lights from fading out when many of them are on screen.
///
/// The renderer's light clustering (ClusteringContext.PrepareStorage in VRage.Render12) runs a
/// performance governor once per frame. When point lights overlap more than about 32 per screen tile
/// on average, it multiplies PerfRadiusMultiplier by as little as 0.8; otherwise it lets it grow back
/// by at most 1.02 per frame, clamped to [0, 1]. The shaders scale every point light's range by this
/// multiplier, so a ship full of lights in a tight space (e.g. a borehole) loses its point lighting
/// within a few seconds and gets it back only slowly. Spot lights are not affected.
///
/// The fix raises the multiplier right before the governor runs, by enough that even the governor's
/// strongest cut lands on the configured minimum (Settings.MinPointLightRange).
/// </summary>
internal static class RangeFloor
{
    /// <summary>The smallest factor the governor applies in one frame.</summary>
    private const float StrongestCut = 0.8f;

    /// <summary>Render thread, once per frame per clustering context, before the governor.</summary>
    public static void BeforeGovernor(object clusteringContext)
    {
        // The governor clamps its result to at most 1, so going above 1 here is harmless: with the
        // default minimum of 1 the lights always keep their full range.
        float raised = Settings.MinPointLightRange / StrongestCut;
        float current = (float)Hooks.PerfRadiusMultiplier!.GetValue(clusteringContext)!;
        if (current < raised)
            Hooks.PerfRadiusMultiplier.SetValue(clusteringContext, raised);
    }
}

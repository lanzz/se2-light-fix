using System.Reflection;
using SE2Core;

namespace SE2LightFix.Game;

/// <summary>The plugin's one feature and the game members it needs.</summary>
[FeatureDeclarations]
internal static class Hooks
{
    public static Feature PointLightRange = null!;

    /// <summary>Backing field of ClusteringContext.PerfRadiusMultiplier (the property has a private setter).</summary>
    internal static FieldInfo? PerfRadiusMultiplier;

    public static void Declare()
    {
        PointLightRange = Feature.Define("Point light range floor", f =>
        {
            const string context = "Keen.VRage.Render12.ClusteringStage.ClusteringContext";
            // PrepareStorage is large enough not to be inlined by ReadyToRun, so the prefix always runs.
            // It is a void prefix: the game's own code still runs after it.
            f.Prefix(context, "PrepareStorage", typeof(Hooks), nameof(BeforePrepareStorage));
            PerfRadiusMultiplier = f.NeedField(context, "<PerfRadiusMultiplier>k__BackingField");
        });
    }

    private static void BeforePrepareStorage(object __instance) => RangeFloor.BeforeGovernor(__instance);

    /// <summary>Engine thread, 1 Hz (called by the plugin's pump).</summary>
    public static void Tick() => Settings.ReloadIfChanged();
}

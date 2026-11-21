using System.Reflection;
using JetBrains.Annotations;
using MapWarp.Toasts;
using Modding;
using UnityEngine;
using Object = UnityEngine.Object;

using MapWarp.Compat;

namespace MapWarp;

[UsedImplicitly]
public partial class MapWarpPlugin : ModBase, ITogglableMod {
    internal static Settings Settings = new();

    public override string GetVersion() => Assembly.GetExecutingAssembly().GetName().Version.ToString();

    public override void Initialize() {
        base.Initialize();

        Logging.Init(this);

        MapLifecycle.Install();
        MapTeleport.Install();
        MapReveal.Install();
        CompassAlways.Install();
        MapNavigationCursor.Install();
        ToastManager.Install();

        // For hot-reloading
        MapLifecycle.Dispatch();

        Logging.Info($"Plugin {Name} has loaded!");
    }

    public void Unload() {
        // Clean up everything, in order to support hot reloading
        Hooks.UninstallAll();
        MapReveal.Uninstall();
        CompassAlways.Uninstall();

        MapRoomBorders.Cleanup();
        foreach (var c in Object.FindObjectsByType<UpdateDriver>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.Destroy(c);
        foreach (var c in Object.FindObjectsByType<ToastManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.Destroy(c.gameObject);

        Logging.Info($"Plugin {Name} has been unloaded!");
    }
}

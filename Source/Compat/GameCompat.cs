using System.Collections.Generic;
using System.IO;
using GlobalEnums;
using UnityEngine;

namespace MapWarp.Compat;

internal static class GameCompat {
    /// Undoes whatever opening inventory does to the game. HK 1.5.12620 freezes, older patches don't.
    internal static void EndInventoryPause() {
#if HK1512620
        // SetIsInventoryOpen(true) -> SetPausedState(true) -> SetTimeScale(0).
        GameManager.instance.SetIsInventoryOpen(false);

        // Opening the inventory renders the world into a texture, disables the camera and shows the texture on the
        // ScreenPlane. Unfreeze re-enables the camera and queues the plane's renderer off; without it the world keeps
        // simulating behind a frozen screenshot. Unfreeze is a no-op when nothing is frozen.
        var screenPlane = GameCameras.instance.hudCamera.transform.Find("Inventory/Border/Inventory ScreenPlane");
        screenPlane.GetComponent<DisplayFrozenCamera>().Unfreeze();
#endif
    }

    /// 1.5.12620 moved the HUD canvas under an anchor/offset pair; before that it hangs directly under the camera.
    internal static Transform FindHudCanvas(Transform hudCamera) =>
#if HK1512620
        hudCamera.Find("Anchor TL/Hud Canvas Offset/Hud Canvas");
#else
        hudCamera.Find("Hud Canvas");
#endif

    internal static void BeginDreamGateTransition(GameManager gm, string targetScene) {
#if HK1221
        // 1.2.2.1 has no SceneLoadInfo; ChangeToScene is what WarpToDreamGate itself goes through.
        gm.ChangeToScene(targetScene, "dreamGate", 0f);
#else
        gm.BeginSceneTransition(new GameManager.SceneLoadInfo {
            SceneName = targetScene,
            HeroLeaveDirection = GatePosition.unknown,
            EntryGateName = "dreamGate",
            EntryDelay = 0f,
            PreventCameraFadeOut = true,
            WaitForSceneTransitionCameraFade = false
        });
#endif
    }

#if HK1221
    // Unity 5.4 has no SceneUtility to map build indices back to scene names, so ask per name.
    // Cached because this runs for every room on every frame a map is open.
    private static readonly Dictionary<string, bool> loadable = new();

    internal static bool IsLoadableScene(string sceneName) {
        if (loadable.TryGetValue(sceneName, out var known)) return known;

        var result = Application.CanStreamedLevelBeLoaded(sceneName);
        loadable[sceneName] = result;
        return result;
    }
#else
    internal static bool IsLoadableScene(string sceneName) => BuildScenes.Contains(sceneName);

    private static HashSet<string> BuildScenes => field ??= CollectBuildScenes();

    private static HashSet<string> CollectBuildScenes() {
        var scenes = new HashSet<string>();
        for (var i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings; i++)
            scenes.Add(Path.GetFileNameWithoutExtension(UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i)));
        return scenes;
    }
#endif

    /// 1.2.2.1 has no next-area name plates on the quick map.
    internal static void HideNextAreaDisplays(GameMap map) {
#if !HK1221
        foreach (var display in map.GetComponentsInChildren<MapNextAreaDisplay>(true))
            foreach (Transform child in display.transform)
                child.gameObject.SetActive(false);
#endif
    }
}

#if !HK1512620
internal static class TransformCompat {
    /// The game ships this from 1.5.12620 on: Extensions.SetLocalPosition2D
    internal static void SetLocalPosition2D(this Transform t, float x, float y) =>
        t.localPosition = new Vector3(x, y, t.localPosition.z);
}
#endif

// ReSharper disable CheckNamespace

using UnityEngine;

// TryGetComponent arrived in Unity 2019.2; 1.5.78 (2020.2) and newer ship it.
#if HK1432_OR_OLDER
// https://docs.unity3d.com/ScriptReference/Component.TryGetComponent.html
internal static class ComponentPolyfill {
    public static bool TryGetComponent<T>(this Component self, out T component) where T : Component {
        component = self.GetComponent<T>();
        return component != null;
    }
}
#endif

#if HK1578_OR_OLDER
namespace UnityEngine {
    // https://docs.unity3d.com/ScriptReference/FindObjectsInactive.html
    public enum FindObjectsInactive {
        Exclude,
        Include,
    }

    // https://docs.unity3d.com/ScriptReference/FindObjectsSortMode.html
    public enum FindObjectsSortMode {
        None,
    }
}

internal static class ObjectPolyfill {
    extension(Object) {
        // https://docs.unity3d.com/ScriptReference/Object.FindObjectsByType.html
        public static T[] FindObjectsByType<T>(FindObjectsSortMode sortMode) where T : Object
            => Object.FindObjectsOfType<T>();

        public static T[] FindObjectsByType<T>(FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode)
            where T : Object {
            var includeInactive = findObjectsInactive == FindObjectsInactive.Include;
#if HK1432_OR_OLDER
            // FindObjectsOfType got its includeInactive overload in Unity 2020
            return includeInactive ? Resources.FindObjectsOfTypeAll<T>() : Object.FindObjectsOfType<T>();
#else
            return Object.FindObjectsOfType<T>(includeInactive);
#endif
        }

        // https://docs.unity3d.com/ScriptReference/Object.FindFirstObjectByType.html
        public static T FindFirstObjectByType<T>() where T : Object
            => Object.FindObjectOfType<T>();
    }
}
#endif

// Rigidbody2D.bodyType arrived in Unity 5.5.
#if HK1221_OR_OLDER
namespace UnityEngine {
    // https://docs.unity3d.com/ScriptReference/RigidbodyType2D.html
    public enum RigidbodyType2D {
        Dynamic,
        Kinematic,
    }
}

internal static class Rigidbody2DPolyfill {
    extension(Rigidbody2D rigidbody) {
        // https://docs.unity3d.com/ScriptReference/Rigidbody2D-bodyType.html
        public RigidbodyType2D bodyType {
            get => rigidbody.isKinematic ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
            set => rigidbody.isKinematic = value == RigidbodyType2D.Kinematic;
        }
    }
}
#endif

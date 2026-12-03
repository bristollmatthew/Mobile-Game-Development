using UnityEngine;

// Generated using AI


/// <summary>
/// Unity-side access to the Nothing Phone (3) Glyph Matrix.
/// Put one of these in your first scene. Other scripts call GlyphMatrix.Instance.Show(pixels).
/// Does nothing in the Editor or on non-Android platforms, so it is safe to leave in.
/// </summary>
public class GlyphMatrix : MonoBehaviour
{
    public const int Size = 25;                 // Phone (3) matrix is 25 x 25
    public const int PixelCount = Size * Size;  // 625

    public static GlyphMatrix Instance { get; private set; }

    [Tooltip("Log each frame sent to the matrix (useful when testing in the Editor).")]
    public bool logInEditor = false;

#if UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaClass bridge;
#endif

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

#if UNITY_ANDROID && !UNITY_EDITOR
        bridge = new AndroidJavaClass("com.bcu.glyph.GlyphBridge");
        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            bridge.CallStatic("init", activity);
        }
#endif
    }

    /// <summary>True when the matrix service is connected (always false in the Editor).</summary>
    public bool IsReady
    {
        get
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return bridge != null && bridge.CallStatic<bool>("isReady");
#else
            return false;
#endif
        }
    }

    /// <summary>
    /// Send 625 brightness values (0-255), row by row starting top-left.
    /// </summary>
    public void Show(int[] pixels)
    {
        if (pixels == null || pixels.Length != PixelCount)
        {
            Debug.LogWarning($"GlyphMatrix.Show expects {PixelCount} values.");
            return;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        bridge?.CallStatic("setFrame", pixels);
#else
        if (logInEditor) Debug.Log("GlyphMatrix frame sent (Editor: no device).");
#endif
    }

    /// <summary>Clear the matrix to black.</summary>
    public void Clear() => Show(new int[PixelCount]);

    private void OnApplicationPause(bool paused)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        // Hand the matrix back to the system while the game is in the background.
        if (paused) bridge?.CallStatic("closeAppMatrix");
#endif
    }

    private void OnApplicationQuit()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        bridge?.CallStatic("shutdown");
#endif
    }
}

// AI Code Ends

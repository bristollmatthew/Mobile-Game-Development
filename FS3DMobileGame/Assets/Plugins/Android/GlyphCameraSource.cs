using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Mirrors what a camera sees onto the Glyph Matrix.
///
/// Set-up:
///  1. Create a second Camera that only renders a "Glyph" layer (Culling Mask).
///  2. Put this script on it. It creates a 25x25 RenderTexture automatically.
///  3. Place sprites/objects on the Glyph layer: they appear on the back of the phone.
///
/// Frames are read back asynchronously and only sent when the image has changed.
/// </summary>
[RequireComponent(typeof(Camera))]
public class GlyphCameraSource : MonoBehaviour
{
    /*
    [Range(1, 30)] public float maxUpdatesPerSecond = 20f;
    [Range(0.1f, 3f)] public float brightness = 1f;
    [Tooltip("Pixels darker than this (0-255) are switched off, which reduces flicker.")]
    [Range(0, 128)] public int blackThreshold = 10;
*/

    [Range(1, 30)] [SerializeField] private float maxUpdatesPerSecond = 20f;
    [Range(0.1f, 3f)][SerializeField] private float brightness = 1f;
    [Range(0, 128)][SerializeField] private int blackThreshold = 10;

    private Camera cam;
    private RenderTexture renderTexture;
    private int[] pixels = new int[GlyphMatrix.PixelCount];
    private int[] lastSent = new int[GlyphMatrix.PixelCount];
    private float clock;
    private bool pendingRequest;


    private void OnEnable()
    {
        cam = GetComponent<Camera>();
        renderTexture = new RenderTexture(GlyphMatrix.Size, GlyphMatrix.Size, 16, RenderTextureFormat.ARGB32)
        {

            //Makes textures pixellated
            filterMode = FilterMode.Point,
            name = "glyphMatrixRenderTexture"

        };
        cam.targetTexture = renderTexture;
    }

    private void OnDisable()
    {
        //Disables the TargetTexture and Destroys the RenderTexture

        if (cam != null)
        {
            cam.targetTexture = null;
        }
        if (renderTexture != null) 
        { 
            renderTexture.Release(); 
            Destroy(renderTexture);
        }
    }

    private void Update()
    {
        clock += Time.deltaTime;
        if(pendingRequest || clock < 1f /  maxUpdatesPerSecond) return;
        else
        {
            clock = 0f;
            pendingRequest = true;

            AsyncGPUReadback.Request(renderTexture, 0, TextureFormat.RGBA32, OnReadback);
        }

    }
    private void OnReadback(AsyncGPUReadbackRequest request)
    {
        pendingRequest = false;
        if (request.hasError || GlyphMatrix.Instance == null) return;

        var frameData = request.GetData<Color32>();
        bool updated = false;

        // Here y represents YAxis
        for (int y = 0; y < GlyphMatrix.Size; y++)
        {
           
            int glyphRow = (GlyphMatrix.Size - 1 - y) * GlyphMatrix.Size;

            //Here x represents XAxis
            for (int x = 0; x < GlyphMatrix.Size; x++) 
            { 
                Color32 color = frameData[glyphRow + x];
                int luminence = (int)((0.299f * color.r + 0.587f * color.g + 0.114f * color.b) * brightness);
                luminence = Mathf.Clamp(luminence, 0, 255); // forces the brightness range
                if (luminence < blackThreshold) luminence = 0; // forces lowlight to 0

                int i = x * GlyphMatrix.Size + y;
                pixels[i] = luminence;
                if(luminence != lastSent[i]) updated = true;
            }
        }

        if (!updated) return;
        System.Array.Copy(pixels, lastSent, pixels.Length);
        GlyphMatrix.Instance.Show(pixels);
    }
}

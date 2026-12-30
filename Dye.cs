using System;
using System.Linq;
using UnityEngine;

/// <summary>
/// Repaints one colour of a drawing or texture the way the game's own colour variants are made:
/// outline, shadow, base colour and highlight are swapped one for one, everything else stays.
/// </summary>
public class Dye
{
    /// <summary>Hue range in degrees. A range may cross 0, for example 340 to 20.</summary>
    public float HueFrom, HueTo = 360;
    public float MinSaturation, MaxSaturation = 1, MinValue, MaxValue = 1;

    /// <summary>Areas to leave alone or, if set, the only areas to paint. Polygons as x, y pairs from 0 to 1, top left first.</summary>
    public float[][] Skip = { }, Only;

    /// <summary>Brightness of the four shades in the original, dark to light.</summary>
    public float[] From;

    /// <summary>The four new shades as 0xRRGGBB, dark to light.</summary>
    public int[] To;

    /// <summary>
    /// Paints a picture. Each pixel takes the first dye that matches its original colour, so no dye
    /// paints over what another one just made. Rows run from bottom to top, as Unity returns them.
    /// </summary>
    public static void Apply(Color32[] pixels, int width, params Dye[] dyes)
    {
        var height = pixels.Length / width;
        for (var i = 0; i < pixels.Length; i++)
        {
            float x = (i % width + .5f) / width, y = 1 - (i / width + .5f) / height;
            foreach (var dye in dyes)
            {
                if (!dye.Matches(pixels[i], x, y)) continue;
                pixels[i] = dye.Shade(Math.Max(pixels[i].r, Math.Max(pixels[i].g, pixels[i].b)) / 255f, pixels[i].a);
                break;
            }
        }
    }

    /// <summary>Whether a colour at a place in the picture, from 0 to 1 and top left first, gets painted.</summary>
    public bool Matches(Color32 p, float x, float y)
    {
        float max = Math.Max(p.r, Math.Max(p.g, p.b)), range = max - Math.Min(p.r, Math.Min(p.g, p.b));
        float value = max / 255, saturation = max > 0 ? range / max : 0;
        if (value < MinValue || value > MaxValue || saturation < MinSaturation || saturation > MaxSaturation) return false;

        var hue = range <= 0 ? 0 : max == p.r ? 60 * (p.g - p.b) / range : max == p.g ? 120 + 60 * (p.b - p.r) / range : 240 + 60 * (p.r - p.g) / range;
        if (hue < 0) hue += 360;
        return (HueFrom <= HueTo ? hue >= HueFrom && hue <= HueTo : hue >= HueFrom || hue <= HueTo)
            && (Only == null || Only.Any(area => Inside(area, x, y))) && !Skip.Any(area => Inside(area, x, y));
    }

    private Color32 Shade(float value, byte alpha)
    {
        var k = 0;
        while (k < From.Length - 2 && value > From[k + 1]) k++;
        var t = Math.Max(0, Math.Min(1, (value - From[k]) / (From[k + 1] - From[k])));
        int a = To[k], b = To[k + 1];
        return new Color32(Mix(a >> 16, b >> 16, t), Mix(a >> 8, b >> 8, t), Mix(a, b, t), alpha);
    }

    private static byte Mix(int a, int b, float t)
    {
        return (byte)((a & 255) + ((b & 255) - (a & 255)) * t + .5f);
    }

    /// <summary>Whether a point is inside a polygon.</summary>
    public static bool Inside(float[] p, float x, float y)
    {
        var inside = false;
        for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
            if (p[i + 1] > y != p[j + 1] > y && x < (p[j] - p[i]) * (y - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i])
                inside = !inside;
        return inside;
    }

    /// <summary>Returns a painted copy. The original stays as it is, others in the game still use it.</summary>
    public static Texture2D Paint(Texture source, params Dye[] dyes)
    {
        var pixels = Read(source);
        Apply(pixels, source.width, dyes);
        return Make(pixels, source);
    }

    /// <summary>Reads a texture. The game's own can't be read directly, so they go through the graphics card once.</summary>
    public static Color32[] Read(Texture source)
    {
        var buffer = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var previous = RenderTexture.active;
        Graphics.Blit(source, buffer);
        RenderTexture.active = buffer;
        var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(buffer);

        var pixels = copy.GetPixels32();
        UnityEngine.Object.Destroy(copy);
        return pixels;
    }

    /// <summary>Makes a texture with the same settings as another one of the same size.</summary>
    public static Texture2D Make(Color32[] pixels, Texture like)
    {
        // Smaller copies only if the original has them. The game's pictures don't, and with them ours look blurry next to it.
        var texture = new Texture2D(like.width, like.height, TextureFormat.RGBA32, ((Texture2D)like).mipmapCount > 1)
        {
            filterMode = like.filterMode,
            wrapMode = like.wrapMode,
            anisoLevel = like.anisoLevel,
            hideFlags = HideFlags.DontUnloadUnusedAsset
        };
        texture.SetPixels32(pixels);
        texture.Apply(true, true);
        return texture;
    }
}

/*
 * Made for the oxygen battery but can be reused theoretically
 * Dynamically creates a material that is basically just a fill meter.
 * And then applys that material somewhere
 * 
 * Potential optimizations: 
 *      map all the sliders to one texture and read from that.
 *      Or hell, just use a sprite sheet and an animator. that'd probably be the most efficient over whatever this is.
 *      dont update texture unless player is lookin at it
 * 
 * -Toby
 */

using NaughtyAttributes;
using System.Linq;
using UnityEngine;

public class FillMeterTextureDisplay : MonoBehaviour
{
    [InfoBox("Designers: Feel free to change the renderer and material however you want. This script works by creating and swapping out the texture every refresh")]

    [Tooltip("Gradient Color is picked based on percent value")]
    [SerializeField] Gradient fillColor;
    [SerializeField] Color backgroundColor = Color.black;

    [Tooltip("Controls the resolution, basically")]
    [SerializeField, Min(1)] private int pixelsLength = 20;
    [SerializeField] private TextureFormat textureFormat;
    //[Tooltip("Does nothing i think")]
    //[SerializeField, Min(1)] private int pixelsHeight = 1;

    [SerializeField, Required] private Material outputMaterialTemplate;
    [SerializeField, Required] private MeshRenderer outputRenderer;

    [Foldout("Advanced")] private float defaultValue = 1;

    private float currentPercent = -1;
    private Texture2D outputTexture;
    private Color[] colors;
    private Material outputMaterial;

    private void Awake()
    {
        outputTexture = new Texture2D(pixelsLength, 1, textureFormat, false);
        colors = new Color[pixelsLength];

        // make a copy and apply it
        outputMaterial = Instantiate(outputMaterialTemplate);
        outputRenderer.material = outputMaterial;
    }

    private void Start()
    {
        UpdateDisplay(defaultValue);
    }

    /// <summary>
    /// Updates the slider visual to reflect percent.
    /// Also updates the renderer.
    /// </summary>
    /// <param name="percent"></param>
    public void UpdateDisplay(float percent)
    {
        // save us from having to rewrite the texture if we dont gotta
        if (Mathf.Approximately(percent, currentPercent)) return;

        currentPercent = percent;

        Color _fillColor = fillColor.Evaluate(currentPercent);

        for (int i = 0; i < pixelsLength; i++) {
            float t = (float) i / (float) pixelsLength;
            // select color based on how far we are on a left-right scale. basically we are just manually writing pixels here.
            colors[i] = (t <= currentPercent) ? _fillColor : backgroundColor;
        }
        outputTexture.SetPixels(colors);
        outputTexture.Apply();

        outputMaterial.mainTexture = outputTexture;
    }
}

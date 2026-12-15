using UnityEditor;
using UnityEngine;

namespace Gavyno01.Indietoolkit
{
    /// <summary>Impostazioni del toolkit. Ne basta una nel progetto (la finestra prende la prima che trova).</summary>
    [CreateAssetMenu(menuName = "Indie Toolkit/Prefab Palette/Impostazioni", fileName = "PrefabPaletteSettings")]
    public class ToolkitSettings : ToolkitAsset
    {
        [InfoBox("Impostazioni del Prefab Palette Toolkit. Apri la finestra da Tools > Indie Toolkit > Prefab Palette.")]
        [ReadOnly] public string version = "1.0";

        [Required("Scegli la palette che la finestra apre per prima.")]
        public PrefabPalette defaultPalette;

        [MinMaxSlider(32, 256)]
        public Vector2 previewSizeRange = new Vector2(48, 128);

        public bool selectAfterCreate = true;

        [ShowIf(nameof(selectAfterCreate))]
        public bool pingInHierarchy = true;

        public bool keepPrefabRotation = true;

        [HideIf(nameof(keepPrefabRotation))]
        public Vector3 spawnRotation;

        [Button("Ripristina valori predefiniti")]
        void ResetDefaults()
        {
            previewSizeRange = new Vector2(48, 128);
            selectAfterCreate = true;
            pingInHierarchy = true;
            keepPrefabRotation = true;
            spawnRotation = Vector3.zero;
        }

        public static ToolkitSettings Find()
        {
            var guids = AssetDatabase.FindAssets("t:" + nameof(ToolkitSettings));
            return guids.Length == 0 ? null : AssetDatabase.LoadAssetAtPath<ToolkitSettings>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
    }
}

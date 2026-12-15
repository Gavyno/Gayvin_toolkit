using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Gavyno01.Indietoolkit
{
    /// <summary>Una palette = un tema (es. "Foresta", "Città") con la sua lista di prefab.</summary>
    [CreateAssetMenu(menuName = "Indie Toolkit/Prefab Palette/Palette", fileName = "NuovaPalette")]
    public class PrefabPalette : ToolkitAsset
    {
        [InfoBox("Scegli una cartella e premi 'Riempi dalla cartella' per caricare tutti i prefab che contiene.")]
        public string theme = "Nuovo tema";

        [Required("Serve una cartella del progetto da cui leggere i prefab.")]
        public DefaultAsset folder;

        public bool includeSubfolders = true;

        public List<GameObject> prefabs = new List<GameObject>();

        [Button("Riempi dalla cartella")]
        void FillFromFolder()
        {
            string path = AssetDatabase.GetAssetPath(folder);
            if (!AssetDatabase.IsValidFolder(path))
            {
                Debug.LogWarning($"[{name}] '{path}' non è una cartella valida.", this);
                return;
            }

            // L'Undo lo registra già ToolkitAssetEditor prima di chiamare il pulsante.
            // Lambda invece di method group: GUIDToAssetPath e LoadAssetAtPath hanno più overload.
            prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { path })
                .Select(g => AssetDatabase.GUIDToAssetPath(g))
                .Where(p => includeSubfolders || System.IO.Path.GetDirectoryName(p).Replace('\\', '/') == path)
                .Select(p => AssetDatabase.LoadAssetAtPath<GameObject>(p))
                .Where(go => go != null)
                .OrderBy(go => go.name)
                .ToList();

            Debug.Log($"[{name}] Caricati {prefabs.Count} prefab da {path}.", this);
        }

        [Button("Svuota")]
        void Clear() => prefabs.Clear();
    }
}

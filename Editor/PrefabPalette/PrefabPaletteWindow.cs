using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Gavyno01.Indietoolkit
{
    /// <summary>Finestra con le anteprime dei prefab: un clic crea l'istanza nell'origine della scena.</summary>
    public class PrefabPaletteWindow : EditorWindow
    {
        PrefabPalette[] palettes = new PrefabPalette[0];
        ToolkitSettings settings;
        int index;
        float size = 64;
        Vector2 scroll;

        [MenuItem("Tools/Indie Toolkit/Prefab Palette")]
        static void Open() => GetWindow<PrefabPaletteWindow>("Prefab Palette");

        void OnEnable()
        {
            Refresh();
            if (settings && settings.defaultPalette)
                index = Mathf.Max(0, System.Array.IndexOf(palettes, settings.defaultPalette));
        }

        // Ricarica quando si creano/cancellano asset nel progetto.
        void OnProjectChange() { Refresh(); Repaint(); }

        void Refresh()
        {
            palettes = AssetDatabase.FindAssets("t:" + nameof(PrefabPalette))
                .Select(g => AssetDatabase.LoadAssetAtPath<PrefabPalette>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(p => p != null)
                .ToArray();
            settings = ToolkitSettings.Find();
        }

        void OnGUI()
        {
            if (palettes.Length == 0)
            {
                EditorGUILayout.HelpBox("Nessuna palette trovata.\nCreane una con: tasto destro nel Project > Create > Indie Toolkit > Prefab Palette > Palette.", MessageType.Info);
                return;
            }

            index = Mathf.Clamp(index, 0, palettes.Length - 1);
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                var names = palettes.Select(p => string.IsNullOrEmpty(p.theme) ? p.name : p.theme).ToArray();
                index = EditorGUILayout.Popup(index, names, EditorStyles.toolbarPopup);
                if (GUILayout.Button("Modifica", EditorStyles.toolbarButton, GUILayout.Width(60)))
                    Selection.activeObject = palettes[index];
            }

            Vector2 range = settings ? settings.previewSizeRange : new Vector2(48, 128);
            size = EditorGUILayout.Slider("Dimensione anteprime", Mathf.Clamp(size, range.x, range.y), range.x, range.y);

            var prefabs = palettes[index].prefabs.Where(p => p != null).ToArray();
            if (prefabs.Length == 0)
            {
                EditorGUILayout.HelpBox("Palette vuota: aprila con 'Modifica' e premi 'Riempi dalla cartella'.", MessageType.Warning);
                return;
            }

            int columns = Mathf.Max(1, (int)((position.width - 20) / (size + 6)));
            bool loading = false;

            scroll = EditorGUILayout.BeginScrollView(scroll);
            for (int i = 0; i < prefabs.Length; i += columns)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int j = i; j < Mathf.Min(i + columns, prefabs.Length); j++)
                        loading |= DrawCell(prefabs[j]);
                    GUILayout.FlexibleSpace();
                }
            }
            EditorGUILayout.EndScrollView();

            // Le anteprime vengono generate in modo asincrono: ridisegna finché non sono pronte.
            if (loading || AssetPreview.IsLoadingAssetPreviews()) Repaint();
        }

        /// <summary>Disegna una cella; restituisce true se l'anteprima non è ancora pronta.</summary>
        bool DrawCell(GameObject prefab)
        {
            Texture tex = AssetPreview.GetAssetPreview(prefab);
            bool loading = tex == null;
            if (loading) tex = AssetPreview.GetMiniThumbnail(prefab);

            using (new EditorGUILayout.VerticalScope(GUILayout.Width(size)))
            {
                if (GUILayout.Button(new GUIContent(tex, $"Crea {prefab.name} nell'origine"), GUILayout.Width(size), GUILayout.Height(size)))
                    Spawn(prefab);
                GUILayout.Label(prefab.name, EditorStyles.miniLabel, GUILayout.Width(size));
            }
            return loading;
        }

        void Spawn(GameObject prefab)
        {
            // InstantiatePrefab (non Instantiate) mantiene il collegamento al prefab.
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            Undo.RegisterCreatedObjectUndo(go, "Crea " + prefab.name);

            var rotation = settings && !settings.keepPrefabRotation
                ? Quaternion.Euler(settings.spawnRotation)
                : prefab.transform.rotation;
            go.transform.SetPositionAndRotation(Vector3.zero, rotation);

            if (!settings || settings.selectAfterCreate)
            {
                Selection.activeGameObject = go;
                if (!settings || settings.pingInHierarchy) EditorGUIUtility.PingObject(go);
            }
        }
    }
}

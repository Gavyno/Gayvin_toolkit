# Prefab Palette Toolkit

Strumento per l'editor di Unity, con attributi ispirati a Odin Inspector.

## Uso
1. **Create > Indie Toolkit > Prefab Palette > Impostazioni**: crea l'asset delle impostazioni (uno per progetto).
2. **Create > Indie Toolkit > Prefab Palette > Palette**: crea una palette per ogni tema.
3. Nella palette scrivi il tema, trascina una cartella in `Folder` e premi **Riempi dalla cartella**.
4. Apri **Tools > Indie Toolkit > Prefab Palette**, scegli il tema dal menu in alto e clicca un'anteprima:
   il prefab viene creato in (0,0,0), resta collegato al prefab (testo blu nella Hierarchy) e si annulla con Ctrl+Z.

## File
| File | Cosa fa |
|---|---|
| `Runtime/Attributes/ToolkitAttributes.cs` | Gli attributi `[Button]`, `[ShowIf]`, `[HideIf]`, `[Required]`, `[MinMaxSlider]`, `[ReadOnly]`, `[InfoBox]` |
| `Editor/PrefabPalette/ToolkitAsset.cs` | Classe base vuota: gli asset che ne ereditano vengono disegnati da `ToolkitAssetEditor` |
| `Editor/PrefabPalette/ToolkitAssetEditor.cs` | Inspector personalizzato che legge gli attributi tramite reflection |
| `Editor/PrefabPalette/PrefabPalette.cs` | ScriptableObject della palette (tema, cartella, lista prefab) |
| `Editor/PrefabPalette/ToolkitSettings.cs` | ScriptableObject delle impostazioni, usa tutti gli attributi |
| `Editor/PrefabPalette/PrefabPaletteWindow.cs` | Finestra con le anteprime e la creazione con Undo |

Namespace: `Gavyno01.Indietoolkit`.

## Dove si vedono gli attributi
- `[InfoBox]`, `[ReadOnly]`: campo `version` delle impostazioni.
- `[Required]`: `defaultPalette` (impostazioni) e `folder` (palette): errore rosso se vuoti.
- `[MinMaxSlider]`: `previewSizeRange`, i limiti dello slider della finestra.
- `[ShowIf]`: `pingInHierarchy` appare solo se `selectAfterCreate` è attivo.
- `[HideIf]`: `spawnRotation` sparisce se `keepPrefabRotation` è attivo.
- `[Button]`: "Riempi dalla cartella", "Svuota", "Ripristina valori predefiniti" (con Undo).

## API Unity usate
`ScriptableObject`, `CreateAssetMenu`, `EditorWindow`, `CustomEditor`, `SerializedObject`,
`AssetDatabase.FindAssets`, `AssetPreview.GetAssetPreview`, `PrefabUtility.InstantiatePrefab`,
`Undo.RegisterCreatedObjectUndo`, `Undo.RecordObject`.

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gavyno01.Indietoolkit
{
    /// <summary>
   
    /// ReadOnly, InfoBox, Button) su tutti gli asset che ereditano da ToolkitAsset.
    /// </summary>
    // UnityEditor.Editor scritto per intero: nel pacchetto esiste già il namespace
    // Gavyno01.Indietoolkit.Editor, che altrimenti "nasconderebbe" la classe Editor di Unity.
    [CustomEditor(typeof(ToolkitAsset), true), CanEditMultipleObjects]
    public class ToolkitAssetEditor : UnityEditor.Editor
    {
        const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var it = serializedObject.GetIterator();
            for (bool enter = true; it.NextVisible(enter); enter = false)
            {
                if (it.propertyPath == "m_Script")
                {
                    using (new EditorGUI.DisabledScope(true)) EditorGUILayout.PropertyField(it);
                    continue;
                }
                // shortcut: legge gli attributi solo sui campi di primo livello, non dentro classi annidate.
                DrawField(it, FindField(target.GetType(), it.name));
            }

            serializedObject.ApplyModifiedProperties();
            DrawButtons();
        }

        void DrawField(SerializedProperty p, FieldInfo f)
        {
            if (f == null) { EditorGUILayout.PropertyField(p, true); return; }

            var showIf = f.GetCustomAttribute<ShowIfAttribute>();
            if (showIf != null && !Check(target, showIf.Condition)) return;
            var hideIf = f.GetCustomAttribute<HideIfAttribute>();
            if (hideIf != null && Check(target, hideIf.Condition)) return;

            var info = f.GetCustomAttribute<InfoBoxAttribute>();
            if (info != null) EditorGUILayout.HelpBox(info.Message, (MessageType)info.Type);

            using (new EditorGUI.DisabledScope(f.IsDefined(typeof(ReadOnlyAttribute))))
            {
                var minMax = f.GetCustomAttribute<MinMaxSliderAttribute>();
                if (minMax != null && p.propertyType == SerializedPropertyType.Vector2) DrawMinMax(p, minMax);
                else EditorGUILayout.PropertyField(p, true);
            }

            var required = f.GetCustomAttribute<RequiredAttribute>();
            if (required != null && p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue == null)
                EditorGUILayout.HelpBox(required.Message ?? $"{p.displayName} è obbligatorio.", MessageType.Error);
        }

        static void DrawMinMax(SerializedProperty p, MinMaxSliderAttribute a)
        {
            const float numW = 44f;
            var r = EditorGUI.PrefixLabel(EditorGUILayout.GetControlRect(), new GUIContent(p.displayName));
            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            Vector2 v = p.vector2Value;
            float min = v.x, max = v.y;
            EditorGUI.BeginChangeCheck();
            min = EditorGUI.FloatField(new Rect(r.x, r.y, numW, r.height), min);
            EditorGUI.MinMaxSlider(new Rect(r.x + numW + 4, r.y, r.width - 2 * numW - 8, r.height), ref min, ref max, a.Min, a.Max);
            max = EditorGUI.FloatField(new Rect(r.xMax - numW, r.y, numW, r.height), max);
            if (EditorGUI.EndChangeCheck())
            {
                min = Mathf.Clamp(min, a.Min, a.Max);
                max = Mathf.Clamp(max, min, a.Max);
                p.vector2Value = new Vector2(min, max);
            }

            EditorGUI.indentLevel = indent;
        }

        void DrawButtons()
        {
            foreach (var m in target.GetType().GetMethods(Flags))
            {
                var b = m.GetCustomAttribute<ButtonAttribute>();
                if (b == null || m.GetParameters().Length > 0) continue;

                string label = b.Label ?? ObjectNames.NicifyVariableName(m.Name);
                if (!GUILayout.Button(label)) continue;

                foreach (Object t in targets)
                {
                    Undo.RecordObject(t, label);
                    m.Invoke(t, null);
                    EditorUtility.SetDirty(t);
                }
            }
        }

        // Cerca anche nelle classi base: GetField non restituisce i campi privati ereditati.
        static FieldInfo FindField(Type type, string name)
        {
            for (; type != null; type = type.BaseType)
            {
                var f = type.GetField(name, Flags);
                if (f != null) return f;
            }
            return null;
        }

        /// <summary>Valuta una condizione per nome: campo, proprietà o metodo senza parametri che restituisce bool.</summary>
        static bool Check(Object t, string member)
        {
            var type = t.GetType();
            var f = FindField(type, member);
            if (f != null) return Equals(f.GetValue(t), true);
            var prop = type.GetProperty(member, Flags);
            if (prop != null) return Equals(prop.GetValue(t), true);
            var method = type.GetMethod(member, Flags, null, Type.EmptyTypes, null);
            if (method != null) return Equals(method.Invoke(t, null), true);

            Debug.LogWarning($"ShowIf/HideIf: membro '{member}' non trovato in {type.Name}.");
            return true;
        }
    }
}

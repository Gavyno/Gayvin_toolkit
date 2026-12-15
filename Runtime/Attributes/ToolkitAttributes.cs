using System;
using UnityEngine;


// Vengono disegnati da ToolkitAssetEditor (cartella Editor).
namespace Gavyno01.Indietoolkit
{
    /// <summary>Mostra un pulsante nell'Inspector che chiama il metodo (senza parametri).</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ButtonAttribute : Attribute
    {
        public readonly string Label;
        public ButtonAttribute(string label = null) { Label = label; }
    }

    /// <summary>Mostra il campo solo se il membro bool indicato (campo, proprietà o metodo) è true.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class ShowIfAttribute : PropertyAttribute
    {
        public readonly string Condition;
        public ShowIfAttribute(string condition) { Condition = condition; }
    }

    /// <summary>Nasconde il campo se il membro bool indicato è true.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class HideIfAttribute : PropertyAttribute
    {
        public readonly string Condition;
        public HideIfAttribute(string condition) { Condition = condition; }
    }

    /// <summary>Mostra un errore se il riferimento è vuoto.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class RequiredAttribute : PropertyAttribute
    {
        public readonly string Message;
        public RequiredAttribute(string message = null) { Message = message; }
    }

    /// <summary>Slider a due maniglie per un Vector2 (x = minimo, y = massimo).</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class MinMaxSliderAttribute : PropertyAttribute
    {
        public readonly float Min, Max;
        public MinMaxSliderAttribute(float min, float max) { Min = min; Max = max; }
    }

    /// <summary>Campo visibile ma non modificabile.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class ReadOnlyAttribute : PropertyAttribute { }

    // Stessi valori di UnityEditor.MessageType, così il cast è diretto.
    public enum InfoType { Info = 1, Warning = 2, Error = 3 }

    /// <summary>Box informativo sopra il campo.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class InfoBoxAttribute : PropertyAttribute
    {
        public readonly string Message;
        public readonly InfoType Type;
        public InfoBoxAttribute(string message, InfoType type = InfoType.Info) { Message = message; Type = type; }
    }
}

using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(RiverFlowGenerator))]
public class FlowCustomEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector(); // Отображаем стандартные поля

        var component = target as RiverFlowGenerator;

        if (GUILayout.Button("Generate Flow Map"))
        {
            component.GenerateFlowMap();
        }
    }
}

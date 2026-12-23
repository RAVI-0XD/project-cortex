using UnityEngine;
using UnityEditor;

[CanEditMultipleObjects]
[CustomEditor(typeof(ProceduralSphereObject))]
public class ProceduralSphereObjectEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        GUILayout.Space(8f);

        if (GUILayout.Button("Generate Sphere"))
        {
            if(targets.Length == 1)
            {
                ProceduralSphereObject pso = (ProceduralSphereObject)target;
                pso.GenerateSphere();
            }
            else
            {
                for(int i = 0; i < targets.Length; i++)
                {
                    ProceduralSphereObject pso = (ProceduralSphereObject)targets[i];
                    pso.GenerateSphere();
                }
            }
        }

        if (GUILayout.Button("Clear Sphere"))
        {
            if (targets.Length == 1)
            {
                ProceduralSphereObject pso = (ProceduralSphereObject)target;
                pso.ClearSphere();
            }
            else
            {
                for (int i = 0; i < targets.Length; i++)
                {
                    ProceduralSphereObject pso = (ProceduralSphereObject)targets[i];
                    pso.ClearSphere();
                }
            }
        }

        GUILayout.Space(8f);

        if (GUILayout.Button("Generate Placeable Objects"))
        {
            if (targets.Length == 1)
            {
                ProceduralSphereObject pso = (ProceduralSphereObject)target;
                pso.GeneratePlaceableObjects();
            }
            else
            {
                for (int i = 0; i < targets.Length; i++)
                {
                    ProceduralSphereObject pso = (ProceduralSphereObject)targets[i];
                    pso.GeneratePlaceableObjects();
                }
            }
        }

        if(GUILayout.Button("Clear Placeable Objects"))
        {
            if (targets.Length == 1)
            {
                ProceduralSphereObject pso = (ProceduralSphereObject)target;
                pso.ClearPlaceableObjects();
            }
            else
            {
                for (int i = 0; i < targets.Length; i++)
                {
                    ProceduralSphereObject pso = (ProceduralSphereObject)targets[i];
                    pso.ClearPlaceableObjects();
                }
            }
        }
    }
}
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(UpdateSphereEachFrame))]
public class UpdateSphereEachFrameEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if(targets.Length == 1)
        {
            UpdateSphereEachFrame usef = (UpdateSphereEachFrame)target;

            if(usef.UpdateEveryFrame)
            {
                if (GUILayout.Button("Stop Updates"))
                {
                    usef.SetUpdateEveryFrame(false);
                }
            }
            else
            {
                if (GUILayout.Button("Update Sphere Every Frame"))
                {
                    usef.SetUpdateEveryFrame(true);
                }
            }
        }
    }
}
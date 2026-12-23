using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(ProceduralSphereObject))]
public class UpdateSphereEachFrame : MonoBehaviour
{
    private bool updateEveryFrame;
    public bool UpdateEveryFrame { get { return updateEveryFrame; } }
    private ProceduralSphereObject sphereObject = null;

    private void Start()
    {
        updateEveryFrame = false;
        sphereObject = GetComponent<ProceduralSphereObject>();
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (UnityEditor.EditorApplication.isPlaying)
        {
            updateEveryFrame = false;
        }
        else
        {
            if(sphereObject != null)
            {
                if(updateEveryFrame)
                {
                    sphereObject.SetGeneratePlaceableObjectsFalse();
                    sphereObject.GenerateSphere();
                }
            }
        }
#else
        updateEveryFrame = false;
#endif
    }

    public void SetUpdateEveryFrame(bool state)
    {
        updateEveryFrame = state;
    }    
}
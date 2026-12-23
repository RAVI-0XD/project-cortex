using UnityEngine;

[CreateAssetMenu(menuName = "Procedural/Object/Placeable Object")]
public class PlaceableObject : ScriptableObject
{
    [SerializeField] private GameObject prefab = null;
    public GameObject Prefab { get { return prefab; } }

    [Range(0f, 1f)]
    [SerializeField] private float spawnMinimum = 0.4f;
    public float SpawnMinimum { get { return Mathf.Min(spawnMinimum, spawnMaximum); } }

    [Range(0f, 1f)]
    [SerializeField] private float spawnMaximum = 0.6f;
    public float SpawnMaximum { get { return Mathf.Max(spawnMinimum, spawnMaximum); } }

    [SerializeField] private bool randomRotation = true;
    public bool RandomRotation { get { return randomRotation; } }

    [SerializeField] private float verticalOffset = -0.1f;
    public float VerticalOffset { get { return verticalOffset; } }
}
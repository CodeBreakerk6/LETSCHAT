using UnityEngine;

public class RuntimeModelSwitcher : MonoBehaviour
{
    [SerializeField] private Transform modelRoot;
    [SerializeField] private GameObject[] modelPrefabs;
    [SerializeField] private ModelViewerController viewerCamera;

    private GameObject currentInstance;
    private int currentIndex;

    private void Start()
    {
        if (modelPrefabs == null || modelPrefabs.Length == 0 || modelRoot == null)
        {
            Debug.LogWarning("RuntimeModelSwitcher is missing model prefabs or modelRoot.");
            return;
        }

        LoadModel(0);
    }

    public void NextModel()
    {
        if (modelPrefabs == null || modelPrefabs.Length == 0)
        {
            return;
        }

        currentIndex = (currentIndex + 1) % modelPrefabs.Length;
        LoadModel(currentIndex);
    }

    public void PreviousModel()
    {
        if (modelPrefabs == null || modelPrefabs.Length == 0)
        {
            return;
        }

        currentIndex = (currentIndex - 1 + modelPrefabs.Length) % modelPrefabs.Length;
        LoadModel(currentIndex);
    }

    public void LoadModel(int index)
    {
        if (index < 0 || index >= modelPrefabs.Length)
        {
            return;
        }

        if (currentInstance != null)
        {
            Destroy(currentInstance);
        }

        currentInstance = Instantiate(modelPrefabs[index], modelRoot);
        currentInstance.transform.localPosition = Vector3.zero;
        currentInstance.transform.localRotation = Quaternion.identity;

        CenterCurrentModel();

        if (viewerCamera != null)
        {
            viewerCamera.SetTarget(modelRoot);
        }
    }

    public void CenterCurrentModel()
    {
        if (currentInstance == null)
        {
            return;
        }

        Renderer[] renderers = currentInstance.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        Vector3 worldCenter = bounds.center;
        Vector3 delta = modelRoot.position - worldCenter;
        currentInstance.transform.position += delta;
    }
}

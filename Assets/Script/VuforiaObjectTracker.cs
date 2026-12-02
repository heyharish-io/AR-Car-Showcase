
using UnityEngine;
using Vuforia;

public class VuforiaObjectTracker : MonoBehaviour
{
    [SerializeField] private ObserverBehaviour imageTarget;
    [SerializeField] private GameObject objectPrefab;

    [SerializeField] private Vector3 localPosition = Vector3.zero;
    [SerializeField] private Vector3 localRotation = Vector3.zero;
    [SerializeField] private Vector3 localScale = Vector3.one;

    [SerializeField] private bool hideWhenTargetIsLost = true;

    private GameObject objectInstance;

    private void Awake()
    {
        if (imageTarget == null)
            imageTarget = GetComponent<ObserverBehaviour>();
    }

    private void Start()
    {
        if (imageTarget == null)
        {
            Debug.LogError("VuforiaObjectTracker: Image Target is missing.");
            return;
        }

        if (objectPrefab == null)
        {
            Debug.LogError("VuforiaObjectTracker: Object Prefab is missing.");
            return;
        }

        objectInstance = Instantiate(objectPrefab, imageTarget.transform);

        objectInstance.name = "TrackedObject_Runtime";

        objectInstance.transform.localPosition = localPosition;
        objectInstance.transform.localRotation = Quaternion.Euler(localRotation);
        objectInstance.transform.localScale = localScale;

        objectInstance.SetActive(false);
    }

    private void Update()
    {
        if (imageTarget == null || objectInstance == null)
            return;

        TargetStatus status = imageTarget.TargetStatus;

        bool tracked = status.Status == Status.TRACKED;

        if (tracked)
        {
            if (!objectInstance.activeSelf)
                objectInstance.SetActive(true);
        }
        else if (hideWhenTargetIsLost)
        {
            if (objectInstance.activeSelf)
                objectInstance.SetActive(false);
        }
    }
}

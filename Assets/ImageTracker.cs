using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTracker : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;
    public GameObject[] ArPrefab;
    public float rotationSpeed = 20f;

    private Dictionary<TrackableId, GameObject> spawnedObjects = new Dictionary<TrackableId, GameObject>();

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        // Added images
        foreach (var trackedImage in eventArgs.added)
        {
            foreach (var arPrefab in ArPrefab)
            {
                if (arPrefab.name == trackedImage.referenceImage.name)
                {
                    var newPrefab = Instantiate(arPrefab, trackedImage.transform);
                    newPrefab.transform.localPosition = Vector3.zero;
                    newPrefab.transform.localRotation = Quaternion.identity;
                    newPrefab.name = arPrefab.name; // optional: keep predictable name
                    spawnedObjects[trackedImage.trackableId] = newPrefab;
                    break;
                }
            }
        }

        // Updated images (enable/disable based on tracking state)
        foreach (var trackedImage in eventArgs.updated)
        {
            if (spawnedObjects.TryGetValue(trackedImage.trackableId, out var go))
            {
                go.SetActive(trackedImage.trackingState == TrackingState.Tracking);
            }
        }

        // Removed images (cleanup)
        foreach (var trackedImage in eventArgs.removed)
        {
            if (spawnedObjects.TryGetValue(trackedImage.trackableId, out var go))
            {
                Destroy(go);
                spawnedObjects.Remove(trackedImage.trackableId);
            }
        }
    }

    void Update()
    {
        // Rotate every active object currently in the scene
        foreach (var obj in spawnedObjects.Values)
        {
            if (obj != null && obj.activeSelf)
            {
                obj.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            }
        }
    }
}


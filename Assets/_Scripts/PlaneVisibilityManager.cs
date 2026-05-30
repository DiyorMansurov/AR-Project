using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PlaneVisibilityManager : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;

    public void SetPlanesVisible(bool visible)
    {
        foreach (ARPlane plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(visible);
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Examinable : MonoBehaviour
{
    private ExaminableManager examinableManager;
    private PlaneVisibilityManager planeVisibilityManager;
    [SerializeField] public float examineScaleOffset = 1f;
    private void Awake() {
        if (examinableManager == null) {
            examinableManager = FindObjectOfType<ExaminableManager>();
        }

        if (planeVisibilityManager == null) {
            planeVisibilityManager = FindObjectOfType<PlaneVisibilityManager>();
        }
    }

    public void Select() {
        examinableManager.SelectExaminable(this);

        UIManager.instance.ShowSelectedBtns();
    }

    public void SwitchPlaneVisibility(bool visibleBool) {
        planeVisibilityManager.SetPlanesVisible(visibleBool);
    }

    public void Deselect() {
        examinableManager.Unexamine();

        UIManager.instance.HideSelectedBtns();
    }

    public void RequestExamine() {
        examinableManager.Examine(this);
    }

    public void RequestUnexamine() {
        examinableManager.Unexamine();
    }
}

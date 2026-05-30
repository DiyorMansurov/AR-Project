using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExaminableManager : MonoBehaviour
{
    [SerializeField] private Transform examineTarget;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Transform originalParent;
    private Vector3 originalScale;
    private Examinable currentExaminable;
    private Examinable currentSelectedExaminable;
    public float rotationSpeed = 0.5f;
    private Transform model;
    private void Update() {
        if (Input.touchCount > 0 && currentExaminable != null)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                currentExaminable.transform.Rotate(
                    touch.deltaPosition.x * rotationSpeed,
                    -touch.deltaPosition.y * rotationSpeed,
                    0);
            }
        }
    }

    public void SelectExaminable(Examinable examinable) {
        currentSelectedExaminable = examinable;
    }

    public void DeleteExaminable() {
        if (currentSelectedExaminable != null) {
            Destroy(currentSelectedExaminable.gameObject);
            currentSelectedExaminable = null;
        }
    }

    public void Examine(Examinable examinable) {
        if (examinable == null)
        examinable = currentSelectedExaminable;

        if (examinable == null)
            return;

        currentExaminable = examinable;
        originalPosition = currentExaminable.transform.position;
        originalRotation = currentExaminable.transform.rotation;
        originalScale = currentExaminable.transform.localScale;
        originalParent = currentExaminable.transform.parent;

        currentExaminable.transform.position = examineTarget.position;
        currentExaminable.transform.rotation = examineTarget.rotation;


        currentExaminable.transform.SetParent(examineTarget);

        if (UIManager.instance != null)
        {
            UIManager.instance.ExamineSelected();
        }

        model = currentExaminable.transform.GetChild(0);
        originalScale = model.localScale;

        Vector3 examineScale = originalScale * currentExaminable.examineScaleOffset;
        model.localScale = examineScale;
    }

    public void Unexamine() {
        if (UIManager.instance != null)
        {
            UIManager.instance.UnexamineSelected();
        }
        currentExaminable.transform.SetParent(originalParent, true);
        currentExaminable.transform.position = originalPosition; 
        currentExaminable.transform.rotation = originalRotation;
        model.localScale = originalScale;
        currentExaminable = null;
    }
}

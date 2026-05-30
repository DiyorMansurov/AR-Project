using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    private void Awake() {
        if (instance == null) {
            instance = this;
        } else {
            Destroy(gameObject);
        }
    }

    [SerializeField] private GameObject selectedBtns;
    [SerializeField] private GameObject examineBtn;
    [SerializeField] private GameObject unexamineBtn;

    public void ShowSelectedBtns()
    {
        selectedBtns.SetActive(true);
    }

    public void HideSelectedBtns()
    {
        selectedBtns.SetActive(false);
    }

    public void ExamineSelected() {
        if (examineBtn == null || unexamineBtn == null) {
            return;
        }
        examineBtn.SetActive(false);
        unexamineBtn.SetActive(true);
    }

    public void UnexamineSelected() {
        if (examineBtn == null || unexamineBtn == null) {
            return;
        }
        examineBtn.SetActive(true);
        unexamineBtn.SetActive(false);
    }
}

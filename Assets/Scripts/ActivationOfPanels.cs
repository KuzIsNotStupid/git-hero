using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivationOfPanels : MonoBehaviour
{
    public GameObject actPanel;
    public GameObject disActPanel;

    public GameObject arrowButton1;
    public GameObject arrowButton2;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            DisActivationPanel();
        }
    }

    public void ActivationPanel()
    {
        disActPanel.SetActive(true);
        arrowButton1.SetActive(false);
    }

    public void ActivationAndDisactivationPanel()
    {
        actPanel.SetActive(false);
        disActPanel.SetActive(true);
        arrowButton1.SetActive(false);
        arrowButton2.SetActive(true);
    }

    public void DisActivationPanel()
    {
        actPanel.SetActive(false);
    }
}

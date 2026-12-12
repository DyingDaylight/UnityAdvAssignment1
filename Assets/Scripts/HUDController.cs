using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private GameObject popUpPanel;
    [SerializeField] private TMP_Text textView;
    [SerializeField] private int popUpDuration;
    [SerializeField] private AgentController agent1;
    [SerializeField] private AgentController agent2;

    private void OnEnable()
    {
        if (agent1 != null)
            agent1.OnDestinationReached += ShowPopup;
        if (agent2 != null)
            agent2.OnDestinationReached += ShowPopup;
    }

    private void OnDisable()
    {
        if (agent1 != null)
            agent1.OnDestinationReached -= ShowPopup;
        if (agent2 != null)
            agent2.OnDestinationReached -= ShowPopup;
    }

    private void Start()
    {
        popUpPanel.SetActive(false);
    }

    private void ShowPopup(string agentName)
    {
        Debug.Log("ShowPopup");
        textView.text = $"{agentName} reached destination!";
        popUpPanel.SetActive(true);
        StartCoroutine(HidePopup());
    }

    private IEnumerator HidePopup()
    {
        yield return new WaitForSeconds(popUpDuration);
        popUpPanel.SetActive(false);
    }
}

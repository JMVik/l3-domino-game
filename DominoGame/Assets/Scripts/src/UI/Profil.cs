using UnityEngine;
using UnityEngine.UI;

public class Profil : MonoBehaviour
{
    [SerializeField] private Button profilButton;
    [SerializeField] private GameObject profilPanel;

    [SerializeField] private Button statsButton;
    [SerializeField] private GameObject statsPanel;

    [SerializeField] private Button friendsButton;
    [SerializeField] private GameObject friendsPanel;

    [SerializeField] private Button historyButton;
    [SerializeField] private GameObject historyPanel;

    private void OnEnable()
    {
        profilButton.onClick.AddListener(InformationButtonCallback);
        statsButton.onClick.AddListener(StatsButtonCallback);
        friendsButton.onClick.AddListener(FriendsButtonCallback);
        historyButton.onClick.AddListener(HistoryButtonCallback);
    }

    private void OnDisable()
    {
        profilButton.onClick.RemoveListener(InformationButtonCallback);
        statsButton.onClick.RemoveListener(StatsButtonCallback);
        friendsButton.onClick.RemoveListener(FriendsButtonCallback);
        historyButton.onClick.RemoveListener(HistoryButtonCallback);
    }

    public void InformationButtonCallback()
    {
        SetNotInteractable(profilButton);
        SetActive(profilPanel);
    }

    public void StatsButtonCallback()
    {
        SetNotInteractable(statsButton);
        SetActive(statsPanel);
    }

    public void FriendsButtonCallback()
    {
        SetNotInteractable(friendsButton);
        SetActive(friendsPanel);
    }

    public void HistoryButtonCallback()
    {
        SetNotInteractable(historyButton);
        SetActive(historyPanel);
    }

    private void SetNotInteractable(Button button)
    {
        button.interactable = false;
        if (button != profilButton) profilButton.interactable = true;
        if (button != statsButton) statsButton.interactable = true;
        if (button != friendsButton) friendsButton.interactable = true;
        if (button != historyButton) historyButton.interactable = true;
    }

    private void SetActive(GameObject go)
    {
        go.SetActive(true);
        if (go != profilPanel) profilPanel.SetActive(false);
        if (go != statsPanel) statsPanel.SetActive(false);
        if (go != friendsPanel) friendsPanel.SetActive(false);
        if (go != historyPanel) historyPanel.SetActive(false);
    }
}

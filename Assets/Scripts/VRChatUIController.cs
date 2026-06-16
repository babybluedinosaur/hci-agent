using UnityEngine;
using UnityEngine.UI;

public class VRChatUiController : MonoBehaviour
{
    [Header("VR UI Komponenten")]
    [SerializeField] private GameObject chatContentPanel;
    [SerializeField] private GameObject openIcon;        
    [SerializeField] private GameObject closeIcon;       

    private bool isChatOpen = true;

    void Start()
    {
        isChatOpen = true;
        RefreshVRUI();
    }

    public void ToggleChatVR()
    {
        isChatOpen = !isChatOpen;
        RefreshVRUI();
    }

    private void RefreshVRUI()
    {
        if (chatContentPanel != null)
        {
            chatContentPanel.SetActive(isChatOpen);
        }

        if (openIcon != null && closeIcon != null)
        {
            openIcon.SetActive(!isChatOpen);
            closeIcon.SetActive(isChatOpen);
        }
    }
}
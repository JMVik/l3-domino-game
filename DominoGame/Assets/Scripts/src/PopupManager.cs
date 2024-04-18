using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.src
{
    public class PopupManager : MonoBehaviour
    {
        private const float delayBeforeClosing = 3f;
        public GameObject MessagePanel;
        public TMP_Text MessageText;
        public Image WhiteLine;

        private Coroutine autoClose;

        public void ShowMessage(string message, Color messageColor)
        {
            MessagePanel.SetActive(true);
            MessageText.color = messageColor;
            MessageText.text = message;

            autoClose = StartCoroutine(AutoClosePopup(delayBeforeClosing));

            WhiteLine.fillAmount = 1f;
        }

        private IEnumerator AutoClosePopup(float delay)
        {
            yield return new WaitForSeconds(delay);
            ClosePopup();
        }

        private void ClosePopup()
        {
            MessagePanel.SetActive(false);
        }

        void Update()
        {
            if (autoClose != null && MessagePanel.activeSelf)
            {
                WhiteLine.fillAmount -= (Time.deltaTime / delayBeforeClosing);
            }
        }
    }
}

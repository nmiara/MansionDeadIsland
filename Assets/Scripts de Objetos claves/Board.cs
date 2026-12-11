using UnityEngine;
using UnityEngine.UI;

public class Board : MonoBehaviour, I_Interactable
{
    [TextArea(3, 6)]
    [SerializeField] private string letterMessage;
    [SerializeField] private float showTime = 3f;
    [SerializeField] private GameObject doorToOpen;

    public void Interact()
    {
        if (!string.IsNullOrEmpty(letterMessage) && LettersManager.Instance != null)
        {
            LettersManager.Instance.ShowLetter(letterMessage, showTime);
        }

        gameObject.SetActive(false);

        if (doorToOpen != null)
        {
            doorToOpen.SetActive(false);
        }
    }
}

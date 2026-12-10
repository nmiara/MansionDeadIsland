using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class LettersManager : MonoBehaviour
{
    public static LettersManager Instance;
    [SerializeField] private UnityEngine.UI.Image letterBackground;
    [SerializeField] private TextMeshProUGUI letterText;

    private Coroutine hideCoroutine;

    private void Awake()
    {
       Instance = this;
        if (letterBackground != null)
            letterBackground.gameObject.SetActive(false);
    }

    public void ShowLetter(string message, float duration)
    {
        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        letterText.text = message;
        letterBackground.gameObject.SetActive(true);

        if (duration > 0f)
            hideCoroutine = StartCoroutine(HideAfterTime(duration));
    }

    public void HideLetter()
    {
        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        letterBackground.gameObject.SetActive(false);
    }

    private IEnumerator HideAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        letterBackground.gameObject.SetActive(false);
    }
}

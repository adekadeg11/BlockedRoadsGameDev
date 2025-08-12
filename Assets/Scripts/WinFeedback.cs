using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class WinFeedback : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] CanvasGroup winPanel;      // a panel that fades in
    [SerializeField] float fadeDuration = 0.35f;

    void Awake()
    {
        if (winPanel) { winPanel.alpha = 0f; winPanel.interactable = false; winPanel.blocksRaycasts = false; }
    }

    public void ShowWin(Vector3 fxPosition)
    {
        StartCoroutine(CoShowWin(fxPosition));
    }

    IEnumerator CoShowWin(Vector3 fxPos)
    {

        // Fade in UI
        if (winPanel)
        {
            winPanel.blocksRaycasts = true; winPanel.interactable = true;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeDuration);
                winPanel.alpha = Mathf.SmoothStep(0f, 1f, t);
                yield return null;
            }
            winPanel.alpha = 1f;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

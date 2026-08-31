using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MessageWindowManager : MonoBehaviour
{
    public static MessageWindowManager Instance { get; private set; }

    [SerializeField] GameObject windowRoot;
    [SerializeField] TextMeshProUGUI titleTxt;
    [SerializeField] TextMeshProUGUI messageTxt;

    readonly Queue<(string title, string message)> queue = new();
    bool isShowing;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        windowRoot.SetActive(false);
    }

    public void Show(string message) => Show("", message);

    public void Show(string title, string message)
    {
        queue.Enqueue((title, message));

        if (!isShowing)
            ShowNext();
    }

    public void ShowNext()
    {
        if (queue.Count == 0)
        {
            isShowing = false;
            windowRoot.SetActive(false);
            return;
        }

        isShowing = true;
        var (title, message) = queue.Dequeue();

        titleTxt.gameObject.SetActive(!string.IsNullOrEmpty(title));
        titleTxt.text = title;
        messageTxt.text = message;

        windowRoot.SetActive(true);
    }
}

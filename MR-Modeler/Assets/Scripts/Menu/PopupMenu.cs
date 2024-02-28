using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupMenu : MonoBehaviour
{
    static PopupMenu instance;
    PopupMenu() { instance = this; }

    private float lastMessageTime = -1;
    private readonly float showMessagTime = 7;
    private readonly float fadeoutTime = 3;
    private MessageType lastMessage = MessageType.Info;

    [SerializeField]
    Image image;

    [SerializeField]
    private TMP_Text Title;

    [SerializeField]
    private TMP_Text Message;

    public enum MessageType
    {
        Info,
        Error
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (lastMessageTime < Time.time - showMessagTime - fadeoutTime)
        {
            // Disable
            gameObject.SetActive(false);
            return;
        }
        if (lastMessageTime < Time.time - showMessagTime)
        {
            // slowly fade
            float fade = 1-(Time.time - lastMessageTime - showMessagTime) / (fadeoutTime);
            image.color = new Color(0, 0, 0, fade*0.7f+0.3f);
            return;
        }
        // Show message & wait
    }
    public static void SetMessege(string message, MessageType type = MessageType.Error)
    {
        instance.SetMessegeCanvas(message, type);
    }

    void SetMessegeCanvas(string message, MessageType type = MessageType.Error)
    {
        if(lastMessageTime < Time.deltaTime - showMessagTime - fadeoutTime 
            || lastMessage == MessageType.Info || type == MessageType.Error)
        {
            Title.SetText(type.ToString());
            Message.SetText(message);
            lastMessage = type;
            lastMessageTime = Time.time;
            image.color = new Color(0, 0, 0, 1);
            gameObject.SetActive(true);
            if(type == MessageType.Error)
            {
                AudioHelper.PlayStop();
            }
        }
    }
}

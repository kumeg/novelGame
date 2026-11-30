using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class TextChange : MonoBehaviour
{
    public TextMeshProUGUI name;
    public TextMeshProUGUI text;
    public TextData[] textdatas = new TextData[1];
    private int[] num = new int[2];
    
    private float interval = 0.05f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        num[0] = 0;
    num[1] = 0;
    }

    // Update is called once per frame
    void Update()
    {
      if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("クリックされました");
            /* text.text =textdatas.texts[num]; */
            /* string[] parts = textdatas[num[0]].texts[num[1]].Split(':');
            name.text = parts[0];
            StartCoroutine(ShowText(parts[1]));
            num[1]++; */
            textChange();
        }  
    }

    private void textChange()
    {
        if(textdatas[num[0]].texts.Length == num[1])
        {
            num[0]++;
            num[1] = 0;
        }
        string[] parts = textdatas[num[0]].texts[num[1]].Split(':');
        name.text = parts[0];
        StartCoroutine(ShowText(parts[1]));
        num[1]++;
    }
    IEnumerator ShowText(string texts)
    {
        text.text = texts;
        text.maxVisibleCharacters = 0;

        for (int i = 0; i < texts.Length; i++)
        {
            text.maxVisibleCharacters = i + 1;

            yield return new WaitForSeconds(interval);
        }
    }
}

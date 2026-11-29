using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class TextChange : MonoBehaviour
{
    public TextMeshProUGUI name;
    public TextMeshProUGUI text;
    public TextData textdatas;
    private int num = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("クリックされました");
            text.text =textdatas.texts[num];
            num++;
        }  
    }
}

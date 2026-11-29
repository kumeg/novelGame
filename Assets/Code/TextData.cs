using UnityEngine;

[CreateAssetMenu(fileName = "TextData", menuName = "Game/TextData")]
public class TextData : ScriptableObject
{
    [TextArea(5, 20)]
    public string[] texts = new string[2];
}



    

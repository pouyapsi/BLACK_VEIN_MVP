using UnityEngine;

[CreateAssetMenu(fileName = "BV_StoryFile", menuName = "BLACK VEIN/Story File")]
public class BVStoryFileData : ScriptableObject
{
    [Header("Identity")]
    public string fileId = "FILE_001";
    public string title = "Untitled File";
    public string author = "";

    [Header("Content")]
    [TextArea(5, 16)] public string body = "File content...";
}

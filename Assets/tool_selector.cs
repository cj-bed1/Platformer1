using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class tool_selector : MonoBehaviour
{
    public hook_script hook;
    public enum Tool
    {
        Grapple,
        Blink
    }

    public Tool CurrentTool = Tool.Grapple;
    void Update()
    {
        var kb = Keyboard.current;
        if (kb.qKey.wasPressedThisFrame)
        {
            ToolSwitch();
        }
    }

    public void ToolSwitch()
    {
        if (CurrentTool == Tool.Grapple)
        {
            hook.ForceRelease();
            CurrentTool = Tool.Blink;
        } else
        {
            CurrentTool = Tool.Grapple;
        }
    }

    public int debugFontsize = 64;
    public Color debugColor = Color.white;
    void OnGUI()
    {
        string text = "Tool: " + CurrentTool;

        GUIStyle style = new GUIStyle();
        style.fontSize = debugFontsize;
        style.normal.textColor = debugColor;
        style.padding = new RectOffset(10, 10, 6, 6);

        Vector2 size = style.CalcSize(new GUIContent(text));
        Rect rect = new Rect(10, 10, size.x, size.y);

        GUI.color = new Color(0, 0, 0, 0.7f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.Label(rect, text, style);
        

    }
}

using UnityEngine;

public static class Zoom
{
    private const float m_windowTabHeight = 22f;
    private static Matrix4x4 m_previousMatrix;

    public static Rect Begin(float zoomScale, Rect windowRect)
    {
        GUI.EndGroup();

        var mousePos = Event.current != null ? Event.current.mousePosition : Vector2.zero;
        var clippedArea = windowRect.ScaleSizeBy(1f / zoomScale, mousePos);
        clippedArea.y += m_windowTabHeight;
        
        GUI.BeginGroup(clippedArea);
        
        m_previousMatrix = GUI.matrix;
        var matrixTranslation = Matrix4x4.TRS(mousePos, Quaternion.identity, Vector3.one);
        var matrixScale = Matrix4x4.Scale(new Vector3(zoomScale, zoomScale, 1f));
        GUI.matrix = GUI.matrix * matrixTranslation * matrixScale * matrixTranslation.inverse;

        return clippedArea;
    }

    public static void End()
    {
        GUI.matrix = m_previousMatrix;
        GUI.EndGroup();
        GUI.BeginGroup(new Rect(0f, m_windowTabHeight, Screen.width, Screen.height));
    }
}

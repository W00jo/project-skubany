using UnityEngine;

public class LineConnectionColorsData
{
    private readonly Color defaultColor;
    private readonly Color[] lineColors;

    public LineConnectionColorsData(Color defaultColor, params Color[] lineColors)
    {
        this.defaultColor = defaultColor;
        this.lineColors = lineColors;
    }

    public Color GetLineColor(int connectionIndex)
    {
        return connectionIndex >= lineColors.Length ? 
            defaultColor : 
            lineColors[connectionIndex];
    }
}

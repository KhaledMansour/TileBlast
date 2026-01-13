using UnityEngine;

[System.Serializable]
public enum WaterColor
{
	Red,
	Blue,
	Green,
	Yellow,
	Purple,
	Pink,
	Orange,
	Brown,
	White,
	Clear
}

[System.Serializable]
public class WaterColorData
{
	public WaterColor color;
	public Color unityColor;
	public string colorName;

	public WaterColorData(WaterColor color, Color unityColor, string colorName)
	{
		this.color = color;
		this.unityColor = unityColor;
		this.colorName = colorName;
	}
}

public static class WaterColorHelper
{
	public static Color GetUnityColor(WaterColor waterColor)
	{
		switch (waterColor)
		{
			case WaterColor.Red:
				return new Color(1f, 0.2f, 0.2f, 1f);
			case WaterColor.Blue:
				return new Color(0.2f, 0.4f, 1f, 1f);
			case WaterColor.Green:
				return new Color(0.2f, 0.8f, 0.3f, 1f);
			case WaterColor.Yellow:
				return new Color(1f, 0.9f, 0.2f, 1f);
			case WaterColor.Purple:
				return new Color(0.7f, 0.3f, 1f, 1f);
			case WaterColor.Pink:
				return new Color(1f, 0.4f, 0.8f, 1f);
			case WaterColor.Orange:
				return new Color(1f, 0.6f, 0.2f, 1f);
			case WaterColor.Brown:
				return new Color(0.6f, 0.4f, 0.2f, 1f);
			case WaterColor.White:
				return new Color(1f, 1f, 1f, 1f);
			case WaterColor.Clear:
				return new Color(1f, 1f, 1f, 0.3f);
			default:
				return Color.white;
		}
	}
}

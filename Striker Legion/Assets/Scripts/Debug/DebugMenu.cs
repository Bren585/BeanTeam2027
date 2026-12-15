using System.Collections.Generic;
using UnityEngine;

public interface IDebugGuiSection
{
	string Title { get; }
	void DrawSectionContent();
}

public class DebugMenu : MonoBehaviour
{
	public static DebugMenu Instance { get; private set; }


	[SerializeField, InspectorName("初期位置")] private Vector2 startPos = new Vector2(16, 16);
	[SerializeField, InspectorName("高さの係数"), Min(0.1f)] private float sizeFactor = 1.0f;
	[SerializeField, InspectorName("広さ")] private float width = 360f;
	[SerializeField, InspectorName("間隔")] private float spacing = 12f;
	[SerializeField, InspectorName("デフォルトの高さ")] private float defaultSectionHeight = 160f;

	private readonly List<IDebugGuiSection> sections = new List<IDebugGuiSection>();
	private readonly Dictionary<IDebugGuiSection, float> measuredHeights = new Dictionary<IDebugGuiSection, float>();

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	public static void RegisterSection(IDebugGuiSection section)
	{
		if (section == null) return;

		var layout = GetOrFindInstance();
		if (layout != null && !layout.sections.Contains(section))
		{
			layout.sections.Add(section);
		}
	}

	public static void UnregisterSection(IDebugGuiSection section)
	{
		if (section == null) return;

		if (Instance != null)
		{
			Instance.sections.Remove(section);
			Instance.measuredHeights.Remove(section);
		}
	}

	private static DebugMenu GetOrFindInstance()
	{
		if (Instance != null) return Instance;

		Instance = FindAnyObjectByType<DebugMenu>();
		return Instance;
	}

#if UNITY_EDITOR || DEBUG
	private void OnGUI()
	{
		float currentY = startPos.y;

		foreach (var section in sections)
		{
			if (section == null) continue;

			float areaHeight = measuredHeights.TryGetValue(section, out float h) && h > 0f
				? h
				: defaultSectionHeight;

			areaHeight *= sizeFactor;
			Rect areaRect = new Rect(startPos.x, currentY, width, areaHeight);
			GUILayout.BeginArea(areaRect, section.Title, GUI.skin.window);

			// ウィンドウタイトル分＋上下余白を含めた中身を計測
			Rect contentStart = GUILayoutUtility.GetRect(0, 0, GUILayout.ExpandWidth(true));
			section.DrawSectionContent();
			Rect contentEnd = GUILayoutUtility.GetRect(0, 0, GUILayout.ExpandWidth(true));

			if (Event.current.type == EventType.Repaint)
			{
				float innerHeight = contentEnd.yMax - contentStart.yMin;
				// ウィンドウ枠の上部余白・下部パディング分を加算
				measuredHeights[section] = Mathf.Max(40f, innerHeight + 36f);
			}

			GUILayout.EndArea();

			currentY += areaHeight + spacing;
		}
	}
#endif
}

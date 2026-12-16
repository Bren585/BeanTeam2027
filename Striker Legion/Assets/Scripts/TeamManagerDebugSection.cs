using UnityEngine;

[RequireComponent(typeof(TeamManager))]
public class TeamManagerDebugSection : MonoBehaviour, IDebugGuiSection
{
	TeamManager teamManager;

	public string Title => "Animation Debug";
	public float Height => 90f;

	private void Awake()
	{
		teamManager = GetComponent<TeamManager>();
	}

	private void OnEnable()
	{
		DebugMenu.RegisterSection(this);
	}

	private void OnDisable()
	{
		DebugMenu.UnregisterSection(this);
	}

	private GUIStyle bigButtonStyle;

	private GUIStyle GetBigButtonStyle()
	{
		if (bigButtonStyle == null)
		{
			bigButtonStyle = new GUIStyle(GUI.skin.button)
			{
				fontSize = 18,
				fixedHeight = 52
			};
			bigButtonStyle.padding = new RectOffset(16, 16, 10, 10);
		}

		return bigButtonStyle;
	}

	public void DrawSectionContent()
	{
		teamManager.DebugSection(GetBigButtonStyle());
	}
}
using UnityEngine;

public class GoalCollisionEvent : MonoBehaviour
{
	CharacterTeam team;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
		team = gameObject.tag == "Player" ? CharacterTeam.Player : CharacterTeam.Enemy;
		//team = LayerMask.LayerToName(gameObject.layer) == "Player" ? CharacterTeam.Player : CharacterTeam.Enemy;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	// 衝突が始まった瞬間
	public void OnTriggerEnter(Collider collider)
	{
		Debug.Log("ゴール衝突報告 衝突タグ:"+ collider.gameObject.tag);
		// 相手のタグで判定する場合
		if (collider.gameObject.CompareTag("Ball"))
		{
			//MatchManager.Instance.GoalEvent(team);

			// ボールの持ち主のタグがキャラクターなら飛ばす
			if(MatchManager.Instance.CurrentBallHolder != null)
			{
				if (MatchManager.Instance.CurrentBallHolder.tag == "Character")
					return;
			}

			GameResultManager.ScoreSide scoreSide = team == CharacterTeam.Player ? GameResultManager.ScoreSide.Enemy : GameResultManager.ScoreSide.Player;
			GameResultManager.instance.AddScore(scoreSide, name);

			Debug.Log("Goal " + scoreSide);
		}
	}
}

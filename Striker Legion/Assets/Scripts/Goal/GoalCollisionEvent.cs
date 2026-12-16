using UnityEngine;

public class GoalCollisionEvent : MonoBehaviour
{
	CharacterTeam team;
	[SerializeField] Unity.Behavior.EventChannel onGoalEvent;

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
		Debug.Log("ゴール衝突報告 衝突タグ:" + collider.gameObject.tag);
		// ゴール処理が有効かを判定する
		if (!IsGoalCollision(collider, out string ballHolderName))
			return;

		// ゴールイベント
		GoalEvent(ballHolderName);
	}

	bool IsGoalCollision(Collider collider, out string name)
	{
		name = string.Empty;
		// 相手のタグで判定する場合
		if (!collider.gameObject.CompareTag("Ball"))
			return false;

		// ボールの持ち主のタグがキャラクターなら飛ばす
		if (MatchManager.Instance.CurrentBallHolder != null)
		{
			// ボールの持ち主がキャラクターでない場合はゴール判定をする(AimMakerなどの場合)
			if (MatchManager.Instance.CurrentBallHolder.tag != "Character")
				return true;

			// ボールの持ち主のCharacterBaseを取得
			CharacterBase characterBase = MatchManager.Instance.CurrentBallHolder.GetComponent<CharacterBase>();

			// キーパーがボールをキャッチした場合はゴール判定をしない
			if (characterBase.IsKeeperCatch)
				return false;

			// ボールの持ち主の名前を取得
			name = characterBase.name;
			return true;
			
		}
		return true;
	}

	void GoalEvent(string ballHolderName)
	{
		// スコアが加算されるチーム
		GameResultManager.ScoreSide scoreSide = team == CharacterTeam.Player ? GameResultManager.ScoreSide.Enemy : GameResultManager.ScoreSide.Player;

		// ゴールしたキャラクターの名前がある場合、GameResultManagerに渡す
		if (ballHolderName != string.Empty)
			GameResultManager.instance.SetShooterName(ballHolderName);
		// スコアの加算
		GameResultManager.instance.AddScore(scoreSide, name);

		// ゴールイベントの発火
		onGoalEvent.SendEventMessage();

		// MatchManager側の処理
		MatchManager.Instance.StartGoalEvent(team == CharacterTeam.Player ? CharacterTeam.Enemy : CharacterTeam.Player);
		//MatchManager.Instance.GoalEvent(team == CharacterTeam.Player ? CharacterTeam.Enemy : CharacterTeam.Player);

		Debug.Log("Goal " + scoreSide);
	}
}

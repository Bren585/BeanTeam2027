using System;
using System.Collections.Generic;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class MatchManager : MonoBehaviour
{
	public static MatchManager Instance { get; private set; }

	// プレイヤー陣営のチーム
	private TeamManager PlayerTeam;
	// 敵陣営のチーム
	private TeamManager EnemyTeam;

	[SerializeField] private TeamHandoff teamHandoff;
	[SerializeField] private GameObject characterPrefab;

	// プレイヤー側のゴール
	public Transform PlayerGoal { get; private set; }
	// 敵側のゴール
	public Transform EnemyGoal { get; private set; }

	//　ゲームバール
	[SerializeField] GameBall gameBall;

	// ゲームクロック
    float gametimer;

    // GoalEvent()を実行させるフラグとゴールしたチームを保持する変数
    public bool isRuningGoalEvent = false;
	public CharacterTeam? goalTeam = null;



    //　スコアボード
    private Dictionary<CharacterTeam, int> scores;

	public Dictionary<CharacterTeam, int> Score => scores;

    // ボールを持っているキャラをマネージャーで集約して保持すると超軽量化できる
    //private CharacterBase currentBallHolder;
    public CharacterBase CurrentBallHolder => gameBall.GetOwner() as CharacterBase;

	private PitchEvaluator pitchEvaluator;

	public Transform BallTransform => gameBall.transform;

	public Transform GetGoal(CharacterTeam team) { return (team == CharacterTeam.Player) ? PlayerGoal : EnemyGoal; }




	private void Awake()
	{
		// シングルトンのチェック
		if (Instance != null && Instance != this)
		{
			Debug.Log("MatchManagerのインスタンスチェック");
			Destroy(gameObject);
			return;
		}

		Instance = this;		
	}

	private void Start()
	{

		InitializeTeams();
		// 初期化処理
		Initialize();

		ResetForKickoff(CharacterTeam.Player);

		//UpdateBallHolder();
		SkillBar.instance.RegisterTeam(CharacterTeam.Player);
		SkillBar.instance.RegisterTeam(CharacterTeam.Enemy);


		PitchEvaluatorRegister(PlayerTeam.teamObjects);
		PitchEvaluatorRegister(EnemyTeam.teamObjects);
	}

    void Update()
    {
		// ボールが誰が持っているか検索する
		// UpdateBallHolder();

		//ResetForKickoff(CharacterTeam.Player);
		if (isRuningGoalEvent)
		{
			StartCoroutine(GoalEvent(goalTeam.Value));
        }

    }


    void Initialize()
	{
		Debug.Log("マッチマネージャーの初期化");
		// ゴールオブジェクトを検索する
		GameObject[] goalObjects = GameObject.FindGameObjectsWithTag("Goal");

		if (goalObjects.Length <= 0)
			Debug.Log("ゴールオブジェクトの取得に失敗");

		// ゴールの姿勢情報を保存する
		foreach(GameObject goalObject in goalObjects)
		{
			if (goalObject.name.StartsWith("Player"))
			//if (LayerMask.LayerToName(goalObject.layer) == "Player")
				PlayerGoal = goalObject.transform;
			else
				EnemyGoal = goalObject.transform;
		}

		//BallTransform = GameObject.FindGameObjectWithTag("Ball").transform;

		// このオブジェクトについているコンポーネントを保存
		pitchEvaluator = gameObject.GetComponentInChildren<PitchEvaluator>();

		//SkillBar.instance = new SkillBar();


		scores = new Dictionary<CharacterTeam, int>();
		scores[CharacterTeam.Player] = 0;
		scores[CharacterTeam.Enemy]	= 0;
    }


	

	// ゲームボールのGetOwnerに変更
	//
	//// ボールを持っているキャラクターを検索する
	//void UpdateBallHolder()
	//{
	//	if (PlayerTeam == null || EnemyTeam == null)
	//		return;

	//	if (PlayerTeam.teamObjects == null || EnemyTeam.teamObjects == null)
	//		return;

	//	//if(currentBallHolder)
	//	//Debug.Log("今ボールを持っているキャラのチーム番号:"+currentBallHolder.team);

	//	foreach (CharacterBase c in PlayerTeam.teamObjects)
	//	{
	//		if (!c.hasBall)
	//			continue;

	//		if (currentBallHolder == c)
	//			return;

	//		Debug.Log("Playerチームがボールを持った");

	//		currentBallHolder = c;
	//		return;
	//	}
	//	foreach (CharacterBase c in EnemyTeam.teamObjects)
	//	{
	//		if (!c.hasBall)
	//			continue;

	//		if (currentBallHolder == c)
	//			return;
	//		Debug.Log("Enemyチームがボールを持った");
	//		currentBallHolder = c;
	//		return;
	//	}
	//	//Debug.Log("だれもボールを持っていない");
	//}

	void InitializeTeams()
	{
#if false
		if (PlayerTeam == null)
		{
			Debug.Log("プレイヤーチームが未登録");
			return;
		}
		if(EnemyTeam == null)
		{
			Debug.Log("エネミーチームが未登録");
			return;
		}
		if (PlayerTeam.teamObjects == null || EnemyTeam.teamObjects == null)
			return;
#endif

		// チームマネージャの取得
		TeamManager[] teamManagers = FindObjectsByType<TeamManager>();
		foreach(TeamManager team in teamManagers)
		{
			if (team.TeamType == CharacterTeam.Player)
				PlayerTeam = team;
			else
				EnemyTeam = team;
		}


        SpawnerLinkage[] player_respawners = GameObject.FindGameObjectWithTag("Respawn").transform.Find("Player").GetComponentsInChildren<SpawnerLinkage>();
        SpawnerLinkage[] enemy_respawners = GameObject.FindGameObjectWithTag("Respawn").transform.Find("Enemy").GetComponentsInChildren<SpawnerLinkage>();

		//bool hasBall = false;
        foreach (Character_Position role in Enum.GetValues(typeof(Character_Position)))
		{
			// Player Team
			if (teamHandoff.playerTeam.TryGetValue(role, out CharacterInfo playerInfo))
			{
				if (role == Character_Position.Keeper) { continue; }

				GameObject newCharacter = Instantiate(characterPrefab);
				newCharacter.transform.SetParent(PlayerTeam.transform);
				newCharacter.GetComponent<CharacterBase>().setInfo(playerInfo);
				newCharacter.name = "PlayerTeam" + role.ToString();
				newCharacter.GetComponent<CharacterBase>().SetTeam(CharacterTeam.Player);
				foreach (SpawnerLinkage spawner in player_respawners)
				{
					if ((int)(spawner.Role) == (int)(role))
					{
						spawner.character = newCharacter.GetComponent<CharacterBase>();
						break;
					}
				}

				if (role == Character_Position.Forward)
				{
					gameBall.SetOwner(newCharacter.GetComponent<CharacterBase>());
				}

				// 適当にボールを持たせる
				//if(!hasBall)
				//{
				//	gameBall.SetOwner(newCharacter.GetComponent<CharacterBase>());
				//	hasBall = true;
				//}
			}
			else
			{
				switch (role)
				{
					case Character_Position.None:
					case Character_Position.Other:
						break;
					default:
						Debug.Log("Missing Team Member!!!");
						throw new Exception("Team Creation Failed");
				}
			}

            // Enemy Team
            
            if (teamHandoff.enemyTeam.TryGetValue(role, out CharacterInfo enemyInfo))
            {
                GameObject newCharacter = Instantiate(characterPrefab);
                newCharacter.transform.SetParent(EnemyTeam.transform);
                newCharacter.GetComponent<CharacterBase>().setInfo(enemyInfo);
				newCharacter.name = "EnemyTeam" + role.ToString();
				newCharacter.GetComponent<CharacterBase>().SetTeam(CharacterTeam.Enemy);

				foreach (SpawnerLinkage spawner in enemy_respawners)
                {
                    if ((int)(spawner.Role) == (int)(role))
                    {
                        spawner.character = newCharacter.GetComponent<CharacterBase>();
                        break;
                    }
                }
            }
            else
            {
                switch (role)
                {
                    case Character_Position.None:
                    case Character_Position.Other:
                        break;
                    default:
                        Debug.Log("Missing Team Member!!!");
                        throw new Exception("Team Creation Failed");
                }
            }
        }

		PlayerTeam.Init();
		EnemyTeam.Init();
	}

    // ゴールしたら呼び出す関数：外部から呼び出される
    public void StartGoalEvent(CharacterTeam team)
	{
		isRuningGoalEvent = true;
		goalTeam = team;
    }

    // ゴールした際の処理：フラグによりUpdate()から呼び出される
    private IEnumerator GoalEvent(CharacterTeam team)
	{
		Debug.Log(team + "側のゴールにボールが入りました。");

		scores[team] += 1;

		yield return new WaitForSeconds(2.0f);

        // エネルギーを与える
        SkillBar.instance.GainForShoot(team);

		// キャラクターの座標などをリセットする
		ResetForKickoff(team == CharacterTeam.Player ? CharacterTeam.Enemy : CharacterTeam.Player);
		//ResetForKickoff(team);

		//ResetFlags
		isRuningGoalEvent = false;
        goalTeam = null;
    }

	// キックオフのために状況をリセットする
	private void ResetForKickoff(CharacterTeam team)
	{
		PlayerTeam.ResetInit();
		EnemyTeam.ResetInit();


		// プレイヤー側のゴールに入った場合
		if(team == CharacterTeam.Player)
		{
			//EnemyTeam.OrderLoseBall();	// 点をいれた側からボールを没収する
			PlayerTeam.OrderGetBall(gameBall);	// 点をいれられた側にボールを渡す。
		}
		else
		{
			//PlayerTeam.OrderLoseBall();
			EnemyTeam.OrderGetBall(gameBall);
		}
	}


	public CharacterBase GetAllyByRole(int teamNumber, CharacterRole role)
	{
		return GetAllyByRole((CharacterTeam)teamNumber, role);
	}

	public CharacterBase GetAllyByRole(CharacterTeam team, CharacterRole role)
	{
#if false
		// 味方のオブジェクトを取得する
		foreach (CharacterBase ally in GetTeamManager(team).teamObjects)
		{
			// キャラクターのコンポーネントをヌルチェック
			if (ally == null)
				continue;

			// ロールが指定したものかチェックする
			if (ally.CharacterRole == role)
				return ally;

		}
#endif
		return null;
	}

	public IReadOnlyList<CharacterBase> GetActiveCharacters(CharacterTeam team)
	{
		return GetTeamManager(team).GetActiveCharacters();
	}

	public Vector3 GetGoalPosition(int teamNumber)
	{
		return GetGoalPosition((CharacterTeam)teamNumber);
	}
	public Vector3 GetGoalPosition(CharacterTeam team)
	{
		return (team == CharacterTeam.Player) ? PlayerGoal.position : EnemyGoal.position;
	}

	private TeamManager GetTeamManager(CharacterTeam team)
	{
		if (team == PlayerTeam.TeamType)
			return PlayerTeam;
		else
			return EnemyTeam;
	}

	// GUIのデバッグ表示
	public void DebugGUI()
	{
		PlayerTeam.DebugGUI();
		EnemyTeam.DebugGUI();
	}

	

	public void RegisterTeam(TeamManager team)
	{
		if(team.TeamType == CharacterTeam.Player)
		{
			// チームが登録済みなら終了
			if (PlayerTeam != null)
			{
				Debug.Log("プレイヤーチームは登録済み");
				return;
			}
			PlayerTeam = team;

			if (team.teamObjects.Count <= 0)
				Debug.Log("プレイヤーチームオブジェクトが空");
			PitchEvaluatorRegister(team.teamObjects);
		}
		else
		{
			// チームが登録済みなら終了
			if (EnemyTeam != null)
			{
				Debug.Log("エネミーチームは登録済み");
				return;
			}
			EnemyTeam = team;
			if (team.teamObjects.Count <= 0)
				Debug.Log("エネミーチームオブジェクトが空");
			PitchEvaluatorRegister(team.teamObjects);
		}
	}

	// ------------------------ ピッチグリッド計算クラスの呼び出し関数 --------------------------
	void PitchEvaluatorRegister(List<CharacterBase> characters)
	{
		if (pitchEvaluator != null)
		{
			pitchEvaluator.RegisterCharacter(characters);
		}
		else
			Debug.Log("評価用コンポーネントがNull");
	}

	public void RegisterEvaluatorScore(CharacterPitchScore score)
	{
		if (pitchEvaluator != null)
		{
			pitchEvaluator.RegisterPitchScore(score);
		}
	}
}

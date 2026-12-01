using System;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UIElements;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "LateralTracking", story: "Lateral Tracking for Defense from [base] limit [xlimit] Horizontal Movement [Range]", category: "Action", id: "721bbfcceaace68933e314f2138c56a3")]
public partial class LateralTrackingAction : ActionBase
{
    [SerializeReference] public BlackboardVariable<PositioningName> Base;
    [SerializeReference] public BlackboardVariable<float> XLimit;
    [SerializeReference] public BlackboardVariable<float> Range;
    CharacterBase targetCharacter;

	// 横移動するかのフラグ
	bool isStrafe = false;

    float timer = 0.0f;

    protected override Status OnStart()
    {
		// 基底クラスの初期化
		if (base.OnStart() == Status.Failure)
			return Status.Failure;
		timer = 0.0f;

		// 今のボール保持者をターゲットとして保存
		targetCharacter = MatchManager.Instance.CurrentBallHolder;

        // 移動開始
        characterAIAgent.SteeringController.StartMove(SteeringMode.Arrive);

        characterAIAgent.DebugText.SetText("スペースを空けないように防衛");

        // 横移動をする
        //characterAIAgent.SetStrafe(true);

		return Status.Running;
    }

    protected override Status OnUpdate()
    {
        // ターゲットがボールを失うか手放したら失敗として終了
        if (targetCharacter == null) 
            return Status.Failure;
        if (!targetCharacter.hasBall)
            return Status.Failure;

		// ターゲットを更新
		Vector3 targetPosition = CalculateContainTargetPositionAndRotation();

		characterAIAgent.SetTargetPosition(targetPosition);
		if(isStrafe != IsStrafe(targetPosition))
		{
			isStrafe = !isStrafe;
			characterAIAgent.SetStrafe(isStrafe);
		}
		//characterAIAgent.SetTargetPosition(CalculateContainTargetPosition());

		// 横移動の場合、方向転換を行う
		if(isStrafe)
			// 方向転換
			GameObject.transform.rotation = RotateTowardsHorizontal(targetCharacter.transform.position);

		timer += Time.deltaTime;

        if (!characterAIAgent.SteeringController.IsMove)
            return Status.Success;

        if (timer > 1.0f)
            return Status.Success;

        return Status.Running;
    }

    protected override void OnEnd()
    {
        timer = 0.0f;
        // デフォルトに戻す
		characterAIAgent.SetStrafe(false);
	}

	public Vector3 CalculateContainTargetPositionAndRotation()
    {
		// このアクションを実行しているキャラの座標
		Vector3 basePosition = GameObject.transform.position;

		// 対象の座標
		Vector3 targetPosition = targetCharacter.transform.position;
		float targetZ = targetPosition.z;

		// 位置から敵へのベクトル
		Vector3 toEnemy = basePosition - targetPosition;

		// 対象の正面ベクトル
		Vector3 targetForward = targetCharacter.transform.forward;

		// 対象の正面ベクトルと、対象までのベクトルの内積を計算
		float dot = Vector3.Dot(targetForward, toEnemy);

        // 内積の結果を使って射影ベクトルを作る
        //Vector3 vec = targetForward * dot;
        Vector3 vec = targetForward * dot * 0.5f;

        Vector3 result = targetPosition + vec;

		result.z = characterAIAgent.BasePosition(Base.Value).z;
        result.x = Mathf.Clamp(result.x, -XLimit.Value, XLimit.Value);

		// 位置から計算した射影ベクトルを足した座標を返す
		return result;
	}

	// 対象の座標から一定距離以内で横移動する
	bool IsStrafe(Vector3 targetPosition)
	{
		return (GameObject.transform.position - targetPosition).magnitude < Range ? true : false;
	}

	public Quaternion RotateTowardsHorizontal(Vector3 targetPosition, float turnSpeedDegPerSec = 720f)
	{
		Vector3 direction = targetPosition - GameObject.transform.position;
		direction.y = 0f;

		if (direction.sqrMagnitude < 0.0001f) return GameObject.transform.rotation;

		Quaternion targetRotation = Quaternion.LookRotation(direction);
		return Quaternion.RotateTowards(
			GameObject.transform.rotation,
			targetRotation,
			turnSpeedDegPerSec * Time.deltaTime
		);
	}
}


using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveToFarPost", story: "Move to Far Post Action , Maximum random numbers x= [randMaxX] and z= [randMaxZ]", category: "Action", id: "990cd8901d9494a7ebea04dc596e9374")]
public partial class MoveToFarPostAction : ActionBase
{
    [SerializeReference] public BlackboardVariable<float> RandMaxX;
    [SerializeReference] public BlackboardVariable<float> RandMaxZ;
    Vector3 targetPosition;

    protected override Status OnStart()
    {
		// 基底クラスの初期化
		if (base.OnStart() == Status.Failure)
			return Status.Failure;

		if(MatchManager.Instance.CurrentBallHolder == null)
			return Status.Failure;

		// 目標地点を計算
		targetPosition = CalculateTargetPosition(MatchManager.Instance.CurrentBallHolder.transform.position);

		// ステアリング開始
		characterAIAgent.SetTargetPosition(targetPosition);
		characterAIAgent.SteeringController.StartMove(SteeringMode.Arrive);

		characterAIAgent.DebugText.SetText("遠い側のポストに移動");

		return Status.Running;
    }

    protected override Status OnUpdate()
    {
		if(!characterAIAgent.SteeringController.IsMove)
			return Status.Success;

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }

	// 目標地点を計算するメソッド
	Vector3 CalculateTargetPosition(Vector3 ballHolderPosition)
	{
		// ピッチの中心座標を取得
		Vector3 pitchCenter = MatchManager.Instance.PitchCenter;

		// オフェンスの基準点を取得
		Vector3 offenseBasePosition = characterAIAgent.BasePosition(PositioningName.Offense);

		// OffensiveMiddleの基準点を取得
		Vector3 middleOffenseBasePosition = characterAIAgent.BasePosition(PositioningName.OffensiveMiddle);

		// 計算する方向ベクトル
		Vector3 direction = Vector3.zero;

		// ボール保持者が中心線からどちら側にいるかを判定
		if(ballHolderPosition.x < pitchCenter.x)
		{
			// ボール保持者が左側にいる場合、右側の基準点を使用
			direction = Vector3.right;
		}
		else
		{
			// ボール保持者が右側にいる場合、左側の基準点を使用
			direction = Vector3.left;
		}

		// OffensiveMiddleの基準点からオフェンスの基準点までの距離を計算
		Vector3 length = middleOffenseBasePosition - offenseBasePosition;

		// 乱数を生成して目標地点に加算
		float randX = UnityEngine.Random.Range(-RandMaxX, RandMaxX);
		float randZ = UnityEngine.Random.Range(-RandMaxZ, RandMaxZ);

		// 計算して目標地点を返す
		return offenseBasePosition + direction * length.magnitude + new Vector3(randX, 0, randZ);
	}
}


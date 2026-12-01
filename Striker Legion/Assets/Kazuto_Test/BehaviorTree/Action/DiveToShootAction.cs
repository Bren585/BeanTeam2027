using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DiveToShoot", story: "Diving to block a shoot", category: "Action", id: "1dccd32527537dc8b545f13deba2ae87")]
// シュートを止めるために飛び込む
public partial class DiveToShootAction : ActionBase
{
    protected override Status OnStart()
    {
		if (base.OnStart() == Status.Failure)
			return Status.Failure;

		// ボールが飛んでいる状態でなければ失敗
		if (!MatchManager.Instance.IsBallinFlight)
			return Status.Failure;

		// 移動目標設定
		//characterAIAgent.SetTargetPosition(DiveTargetPosition(MatchManager.Instance.BallFlightDirection));
		characterAIAgent.Dive(DiveTargetPosition(MatchManager.Instance.BallFlightDirection));

		characterAIAgent.SetStrafe(true);
		// 移動開始処理
		//characterAIAgent.SteeringController.StartMove(SteeringMode.Simple);

		characterAIAgent.DebugText.SetText("キーパーの飛び込み");

		Debug.Log(GameObject.name + "飛び込み");

		characterAIAgent.SetKeeperActive(true);

		return Status.Running;
    }

    protected override Status OnUpdate()
    {
		// 移動終了で成功を返す
		//if (!characterAIAgent.SteeringController.IsMove)
		//	return Status.Success;

		//Debug.Log(GameObject.name + ":飛び込み更新");

		return Status.Running;
	}

    protected override void OnEnd()
    {
		characterAIAgent.SetStrafe(false);
		characterAIAgent.SetKeeperActive(false);
	}

	Vector3 DiveTargetPosition(Vector3 flightBallDirection)
	{
		if (MatchManager.Instance.BallTransform == null)
		{
			Debug.Log("飛び込み処理：ボールTransformがNull");
			return GameObject.transform.position;
		}
		// ボールの現在の座標
		Vector3 ballPosition = MatchManager.Instance.BallTransform.position;

		Vector3 dir = flightBallDirection.sqrMagnitude > 0.0001f
			? flightBallDirection.normalized
			: Vector3.zero;

		if (dir == Vector3.zero)
		{
			Debug.Log("飛び込み処理：flightBallDirectionが小さすぎる");
			return ballPosition;
		}
		Vector3 origin = ballPosition;
		Vector3 toSelf = GameObject.transform.position - origin;

		// ボールの進行直線上の投影距離（必要なら + leadDistance で少し先を予測）
		float projectedDist = Vector3.Dot(toSelf, dir);
		//projectedDist = Mathf.Max(0f, projectedDist); // ボールの現在位置より後ろにはしない例

		Vector3 closestPointOnLine = origin + dir * projectedDist;
		return closestPointOnLine;
	}
}


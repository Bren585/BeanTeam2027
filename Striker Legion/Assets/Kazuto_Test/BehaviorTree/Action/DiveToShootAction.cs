using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DiveToShoot", story: "Diving to block a shoot [EndTime]", category: "Action", id: "1dccd32527537dc8b545f13deba2ae87")]
// シュートを止めるために飛び込む
public partial class DiveToShootAction : ActionBase
{
	[SerializeReference] public BlackboardVariable<float> EndTime;

	float timer = 0.0f;

	float speedFactor = 1.0f;
	bool isMove = false;
	protected override Status OnStart()
    {
		if (base.OnStart() == Status.Failure)
			return Status.Failure;

		// ボールが飛んでいる状態でなければ失敗
		if (!MatchManager.Instance.IsBallinFlight)
			return Status.Failure;

		// 移動目標設定
		//characterAIAgent.KeeperDive(DiveTargetPosition(MatchManager.Instance.BallFlightDirection, 1.5f, 20.0f));
		Vector3 targetPosition = DiveTargetPosition(MatchManager.Instance.BallFlightDirection);
		characterAIAgent.KeeperDive(targetPosition, speedFactor);

		characterAIAgent.SetStrafe(true);
		// 移動開始処理
		//characterAIAgent.SteeringController.StartMove(SteeringMode.Simple);

		characterAIAgent.DebugText.SetText("キーパーの飛び込み");

		if (isMove)
		{
			characterAIAgent.SetTargetPosition(targetPosition);
			characterAIAgent.SteeringController.StartMove(SteeringMode.Arrive);
		}
		Debug.Log(GameObject.name + "飛び込み");

		timer = 0.0f;

		return Status.Running;
    }

    protected override Status OnUpdate()
    {
		// 移動終了で成功を返す
		//if (!characterAIAgent.SteeringController.IsMove)
		//	return Status.Success;

		//Debug.Log(GameObject.name + ":飛び込み更新");

		timer += Time.deltaTime;
		if (timer > EndTime)
			return Status.Success;

		return Status.Running;
	}

    protected override void OnEnd()
    {
		timer = 0.0f;
		characterAIAgent.SetStrafe(false);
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

		if(closestPointOnLine.y < GameObject.transform.position.y)
		{
			closestPointOnLine.y = GameObject.transform.position.y;
		}

		// TODO:投影距離が小さい場合、ボールとの距離が近いということで急がなければならないため、
		// スピードを上げるためにspeedFactorを増やす
		speedFactor = 0.95f;

		isMove = projectedDist < 0.7f;

		return closestPointOnLine;
	}

	Vector3 DiveTargetPosition(Vector3 flightBallDirection, float minLeadDistance, float maxDiveDistance = 5.0f)
	{
		Transform ballTransform = MatchManager.Instance != null
			? MatchManager.Instance.BallTransform
			: null;

		if (ballTransform == null)
		{
			Debug.Log("飛び込み処理：ボールTransformがNull");
			return GameObject.transform.position;
		}

		Vector3 ballPosition = ballTransform.position;

		if (flightBallDirection.sqrMagnitude <= 0.0001f)
		{
			Debug.Log("飛び込み処理：flightBallDirectionが小さすぎる");
			return ballPosition;
		}

		Vector3 dir = flightBallDirection.normalized;
		Vector3 selfPos = GameObject.transform.position;
		Vector3 toSelf = selfPos - ballPosition;

		// 内積が小さくても最低 minLeadDistance は進んだ軌道上の地点を狙う
		float projectedDist = Mathf.Max(minLeadDistance, Vector3.Dot(toSelf, dir));
		Vector3 targetPoint = ballPosition + dir * projectedDist;

		// 自機から遠すぎる座標になるのを防ぐ場合
		Vector3 toTarget = targetPoint - selfPos;
		if (toTarget.sqrMagnitude > maxDiveDistance * maxDiveDistance)
		{
			targetPoint = selfPos + toTarget.normalized * maxDiveDistance;
		}

		return targetPoint;
	}

}


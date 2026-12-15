using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait Shooting", story: "Wait Shooting", category: "Action", id: "a3a5a83f6356cd7fe40b974976bf69b4")]
public partial class WaitShootingAction : ActionBase
{

    protected override Status OnStart()
    {
        if (base.OnStart() == Status.Failure)
            return Status.Failure;

        if (MatchManager.Instance.CurrentBallHolder == null)
            return Status.Failure;

        // ボール保持者がシュート状態に入っていなかったら失敗
        if (!MatchManager.Instance.CurrentBallHolder.isShooting)
        {
            return Status.Failure;
        }
        characterAIAgent.DebugText.SetText("シュート待機中");

		characterAIAgent.SetStrafe(true);

        Debug.Log(GameObject.name + ": WaitShootingAction started. CurrentBallHolder is " + MatchManager.Instance.CurrentBallHolder.name);

		return Status.Running;
    }

    protected override Status OnUpdate()
    {
        // ボール保持者がいなくなれば、ボールを離した（シュートした）と判断する
        if (MatchManager.Instance.CurrentBallHolder == null)
            return Status.Success;

        // ボール保持者がシュート状態ではなくなっていたら（シュートしたら）成功
        if (!MatchManager.Instance.CurrentBallHolder.isShooting)
                return Status.Success;

		// 方向転換
		GameObject.transform.rotation = RotateTowardsHorizontal(MatchManager.Instance.BallTransform.position);

		return Status.Running;
    }

    protected override void OnEnd()
    {
		characterAIAgent.SetStrafe(false);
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


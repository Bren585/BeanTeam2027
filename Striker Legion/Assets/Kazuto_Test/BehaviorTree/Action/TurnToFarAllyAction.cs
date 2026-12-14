using System;
using TMPro;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Turn to Far Ally", story: "Takes [seconds] to Turn to Far Ally", category: "Action", id: "27a612d11e58393fdcf21bcfed94f2b3")]
public partial class TurnToFarAllyAction : ActionBase
{
	[SerializeReference] public BlackboardVariable<float> Seconds;

	Transform targetTransform;

	Quaternion startRotation;

	float timer = 0.0f;
	protected override Status OnStart()
    {
		// 基底クラスの初期化
		if (base.OnStart() == Status.Failure)
			return Status.Failure;
		float maxDistance = 0.0f;
		bool isSuccess = false;
		foreach (CharacterBase c in MatchManager.Instance.GetActiveCharacters(characterAIAgent.Team))
		{
			float dist = (GameObject.transform.position - c.transform.position).magnitude;

			if (c.gameObject == characterAIAgent.gameObject)
				continue;

			// 最も遠いものを選ぶ
			if (dist <= maxDistance)
				continue;

			maxDistance = dist;

			targetTransform = c.transform;
			isSuccess = true;
		}
		characterAIAgent.DebugText.SetText("最も遠い味方に方向転換,距離:" + maxDistance);
		// 近くに対象がいなければ、失敗
		if (!isSuccess)
			return Status.Failure;

		characterAIAgent.SteeringController.CancelMove();


		timer = 0.0f;

		startRotation = GameObject.transform.rotation;

		characterAIAgent.SetStrafe(true);

		return Status.Running;
    }

    protected override Status OnUpdate()
    {
#if true
		characterAIAgent.DebugText.SetText("最も近い味方に方向転換,係数:" + (timer / Seconds));

		if (Seconds > 0.0f)
			GameObject.transform.rotation = Quaternion.Lerp(startRotation, Quaternion.LookRotation((targetTransform.position - GameObject.transform.position), GameObject.transform.up), timer / Seconds);
		else
			GameObject.transform.rotation = Quaternion.LookRotation((GameObject.transform.position - targetTransform.position).normalized, Vector3.up);
#else
        //characterAIAgent.SetTargetPosition(TargetPosition());
		//GameObject.transform.rotation = Quaternion.Lerp(GameObject.transform.rotation, Quaternion.LookRotation((targetTransform.position - GameObject.transform.position), GameObject.transform.up), timer / Seconds);
        if(Quaternion.Dot(GameObject.transform.rotation, Quaternion.LookRotation((targetTransform.position - GameObject.transform.position), GameObject.transform.up)) > 0.7f)
		{
			return Status.Success;
		}
#endif

		timer += Time.deltaTime;
		if (timer >= Seconds)
		{
			timer = 0.0f;
			return Status.Success;
		}

		return Status.Running;
	}

    protected override void OnEnd()
    {
		characterAIAgent.SetStrafe(false);
    }
}


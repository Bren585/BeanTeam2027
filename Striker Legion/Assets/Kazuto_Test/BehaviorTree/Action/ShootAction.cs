using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Shoot", story: "Shoot To Goal", category: "Action", id: "798e82a05e8af16932bdd520544b352a")]
public partial class ShootAction : ActionBase
{

    protected override Status OnStart()
    {
		if (base.OnStart() == Status.Failure)
			return Status.Failure;
        // 行動をデバッグで表示
        if (characterAIAgent.IsShootable)
        {
            characterAIAgent.DebugText.SetText("シュートする");
            Debug.Log(GameObject.name + ": シュートする");
        }
        else
        {
            characterAIAgent.DebugText.SetText("シュート不可");
            Debug.Log(GameObject.name + ": シュート不可");
        }


		return Status.Running;
    }

    protected override Status OnUpdate()
    {
        characterAIAgent.Shoot();
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}


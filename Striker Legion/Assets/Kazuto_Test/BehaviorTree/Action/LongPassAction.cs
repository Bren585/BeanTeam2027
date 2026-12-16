using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Long Pass", story: "Long Pass", category: "Action", id: "8ebbd6c18532edf86c4081e6aa53c974")]
public partial class LongPassAction : ActionBase
{

    protected override Status OnStart()
    {
        if (base.OnStart() == Status.Failure)
            return Status.Failure;

		characterAIAgent.DebugText.SetText("ロングパスを実行");

		return Status.Running;
    }

    protected override Status OnUpdate()
    {
		if (!characterAIAgent.HasBall)
		{
			Debug.Log(GameObject.name + "パス前にボールロスト");
			return Status.Failure;
		}

        // ロングパス
		characterAIAgent.LongPass();

		return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}


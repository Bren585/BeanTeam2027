using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Enable Shoot", story: "Is [CharacterAiAgent] Enable Shoot", category: "Conditions", id: "f15ba646549ce91b7e03fb497bdc5420")]
public partial class EnableShootCondition : Condition
{
	[SerializeReference] public BlackboardVariable<CharacterAIAgent> CharacterAiAgent;
	public override bool IsTrue()
    {
        Debug.Log(GameObject.name + ":EnableShootCondition is" + CharacterAiAgent.Value.IsShootable);
		return CharacterAiAgent.Value.IsShootable;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}

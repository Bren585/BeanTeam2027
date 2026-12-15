using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Is Ball Enter Goal Erea", story: "Is Ball Enter Goal Erea [CharacterAi]", category: "Conditions", id: "737b4023c5f5616547c532ac8da7b733")]
public partial class IsBallEnterGoalEreaCondition : Condition
{
    [SerializeReference] public BlackboardVariable<CharacterAIAgent> CharacterAi;

    public override bool IsTrue()
    {
        bool isResult = MatchManager.Instance.IsBallEnterGoalErea(out CharacterTeam team);

        // ボールがゴールのエリアに入っていて尚且つ、そのゴールが自身のチームのゴールでTrue
        return (isResult && team == CharacterAi.Value.Team);

    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}

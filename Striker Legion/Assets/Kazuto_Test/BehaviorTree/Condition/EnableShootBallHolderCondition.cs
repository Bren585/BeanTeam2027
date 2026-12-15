using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Enable Shoot BallHolder", story: "Enable Shoot BallHolder", category: "Conditions", id: "32e883ea15aaf83478c6f5cf86444f05")]
public partial class EnableShootBallHolderCondition : Condition
{

    public override bool IsTrue()
    {
        if (MatchManager.Instance.CurrentBallHolder == null)
            return false;

        return MatchManager.Instance.CurrentBallHolder.isShooting;

    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}

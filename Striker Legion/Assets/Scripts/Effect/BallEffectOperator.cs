using UnityEngine;
using UnityEngine.VFX;

public class BallEffectOperator : MonoBehaviour
{

    [SerializeField] VisualEffect goalEffect;
    bool isGoalEffectPlaying = false;
    [SerializeField]private OnGoal onGoal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        goalEffect_Init();
    }

    // Update is called once per frame
    void Update()
    {
        goalEffect_Update();
    }


    private void goalEffect_Init()
    {
        goalEffect.Stop();
        isGoalEffectPlaying = false;

        onGoal.Event += OnGoalReceived;
    }

    private void goalEffect_Update()
    {
     }

    private void OnGoalReceived()
    {
         if (!isGoalEffectPlaying)
        {
            goalEffect.Play();
        }
    }
}

using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.InputSystem;

public class GoalPostEfffect : MonoBehaviour
{
    [SerializeField] ParticleSystem goalEffect;
    [SerializeField] OnGoal onGoal; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GoalEffect_Init();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GoalEffect_Init()
    {
        if (goalEffect == null)
            return;

        goalEffect.Stop();
        onGoal.Event += OnGoalReceived;
    }

    private void OnGoalReceived()
    {
        if (goalEffect == null)
            return;

        goalEffect.Play();
    }

}

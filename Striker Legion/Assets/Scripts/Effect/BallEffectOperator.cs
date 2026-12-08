using UnityEngine;
using UnityEngine.VFX;

public class BallEffectOperator : MonoBehaviour
{
    GameBall gameBall;

    // --- GoalEffect -----------------
    [SerializeField] private VisualEffect goalEffect;
    [SerializeField] private OnGoal onGoal;
    //----------------------------------

    // --- ShootEffect -----------------
    [SerializeField] VisualEffect flyingBallEffect;
    bool isShootEffectPlaying = false;
    //----------------------------------

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameBall = transform.GetComponent<GameBall>();
        GoalEffect_Init();
        ShootEffect_Init();
    }

    // Update is called once per frame
    void Update()
    {
        ShootEffect_Update();
    }


    private void GoalEffect_Init()
    {
        if(goalEffect == null)//nullチェック
            return;
        goalEffect.Stop();

        onGoal.Event += OnGoalReceived;
    }

    //ゴール時のイベントに登録するための関数
    private void OnGoalReceived()
    {
        if(goalEffect == null)//nullチェック
            return;

        goalEffect.Play();
    }

    private void ShootEffect_Init()
    {
        flyingBallEffect.Stop();
        isShootEffectPlaying = false;
    }

    private void ShootEffect_Update()
    {
        if(gameBall.inFlight && !isShootEffectPlaying)
        {
            flyingBallEffect.Play();
            isShootEffectPlaying = true;
        }
        else if(!gameBall.inFlight && isShootEffectPlaying)
        {
            flyingBallEffect.Stop();
            isShootEffectPlaying = false;
        }
    }
}

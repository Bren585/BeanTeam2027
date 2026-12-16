using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class BallEffectOperator : MonoBehaviour
{
    GameBall gameBall;

    // --- GoalEffect -----------------
    Renderer ballRenderer;
    [SerializeField] private VisualEffect goalEffect;
    [SerializeField] private OnGoal onGoal;
    bool isGoalEffectPlaying = false;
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
        Debug.Log("BallEffectOperator Start() called");
    }

    // Update is called once per frame
    void Update()
    {
        ShootEffect_Update();
        StartCoroutine(GoalEffect_Update());
    }


    //======= GoalEffect ====================
    private void GoalEffect_Init()
    {
        ballRenderer = transform.GetComponent<Renderer>();

        if(goalEffect == null)//nullチェック
            return;
        goalEffect.Stop();
        onGoal.Event += OnGoalReceived;
    }

    private IEnumerator GoalEffect_Update()
    {
        if (isGoalEffectPlaying)
        { //ボールを不可視にしてMatchManagerで設定した秒数後に再び可視化する
            ballRenderer.enabled = false;
            const float offsetTime = 1f;
            yield return new  WaitForSeconds(MatchManager.Instance.goalEventWaitTime + offsetTime);
            ballRenderer.enabled = true;
            isGoalEffectPlaying = false;
        }
    }
    //ゴール時のイベントに登録するための関数
    private void OnGoalReceived()
    {
        if(goalEffect == null)//nullチェック
            return;

        goalEffect.Play();
        isGoalEffectPlaying = true;
    }
    //===================================

    //======= ShootEffect ====================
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
    //===========================
}

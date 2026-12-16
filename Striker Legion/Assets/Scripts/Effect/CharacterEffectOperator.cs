using System.Linq;
using UnityEngine;
using UnityEngine.VFX;

public class CharacterEffectOperator : MonoBehaviour
{
    CharacterController characterController = null;
    CharacterBase characterBase = null;

    //---DustParticle関連の変数--------------
    private ParticleSystem dustParticle;
    [SerializeField] private float dustThreshold = 15f;
    private bool isDustPlaying = false;
    //---------------------------------------

    //---AttackEffect関連の変数--------------
    [SerializeField] private VisualEffect attackEffect;
    private bool isAttackEffectPlaying = false;
    //---------------------------------------

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponentInParent<CharacterController>();
        characterBase = GetComponentInParent<CharacterBase>();
        DustParticle_Init();
        AttackEffect_Init();
    }

    // Update is called once per frame
    void Update()
    {
        DustParticle_Update();
        AttackEffect_Update();
    }



    //↓DustParticle////////////////////////////////////////////////////////////////////////////////////////
    // DustParticleの初期化
    void DustParticle_Init()
    {
        //砂埃パーティクルを取得し、初期化する
        dustParticle = transform.parent.Find("DustParticle").GetComponent<ParticleSystem>();
        dustParticle.Stop();
        isDustPlaying = false;
    }

    // DustParticleの更新
    void DustParticle_Update()
    {
        if (characterController == null) return; //nullチェック
        if (characterController.velocity.magnitude >= dustThreshold)
        {
            // 速度が閾値以上の場合、パーティクルを再生
            //Debug.Log(characterController.velocity.magnitude);
            if (!isDustPlaying)
            {
                dustParticle.Play();
                isDustPlaying = true;
            }
        }
        else
        {
            // 速度が閾値未満の場合、パーティクルを停止
            if (isDustPlaying)
            {
                dustParticle.Stop();
                isDustPlaying = false;
            }
        }
    }
    //↑DustParticle///////////////////////////////////////////////////////////////////////////////////

    //↓AttackEffect//////////////////////////////////////////////////////////////////////////////////
    void AttackEffect_Init()
    {
        //攻撃用のパーティクルを取得し、初期化する
        attackEffect.Stop();
        isAttackEffectPlaying = false;
    }

    void AttackEffect_Update()
    {
        if (characterBase.isTacking)
        {
            if (!isAttackEffectPlaying)
            {
                attackEffect.Play();
                isAttackEffectPlaying = true;
            }
        }
        else
        {
            if (isAttackEffectPlaying)
            {
                attackEffect.Stop();
                isAttackEffectPlaying = false;
            }
        }
    }
}

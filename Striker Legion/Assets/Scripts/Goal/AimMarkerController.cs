using UnityEngine;
using UnityEngine.InputSystem;

public class AimMarkerController : BallHolder
{
    [SerializeField] Renderer aimMarkerRenderer;
    [SerializeField] Vector2 goalSpace = new Vector2(10f,5f); //�S�[���͈̔͂����A���u���̒����`�����p�ӂ��Ă��Ȃ��̂ŁA�ڑ��Œl��p�ӂ��Ă���
    [SerializeField] GameObject playerHandler;
    PlayerController playerController;
    [SerializeField] InputActionReference inputRef;
    [SerializeField] Vector2 movingSensitivity = new Vector2(5.0f, 5.0f);
    Vector3 originPosition = Vector3.zero;
    //[SerializeField] Unity.Behavior.EventChannel onGoalEvent;

    // override ************************
    public override Vector3 GetHoldPosition()
    {
        return transform.position;
    }

    private void Start()
    {
        playerController = playerHandler.GetComponent<PlayerController>();
        originPosition = transform.position;
        aimMarkerRenderer.enabled = false; // AimMarker���\���ɂ���
    }

    void Update()
    {
        if (playerController == null || playerController.playerCharacter == null) { return; }
        if (playerController.playerCharacter.isShooting)
        {
            // AimMarker ��\������
            aimMarkerRenderer.enabled = true;

            // --AimMarker�̈ړ�����--
            Vector2 input = inputRef.action.ReadValue<Vector2>();
            // ���͂ɉ����� AimMarker ���ړ�������
            transform.position += new Vector3(input.x * movingSensitivity.x * Time.unscaledDeltaTime, input.y * movingSensitivity.y * Time.unscaledDeltaTime, 0.0f);
            //transform.position += new Vector3(input.x * movingSensitivity.x * Time.deltaTime, input.y * movingSensitivity.y * Time.deltaTime, 0.0f);

            // AimMarker �̈ʒu���S�[���͈͓̔��ɐ�������
            Vector3 nowPosition = transform.position;
            
            transform.position = new Vector3(Mathf.Clamp(nowPosition.x, originPosition.x - goalSpace.x, originPosition.x + goalSpace.x), Mathf.Clamp(nowPosition.y, originPosition.y - goalSpace.y, originPosition.y + goalSpace.y), nowPosition.z);
        }
        else
        {
            // AimMarker ���\���ɂ���
            aimMarkerRenderer.enabled = false;
            // AimMarker �����̈ʒu�ɖ߂�
            transform.position = originPosition;
        }
    }

    protected override void OnGetBall()
    {
        //CharacterEventChannel.RaiseShootEnd();
        //onGoalEvent.SendEventMessage();
        //MatchManager.Instance.GoalEvent(team == CharacterTeam.Player ? CharacterTeam.Enemy : CharacterTeam.Player);
    }
}

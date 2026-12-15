using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class GameBall : MonoBehaviour
{
    public struct flight 
    {
        Vector3 start;
        Vector3 end;

        public Vector3 End => end;

        public Vector3 Direction => start - end;

        public float maxHeight;
        public float duration;
        public float t; // タイム
        public const float MAX_DURATION = 3f;

        public flight(BallHolder from, BallHolder to, float height, float speed, bool isHalf = false)
        {
            start = from.GetHoldPosition();
            Vector3 target = to.GetHoldPosition();
            Vector3 velocity = new Vector3(to.GetVelocity().x, 0, to.GetVelocity().z) * ((isHalf) ? 0.5f : 1.0f);
            Vector3 offset = target - start;
            offset.y = 0;

            duration = Mathf.Infinity;

            //speedからdurationを求まる
            float a = Vector3.Dot(velocity, velocity) - (speed * speed);
            float b = 2f * Vector3.Dot(offset, velocity);
            float c = Vector3.Dot(offset, offset);
            if (Mathf.Approximately(a, 0))
            {
                if (!Mathf.Approximately(b, 0))
                {
                    float t = -c / b;
                    if (t > 0)
                    {
                        duration = t;
                    }
                }
            }
            else
            {
                float discriminant = b * b - 4f * a * c;

                if (discriminant >= 0)
                {
                    float sqrt = Mathf.Sqrt(discriminant);
                    float t1 = (-b - sqrt) / (2f * a);
                    float t2 = (-b + sqrt) / (2f * a);

                    if (t1 > 0f) { duration = t1; }
                    if (t2 > 0f && t2 < duration) { duration = t2; }
                }
            }

            //durationを制限する
            duration = Mathf.Min(duration, MAX_DURATION);

            end = target + velocity * duration;
            maxHeight = height;
            t = 0;
        }

        public bool update(out Vector3 position)
        {
            t += Time.deltaTime;
            if (t > duration)
            {
                position = end;
                return false;
            }
            float p = t / duration; // パーセント
            float h = 1 - Mathf.Pow(2 * p - 1, 2);
            
            position.x = Mathf.Lerp(start.x, end.x, p);
            position.y = Mathf.Lerp(start.y, end.y, p) + h * maxHeight;
            position.z = Mathf.Lerp(start.z, end.z, p);
            return true;
        }
    }

    public bool inFlight { get; private set; } = false; //getter for FliyngEffect
    flight currentPath;

    [SerializeField] private bool isEnterGoalErea = false;
	[SerializeField] private CharacterTeam enterGoalEreaTeam = CharacterTeam.Player;

    [SerializeField] float maxCatchupSpeed = 40;

    [SerializeField] BallHolder owner = null;

    public Vector3 FlightDirection => currentPath.Direction;

    public float Duration => currentPath.duration;

	public BallHolder GetOwner() { return owner; }

    public void SetOwner(BallHolder holder) { owner = holder; }

    public bool IsEnterGoalErea => isEnterGoalErea;

    public CharacterTeam EnterGoalEreaTeam => enterGoalEreaTeam;

	// Update is called once per frame
	void Update()
    {
        if (inFlight)
        {
            transform.forward = (owner.transform.position - transform.position).normalized;
            Vector3 position = new Vector3();
            inFlight = currentPath.update(out position);
            transform.position = position;
            if (!inFlight)
            {
                owner.GetBall();
            }
        } 
        else
        {
            Vector3 toTarget = owner.GetHoldPosition() - transform.position;
            toTarget.y = 0;
            float distance = toTarget.magnitude;
            float speedTimme = maxCatchupSpeed * Time.deltaTime;
            if (distance > speedTimme)
            {
                toTarget *= (speedTimme / distance);
            }
            transform.position += toTarget;
            Debug.Log("Ball catching up to owner");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Goal"))
        {
            isEnterGoalErea = true;
			enterGoalEreaTeam = other.transform.Find("ShootCamOrigin").Find("AimMarker").GetComponent<AimMarkerController>().team;
		}
    }

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Goal"))
		{
			isEnterGoalErea = false;
		}
	}

	public void Kick(flight path)
    {
        inFlight = true;
        currentPath = path;
    }

    public void Catch()
    {
        // 元の持ち主のLoseBall処理
        if(owner != null)
            owner.LoseBall();

        // 飛んでいる状態を終了
        inFlight = false;
    }
}

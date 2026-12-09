using System.Collections;
using UnityEngine;

public class SlowMotionController : MonoBehaviour
{
	public static SlowMotionController Instance { get; private set; }

	private float _defaultFixedDeltaTime;
	private Coroutine _slowRoutine;

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
		_defaultFixedDeltaTime = Time.fixedDeltaTime;
	}

	/// <summary>
	/// 指定した時間だけスローにし、自動で通常速度へ戻す
	/// </summary>
	public void TriggerSlow(float scale = 0.2f, float duration = 1.0f, float blendOutTime = 0.2f)
	{
		scale = Mathf.Clamp(scale, 0f, 1f);
		duration = Mathf.Max(0f, duration);
		blendOutTime = Mathf.Max(0f, blendOutTime);

		RestartRoutine(TimedSlowRoutine(scale, duration, blendOutTime));
	}

	/// <summary>
	/// ResetTimeScale（またはStopSustainedSlow）が呼ばれるまでスローを維持する
	/// </summary>
	public void StartSustainedSlow(float scale = 0.2f, float blendInTime = 0f)
	{
		scale = Mathf.Clamp(scale, 0f, 1f);
		blendInTime = Mathf.Max(0f, blendInTime);

		RestartRoutine(SustainedSlowRoutine(scale, blendInTime));
	}

	/// <summary>
	/// 維持中のスローを滑らかに解除する
	/// </summary>
	public void StopSustainedSlow(float blendOutTime = 0.2f)
	{
		blendOutTime = Mathf.Max(0f, blendOutTime);
		RestartRoutine(BlendToNormalRoutine(blendOutTime));
	}

	// ---------------- コルーチン関数 -----------------------------
	private void RestartRoutine(IEnumerator routine)
	{
		if (_slowRoutine != null)
		{
			StopCoroutine(_slowRoutine);
		}
		_slowRoutine = StartCoroutine(routine);
	}

	private IEnumerator TimedSlowRoutine(float scale, float duration, float blendOutTime)
	{
		ApplyTimeScale(scale);

		if (duration > 0f)
		{
			yield return new WaitForSecondsRealtime(duration);
		}

		yield return BlendToNormalRoutine(blendOutTime);
	}

	private IEnumerator SustainedSlowRoutine(float scale, float blendInTime)
	{
		if (blendInTime > 0f)
		{
			float elapsed = 0f;
			float startScale = Time.timeScale;

			while (elapsed < blendInTime)
			{
				elapsed += Time.unscaledDeltaTime;
				float t = Mathf.Clamp01(elapsed / blendInTime);
				ApplyTimeScale(Mathf.Lerp(startScale, scale, t));
				yield return null;
			}
		}

		ApplyTimeScale(scale);

		// ResetTimeScale() または別のコルーチンが呼ばれるまで待機
		while (true)
		{
			yield return null;
		}
	}

	private IEnumerator BlendToNormalRoutine(float blendOutTime)
	{
		if (blendOutTime > 0f && !Mathf.Approximately(Time.timeScale, 1f))
		{
			float elapsed = 0f;
			float startScale = Time.timeScale;

			while (elapsed < blendOutTime)
			{
				elapsed += Time.unscaledDeltaTime;
				float t = Mathf.Clamp01(elapsed / blendOutTime);
				ApplyTimeScale(Mathf.Lerp(startScale, 1f, t));
				yield return null;
			}
		}

		ResetTimeScale();
	}

	/// <summary>
	/// 速度の変更
	/// </summary>
	private void ApplyTimeScale(float scale)
	{
		Time.timeScale = scale;
		Time.fixedDeltaTime = _defaultFixedDeltaTime * scale;
	}

	public void ResetTimeScale()
	{
		if (_slowRoutine != null)
		{
			StopCoroutine(_slowRoutine);
			_slowRoutine = null;
		}

		Time.timeScale = 1f;
		Time.fixedDeltaTime = _defaultFixedDeltaTime;
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			ResetTimeScale();
			Instance = null;
		}
	}
}

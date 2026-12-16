using UnityEngine;

public class KeeperCollider : MonoBehaviour
{
	// このコライダーを持つキャラクターのCharacterBaseを取得するための変数
	CharacterBase parentCharacterBase;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		// 親オブジェクトのCharacterBaseを取得
		parentCharacterBase = GetComponentInParent<CharacterBase>();

		if (parentCharacterBase == null)
			Debug.Log(gameObject.name + ":親のコンポーネントがNull");

		// 無効化しておく
		enabled = false;
	}

    // Update is called once per frame
    void Update()
    {
        
    }

	// キーパーのコライダーがボールに衝突したときの処理
	public void OnTriggerEnter(Collider other)
	{
		// ボール以外であればスキップ
		if (other.tag != "Ball")
			return;

		// ボールコンポーネントを取得
		GameBall ball = other.GetComponent<GameBall>();

		if (ball == null)
			return;

		// 自身の親をボールの持ち主として設定
		ball.SetOwner(parentCharacterBase);
		// ボールが飛んでいる状態から変更
		ball.Catch();

		// キーパーがボールをキャッチしたことをCharacterBaseに通知
		parentCharacterBase.KeeperCatch();
	}
}

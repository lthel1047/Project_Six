using UnityEngine;

/// <summary>
/// 플레이어의 콤보 시스템(타이머, 카운트, 인플레이션 효과)을 전담하는 클래스입니다.
/// </summary>
public class PlayerCombo : MonoBehaviour
{
    // --- 콤보 시스템 변수 ---
    private int m_ComboCount = 0;
    private float m_ComboTimer = 0f;
    private const float COMBO_DURATION = 3.0f; // 3초 제약 조건

    public bool IsComboActive => m_ComboTimer > 0; // 콤보 활성화 상태 프로퍼티

    // --- 콤보 인플레이션 변수 ---
    private Vector3 m_InitialScale;

    void Start()
    {
        m_InitialScale = transform.localScale;
    }

    void Update()
    {
        HandleComboTimer();
    }

    /// <summary>
    /// 매 프레임 콤보 타이머를 처리합니다.
    /// </summary>
    private void HandleComboTimer()
    {
        if (!IsComboActive) return;

        m_ComboTimer -= Time.deltaTime;
        if (m_ComboTimer <= 0)
        {
            ResetCombo();
        }
    }

    /// <summary>
    /// 아이템 획득 시 호출되어 콤보를 갱신합니다.
    /// </summary>
    public void AcquireItem()
    {
        m_ComboTimer = COMBO_DURATION;
        m_ComboCount++;
        UpdateComboInflation();
        Debug.Log($"아이템 획득! 콤보: {m_ComboCount}");
    }

    /// <summary>
    /// 콤보를 초기 상태로 리셋합니다.
    /// </summary>
    private void ResetCombo()
    {
        Debug.Log($"콤보가 끊겼습니다. 최종 콤보: {m_ComboCount}");
        m_ComboCount = 0;
        m_ComboTimer = 0f;
        transform.localScale = m_InitialScale; // 크기 초기화
    }

    /// <summary>
    /// 콤보 수치에 따라 캐릭터의 크기를 조절하는 인플레이션 효과입니다.
    /// </summary>
    private void UpdateComboInflation()
    {
        // 예시: 콤보가 쌓일수록 캐릭터 크기가 5%씩 증가
        float scaleMultiplier = 1.0f + (m_ComboCount * 0.05f);
        transform.localScale = m_InitialScale * scaleMultiplier;
    }
}
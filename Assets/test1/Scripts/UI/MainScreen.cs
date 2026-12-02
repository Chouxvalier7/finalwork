using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // ใช้สำหรับ TextMeshPro

public class MainScreen : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("ใส่ชื่อ Scene ของด่านแรก หรือหน้าเมนูหลักที่ต้องการให้โหลดไป")]
    public string nextSceneName = "GameplayScene"; 
    
    [Header("UI Effects (Optional)")]
    public TextMeshProUGUI pressAnyKeyText;
    public float blinkSpeed = 2.5f;

    private bool isLoading = false;

    void Update()
    {
        // ทำเอฟเฟกต์ตัวหนังสือค่อยๆ กระพริบ (Fade In - Out)
        if (pressAnyKeyText != null)
        {
            float alpha = Mathf.PingPong(Time.time * blinkSpeed, 1f);
            Color textColor = pressAnyKeyText.color;
            textColor.a = Mathf.Lerp(0.2f, 1f, alpha); // ปรับความจางต่ำสุดที่ 0.2 เพื่อให้อ่านออกตลอด
            pressAnyKeyText.color = textColor;
        }

        // ตรวจจับการกดปุ่มใดๆ บนคีย์บอร์ด หรือ การคลิกเมาส์ (ซ้าย/ขวา/กลาง)
        if (!isLoading && Input.anyKeyDown)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        isLoading = true;
        // โหลดเข้าสู่ Scene ถัดไป
        SceneManager.LoadScene(nextSceneName);
    }
}

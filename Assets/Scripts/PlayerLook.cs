using UnityEngine;

/// <summary>
/// Xử lý xoay góc nhìn chuột FPS theo trục ngang (Yaw) và dọc (Pitch), hỗ trợ đảo trục Y và cộng lực giật súng.
/// </summary>
public class PlayerLook : MonoBehaviour
{
    public Camera cam;
    [Min(0.01f)] public float xSensitivity = 0.12f;
    [Min(0.01f)] public float ySensitivity = 0.12f;
    public bool invertY = false;

    private float pitch;
    private float yaw;
    public float Pitch => pitch;
    public float Yaw => yaw;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
        yaw = transform.eulerAngles.y;

        // Nạp cấu hình độ nhạy và đảo trục Y đã lưu từ GameSettings
        if (GameSettings.Instance != null)
        {
            xSensitivity = GameSettings.Instance.mouseSensitivity;
            ySensitivity = GameSettings.Instance.mouseSensitivity;
            invertY = GameSettings.Instance.invertY;
        }
    }

    /// <summary>Cập nhật góc nhìn từ delta di chuyển chuột mỗi frame.</summary>
    public void ProcessLook(Vector2 input)
    {
        if (!ContractGame.ControlsAllowed) return;
        // Delta chuột của New Input System đã tính theo từng frame nên không nhân Time.deltaTime.
        // Chặn giá trị cũ > 5 (từ kiểu nhân deltaTime cũ) về mức an toàn 0.12.
        float sx = xSensitivity > 5f ? 0.12f : xSensitivity;
        float sy = ySensitivity > 5f ? 0.12f : ySensitivity;
        yaw += input.x * sx;
        float lookY = invertY ? (input.y * sy) : (-input.y * sy);
        // Giới hạn góc ngước/cúi trong [-85°, +85°] để tránh lật ngược camera (Gimbal Lock)
        pitch = Mathf.Clamp(pitch + lookY, -85f, 85f);
        transform.rotation = Quaternion.Euler(0, yaw, 0);
    }

    /// <summary>Cộng độ giật súng (Recoil) trực tiếp vào góc ngắm hiện tại.</summary>
    public void ApplyRecoil(Vector2 recoil)
    {
        pitch = Mathf.Clamp(pitch + recoil.y, -85f, 85f);
        yaw += recoil.x;
        transform.rotation = Quaternion.Euler(0, yaw, 0);
    }
}

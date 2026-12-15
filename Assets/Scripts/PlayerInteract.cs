using UnityEngine;

/// <summary>
/// Lưu cấu hình tầm tương tác và LayerMask gắn trên Player (điểm mở rộng cho tương tác vật thể trong map).
/// </summary>
public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float distance = 3f;
    [SerializeField] private LayerMask mask = ~0;
}

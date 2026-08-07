using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBarUI : MonoBehaviour
{
    public EnemyDummy enemy;
    public Image fillImage;

    private Transform cam;

    void Awake()
    {
        if (enemy == null) enemy = GetComponentInParent<EnemyDummy>();
        cam = Camera.main != null ? Camera.main.transform : null;
    }

    void LateUpdate()
    {
        if (cam == null)
        {
            if (Camera.main == null) return;
            cam = Camera.main.transform;
        }

        transform.rotation = cam.rotation;

        if (enemy != null && fillImage != null && enemy.MaxHealth > 0f)
        {
            fillImage.fillAmount = Mathf.Clamp01(enemy.CurrentHealth / enemy.MaxHealth);
        }
    }
}

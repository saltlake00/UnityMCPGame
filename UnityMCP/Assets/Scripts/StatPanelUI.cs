using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class StatPanelUI : MonoBehaviour
{
    public SwordMovement movement;
    public SwordChargeDash dash;
    public SwordEvade evade;
    public PlayerHealth health;
    public AutoProjectileWeapon autoWeapon;
    public PlayerLevel level;

    private Label moveSpeedLabel;
    private Label attackLabel;
    private Label chargeLabel;
    private Label dashRangeLabel;
    private Label stateLabel;
    private VisualElement evadeCooldownFill;
    private Label evadeStatusLabel;
    private VisualElement healthBarFill;
    private Label healthValueLabel;
    private Label deathStatusLabel;
    private Label autoDamageLabel;
    private Label autoRangeLabel;
    private Label levelValueLabel;
    private VisualElement expBarFill;

void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        moveSpeedLabel = root.Q<Label>("MoveSpeedValue");
        attackLabel = root.Q<Label>("AttackValue");
        chargeLabel = root.Q<Label>("ChargeValue");
        dashRangeLabel = root.Q<Label>("DashRangeValue");
        stateLabel = root.Q<Label>("StateValue");
        evadeCooldownFill = root.Q<VisualElement>("EvadeCooldownBarFill");
        evadeStatusLabel = root.Q<Label>("EvadeStatusValue");
        healthBarFill = root.Q<VisualElement>("HealthBarFill");
        healthValueLabel = root.Q<Label>("HealthValue");
        deathStatusLabel = root.Q<Label>("DeathStatusValue");
        autoDamageLabel = root.Q<Label>("AutoDamageValue");
        autoRangeLabel = root.Q<Label>("AutoRangeValue");
        levelValueLabel = root.Q<Label>("LevelValue");
        expBarFill = root.Q<VisualElement>("ExpBarFill");

        if (movement == null || dash == null || evade == null || health == null || autoWeapon == null || level == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                if (movement == null) movement = player.GetComponent<SwordMovement>();
                if (dash == null) dash = player.GetComponent<SwordChargeDash>();
                if (evade == null) evade = player.GetComponent<SwordEvade>();
                if (health == null) health = player.GetComponent<PlayerHealth>();
                if (autoWeapon == null) autoWeapon = player.GetComponent<AutoProjectileWeapon>();
                if (level == null) level = player.GetComponent<PlayerLevel>();
            }
        }
    }

void Update()
    {
        if (movement != null && moveSpeedLabel != null)
        {
            moveSpeedLabel.text = movement.moveSpeed.ToString("F1");
        }

        if (dash != null)
        {
            if (attackLabel != null) attackLabel.text = dash.baseDamage.ToString("F0");
            if (chargeLabel != null) chargeLabel.text = "x" + dash.critMultiplier.ToString("F1");
            if (dashRangeLabel != null) dashRangeLabel.text = dash.minDashDistance.ToString("F0") + "~" + dash.maxDashDistance.ToString("F0") + "m";
            if (stateLabel != null) stateLabel.text = dash.State.ToString();
        }

        if (evade != null)
        {
            float ratio = evade.CooldownDuration > 0f ? Mathf.Clamp01(evade.CooldownRemaining / evade.CooldownDuration) : 0f;
            if (evadeCooldownFill != null)
            {
                evadeCooldownFill.style.width = new Length((1f - ratio) * 100f, LengthUnit.Percent);
            }
            if (evadeStatusLabel != null)
            {
                evadeStatusLabel.text = evade.IsEvading ? "Evading" : (ratio > 0f ? evade.CooldownRemaining.ToString("F1") + "s" : "Ready");
            }
        }

        if (autoWeapon != null)
        {
            if (autoDamageLabel != null) autoDamageLabel.text = autoWeapon.projectileDamage.ToString("F0");
            if (autoRangeLabel != null) autoRangeLabel.text = autoWeapon.targetRange.ToString("F0") + "m";
        }

        if (level != null)
        {
            if (levelValueLabel != null) levelValueLabel.text = "Lv." + level.Level;
            if (expBarFill != null)
            {
                float expRatio = level.ExpToNextLevel > 0f ? Mathf.Clamp01(level.CurrentExp / level.ExpToNextLevel) : 0f;
                expBarFill.style.width = new Length(expRatio * 100f, LengthUnit.Percent);
            }
        }

        if (health != null)
        {
            float hpRatio = health.MaxHealth > 0f ? Mathf.Clamp01(health.CurrentHealth / health.MaxHealth) : 0f;
            if (healthBarFill != null)
            {
                healthBarFill.style.width = new Length(hpRatio * 100f, LengthUnit.Percent);
            }
            if (healthValueLabel != null)
            {
                healthValueLabel.text = health.CurrentHealth.ToString("F0") + "/" + health.MaxHealth.ToString("F0");
            }
            if (deathStatusLabel != null)
            {
                deathStatusLabel.text = health.IsDead ? "사망 - R키로 재시작" : "";
            }
        }
    }
}

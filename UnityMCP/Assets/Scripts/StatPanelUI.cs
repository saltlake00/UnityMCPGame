using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class StatPanelUI : MonoBehaviour
{
    public SwordMovement movement;
    public SwordChargeDash dash;
    public SwordEvade evade;

    private Label moveSpeedLabel;
    private Label attackLabel;
    private Label chargeLabel;
    private Label dashRangeLabel;
    private Label stateLabel;
    private VisualElement evadeCooldownFill;
    private Label evadeStatusLabel;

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

        if (movement == null || dash == null || evade == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                if (movement == null) movement = player.GetComponent<SwordMovement>();
                if (dash == null) dash = player.GetComponent<SwordChargeDash>();
                if (evade == null) evade = player.GetComponent<SwordEvade>();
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
    }
}

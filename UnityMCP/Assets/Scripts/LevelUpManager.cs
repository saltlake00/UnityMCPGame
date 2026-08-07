using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class LevelUpManager : MonoBehaviour
{
    public PlayerLevel playerLevel;
    public SwordMovement movement;
    public SwordChargeDash dash;
    public SwordEvade evade;
    public PlayerHealth health;
    public AutoProjectileWeapon autoWeapon;

    private struct CardOption
    {
        public string title;
        public string description;
        public Action apply;
    }

    private VisualElement overlay;
    private Button[] cardButtons;
    private Label[] cardTitleLabels;
    private Label[] cardDescLabels;
    private Action[] currentHandlers;
    private CardOption[] currentChoices;

    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        overlay = root.Q<VisualElement>("LevelUpOverlay");
        if (overlay != null) overlay.style.display = DisplayStyle.None;

        cardButtons = new Button[3];
        cardTitleLabels = new Label[3];
        cardDescLabels = new Label[3];
        currentHandlers = new Action[3];
        currentChoices = new CardOption[3];

        for (int i = 0; i < 3; i++)
        {
            cardButtons[i] = root.Q<Button>("Card" + i);
            cardTitleLabels[i] = root.Q<Label>("Card" + i + "Title");
            cardDescLabels[i] = root.Q<Label>("Card" + i + "Desc");
        }

        AutoWire();

        if (playerLevel != null)
        {
            playerLevel.OnLevelUp += HandleLevelUp;
        }
    }

    void OnDisable()
    {
        if (playerLevel != null)
        {
            playerLevel.OnLevelUp -= HandleLevelUp;
        }
    }

    void AutoWire()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        if (playerLevel == null) playerLevel = player.GetComponent<PlayerLevel>();
        if (movement == null) movement = player.GetComponent<SwordMovement>();
        if (dash == null) dash = player.GetComponent<SwordChargeDash>();
        if (evade == null) evade = player.GetComponent<SwordEvade>();
        if (health == null) health = player.GetComponent<PlayerHealth>();
        if (autoWeapon == null) autoWeapon = player.GetComponent<AutoProjectileWeapon>();
    }

    void HandleLevelUp(int newLevel)
    {
        ShowCards();
    }

    void ShowCards()
    {
        CardOption[] pool = BuildPool();
        CardOption[] chosen = PickRandom(pool, 3);
        currentChoices = chosen;

        for (int i = 0; i < 3; i++)
        {
            CardOption c = chosen[i];
            if (cardTitleLabels[i] != null) cardTitleLabels[i].text = c.title;
            if (cardDescLabels[i] != null) cardDescLabels[i].text = c.description;

            if (cardButtons[i] != null)
            {
                if (currentHandlers[i] != null)
                {
                    cardButtons[i].clicked -= currentHandlers[i];
                }

                int index = i;
                currentHandlers[index] = () => OnCardClicked(index);
                cardButtons[index].clicked += currentHandlers[index];
            }
        }

        if (overlay != null) overlay.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;
    }

    void OnCardClicked(int index)
    {
        currentChoices[index].apply?.Invoke();

        if (overlay != null) overlay.style.display = DisplayStyle.None;
        Time.timeScale = 1f;
    }

    CardOption[] BuildPool()
    {
        return new CardOption[]
        {
            new CardOption { title = "이동속도 강화", description = "이동속도 +1.5", apply = () => { if (movement != null) movement.moveSpeed += 1.5f; } },
            new CardOption { title = "관통 대시 강화", description = "대시 공격력 +8", apply = () => { if (dash != null) dash.baseDamage += 8f; } },
            new CardOption { title = "자동공격 강화", description = "자동공격 데미지 +5", apply = () => { if (autoWeapon != null) autoWeapon.projectileDamage += 5f; } },
            new CardOption { title = "생명력 강화", description = "최대 체력 +20 (즉시 회복)", apply = () => { if (health != null) health.IncreaseMaxHealth(20f); } },
            new CardOption { title = "회피 숙련", description = "회피 쿨다운 -0.2초", apply = () => { if (evade != null) evade.cooldownDuration = Mathf.Max(0.3f, evade.cooldownDuration - 0.2f); } },
            new CardOption { title = "사거리 확장", description = "자동공격 사거리 +2m", apply = () => { if (autoWeapon != null) autoWeapon.targetRange += 2f; } },
        };
    }

    CardOption[] PickRandom(CardOption[] pool, int count)
    {
        List<CardOption> list = new List<CardOption>(pool);
        CardOption[] result = new CardOption[count];
        for (int i = 0; i < count; i++)
        {
            int idx = UnityEngine.Random.Range(0, list.Count);
            result[i] = list[idx];
            list.RemoveAt(idx);
        }
        return result;
    }
}

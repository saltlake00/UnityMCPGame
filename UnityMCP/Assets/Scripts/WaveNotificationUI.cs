using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class WaveNotificationUI : MonoBehaviour
{
    public EnemySpawner spawner;
    public float displayDuration = 2.5f;

    private Label waveLabel;
    private int lastWave;
    private float hideTimer;

    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        waveLabel = root.Q<Label>("WaveText");
        if (waveLabel != null) waveLabel.style.display = DisplayStyle.None;

        if (spawner == null)
        {
            GameObject sp = GameObject.Find("EnemySpawner");
            if (sp != null) spawner = sp.GetComponent<EnemySpawner>();
        }

        lastWave = 0;
    }

    void Update()
    {
        if (spawner != null && spawner.CurrentWave != lastWave)
        {
            lastWave = spawner.CurrentWave;
            ShowWave(lastWave);
        }

        if (hideTimer > 0f)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f && waveLabel != null)
            {
                waveLabel.style.display = DisplayStyle.None;
            }
        }
    }

    void ShowWave(int wave)
    {
        if (waveLabel == null) return;
        waveLabel.text = "WAVE " + wave;
        waveLabel.style.display = DisplayStyle.Flex;
        hideTimer = displayDuration;
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Health HUD")]
    [SerializeField] private Image[] healthPods;
    [SerializeField] private Image[] heartIcons;

    [Header("Health Sprites")]
    [SerializeField] private Sprite activePodSprite;
    [SerializeField] private Sprite emptyPodSprite;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;

    [Header("Fly Energy HUD")]
    [SerializeField] private Image flyEnergyFill;
    [SerializeField] private TMP_Text energyPercentText;
    [SerializeField] private float fillSpeed = 8f;

    private int lastEnergyPercent = -1;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = FindAnyObjectByType<PlayerHealth>();

        if (playerMovement == null && playerHealth != null)
            playerMovement = playerHealth.GetComponent<PlayerMovement>();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealth;
            UpdateHealth(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }

        RefreshFlyEnergy();
    }

    private void Start()
    {
        if (playerHealth != null)
            UpdateHealth(playerHealth.CurrentHealth, playerHealth.MaxHealth);

        RefreshFlyEnergy();
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHealth;
    }

    private void Update()
    {
        if (playerMovement == null) return;

        float energy = playerMovement.FlyEnergyNormalized;

        if (flyEnergyFill != null)
        {
            flyEnergyFill.fillAmount = Mathf.MoveTowards(
                flyEnergyFill.fillAmount,
                energy,
                fillSpeed * Time.deltaTime
            );
        }

        UpdateEnergyText(energy);
    }

    private void UpdateHealth(int currentHealth, int maxHealth)
    {
        for (int i = 0; i < healthPods.Length; i++)
        {
            bool available = i < maxHealth;
            bool active = i < currentHealth;

            if (healthPods[i] != null)
            {
                healthPods[i].gameObject.SetActive(available);
                healthPods[i].sprite = active ? activePodSprite : emptyPodSprite;
            }

            if (i < heartIcons.Length && heartIcons[i] != null)
            {
                heartIcons[i].gameObject.SetActive(available);
                heartIcons[i].sprite = active ? fullHeartSprite : emptyHeartSprite;
            }
        }
    }

    private void RefreshFlyEnergy()
    {
        if (playerMovement == null) return;

        float energy = playerMovement.FlyEnergyNormalized;

        if (flyEnergyFill != null)
            flyEnergyFill.fillAmount = energy;

        lastEnergyPercent = -1;
        UpdateEnergyText(energy);
    }

    private void UpdateEnergyText(float energy)
    {
        if (energyPercentText == null) return;

        int percent = Mathf.RoundToInt(energy * 100f);

        if (percent == lastEnergyPercent) return;

        lastEnergyPercent = percent;
        energyPercentText.text = percent + "%";
    }
}

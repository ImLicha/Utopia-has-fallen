using System.Data;
using TMPro;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    public GameObject statsPanel;
    public TMP_Text title;
    public Stats playerStats;  // Odniesienie do skryptu Stats
    public GameObject statPrefab; // Prefab dla jednego elementu statystyki (Text)
    public Transform gridParent; // Rodzic, w którym bêd¹ umieszczane elementy UI (Panel)

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIManager.instance.RegisterUIElement("Stats", statsPanel, title); // Rejestracja panelu ekwipunku

        // Zaktualizuj statystyki na pocz¹tku
        UpdateStatsUI();

        // Zarejestruj siê do nas³uchiwania na zmiany w statystykach
        playerStats.StatsChanged += UpdateStatsUI;
    }

    // Metoda aktualizuj¹ca statystyki w GridLayout
    void UpdateStatsUI()
    {
        // Najpierw usuñ wszystkie aktualne elementy w GridLayout
        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }

        // Dodaj nowe elementy UI na podstawie statystyk
        AddStatRow("Level", playerStats.level.ToString());
        AddStatRow("Health", $"{playerStats.health}/{playerStats.maxHealth}");
        AddStatRow("Experience", playerStats.experience.ToString());
        AddStatRow("Skill Points", playerStats.skillPoints.ToString());
        AddStatRow("Attack Power", playerStats.attackPower.ToString());
        AddStatRow("Defense", playerStats.defense.ToString());
        AddStatRow("Axe Level", $"{playerStats.axeLevel} ({playerStats.axeExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.axeLevel)})");
        AddStatRow("Knife Level", $"{playerStats.knifeLevel} ({playerStats.knifeExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.knifeLevel)})");
        AddStatRow("Sword Level", $"{playerStats.swordLevel} ({playerStats.swordExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.swordLevel)})");
        AddStatRow("Spear Level", $"{playerStats.spearLevel} ({playerStats.spearExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.spearLevel)})");
        AddStatRow("Mace Level", $"{playerStats.maceLevel} ({playerStats.maceExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.maceLevel)})");
        AddStatRow("Pistol Level", $"{playerStats.pistolLevel} ({playerStats.pistolExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.pistolLevel)})");
        AddStatRow("Shotgun Level", $"{playerStats.shotgunLevel} ({playerStats.shotgunExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.shotgunLevel)})");
        AddStatRow("Rifle Level", $"{playerStats.rifleLevel} ({playerStats.rifleExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.rifleLevel)})");
        AddStatRow("Sniper Rifle Level", $"{playerStats.sniperRifleLevel} ({playerStats.sniperRifleExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.sniperRifleLevel)})");
        AddStatRow("Evasion Level", $"{playerStats.evasionLevel} ({playerStats.evasionExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.evasionLevel)})");
        AddStatRow("Grenade Level", $"{playerStats.grenadeLevel} ({playerStats.grenadeExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.grenadeLevel)})");
        AddStatRow("Grenade Throw Speed", playerStats.grenadeThrowSpeed.ToString("F2"));
        AddStatRow("Grenade Damage Bonus", playerStats.grenadeDamageBonus.ToString("F2"));
        AddStatRow("Healing Level", $"{playerStats.healingLevel} ({playerStats.healingExperience}/{playerStats.GetExperienceToLevelUpCategory(playerStats.healingLevel)})");
        AddStatRow("Healing Efficiency", playerStats.healingEfficiency.ToString("F2"));
    }

    // Pomocnicza metoda dodaj¹ca parê etykieta-wartoœæ w GridLayout
    void AddStatRow(string label, string value)
    {
        GameObject statItem = Instantiate(statPrefab, gridParent);
        TMP_Text[] texts = statItem.GetComponentsInChildren<TMP_Text>(); // Pobierz wszystkie komponenty Text w prefabie

        if (texts.Length >= 2)
        {
            texts[0].text = label;  // Pierwszy Text to etykieta (np. "Level")
            texts[1].text = value;  // Drugi Text to wartoœæ statystyki (np. "10")
        }
    }

    // Pamiêtaj, aby usun¹æ nas³uchiwacza, gdy obiekt zostanie zniszczony
    void OnDestroy()
    {
        if (playerStats != null)
        {
            playerStats.StatsChanged -= UpdateStatsUI;
        }
    }

}

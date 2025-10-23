using System;
using UnityEngine;

public class Stats : MonoBehaviour
{
    // Ogólne statystyki gracza
    public float health = 100f;
    public float maxHealth = 100f;
    public int level = 1;
    public int experience = 0;
    public int skillPoints = 0;

    // Statystyki do modyfikowania w czasie gry
    public float attackPower = 10f;
    public float defense = 5f;

    // Kategorie doœwiadczenia broni
    public int axeLevel = 1;
    public int axeExperience = 0;
    public int knifeLevel = 1;
    public int knifeExperience = 0;
    public int swordLevel = 1;
    public int swordExperience = 0;
    public int spearLevel = 1;
    public int spearExperience = 0;
    public int maceLevel = 1;
    public int maceExperience = 0;
    public int pistolLevel = 1;
    public int pistolExperience = 0;
    public int shotgunLevel = 1;
    public int shotgunExperience = 0;
    public int rifleLevel = 1;
    public int rifleExperience = 0;
    public int sniperRifleLevel = 1;
    public int sniperRifleExperience = 0;


    // Unikanie
    public int evasionLevel = 1;
    public int evasionExperience = 0;

    // Rzucanie granatów
    public int grenadeLevel = 1;
    public int grenadeExperience = 0;
    public float grenadeThrowSpeed = 1.0f; // Szybkoœæ rzucania granatów
    public float grenadeDamageBonus = 0.0f; // Dodatkowe obra¿enia granatów

    // Leczenie
    public int healingLevel = 1;
    public int healingExperience = 0;
    public float healingEfficiency = 1.0f; // Mno¿nik efektywnoœci leczenia

    // Wydarzenia do komunikowania zmian w statystykach
    public delegate void OnStatsChanged();
    public event OnStatsChanged StatsChanged;

    // Metoda do zwiêkszenia zdrowia
    public void IncreaseHealth(float amount)
    {
        health += amount;
        if (health > maxHealth)
            health = maxHealth;

        StatsChanged?.Invoke(); // Powiadomienie o zmianie statystyk
    }

    // Metoda do uszkodzenia gracza
    public void TakeDamage(float damage)
    {
        float temp = damage - defense;
        if (temp < 0) health -= 1;
        else health -= temp;  // Obliczanie obra¿eñ po obronie
        if (health < 0)
            health = 0;

        StatsChanged?.Invoke(); // Powiadomienie o zmianie statystyk
    }

    public int GetWeaponTypeLevel(string weaponType)
    {
        switch (weaponType)
        {
            case "Axe":
                return axeLevel;
            case "Knife":
                return knifeLevel;
            case "Sword":
                return swordLevel;
            case "Mace":
                return maceLevel;
            case "Pistol":
                return pistolLevel;
            case "Shotgun":
                return shotgunLevel;
            case "Rifle":
                return rifleLevel;
            case "SniperRifle": // Dodano obs³ugê SniperRifle
                return sniperRifleLevel;
            default:
                Debug.LogWarning("Unknown weapon type: " + weaponType);
                return 0;
        }
    }

    // Metoda do przyznania doœwiadczenia za skuteczny atak
    public void AddAttackExperience(string weaponType)
    {
        int xpToAdd = 10; // Ustalona iloœæ doœwiadczenia za udany atak

        // Zwiêksz doœwiadczenie w zale¿noœci od typu broni
        switch (weaponType)
        {
            case "Axe":
                AddAxeExperience(xpToAdd);
                break;
            case "Knife":
                AddKnifeExperience(xpToAdd);
                break;
            case "Sword":
                AddSwordExperience(xpToAdd);
                break;
            case "Mace":
                AddMaceExperience(xpToAdd);
                break;
            case "Pistol":
                AddPistolExperience(xpToAdd);
                break;
            case "Shotgun":
                AddShotgunExperience(1);
                break;
            case "Rifle":
                AddRifleExperience(xpToAdd);
                break;
            case "SniperRifle": // Dodano obs³ugê SniperRifle
                AddSniperRifleExperience(xpToAdd);
                break;
            default:
                Debug.LogWarning("Unknown weapon type: " + weaponType);
                break;
        }
    }

    // Metoda do zwiêkszenia doœwiadczenia ogólnego
    public void AddExperience(int amount)
    {
        experience += amount;

        // Sprawdzenie, czy gracz awansowa³ na wy¿szy poziom
        if (experience >= GetExperienceToLevelUp())
        {
            LevelUp();
        }

        StatsChanged?.Invoke(); // Powiadomienie o zmianie statystyk
    }

    // Metoda zwiêkszania doœwiadczenia dla siekier
    public void AddAxeExperience(int amount)
    {
        axeExperience += amount;
        if (axeExperience >= GetExperienceToLevelUpCategory(axeLevel))
        {
            axeLevel++;
            axeExperience = 0;
            attackPower += 1.2f; // Bonus do obra¿eñ siekier za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia dla no¿y
    public void AddKnifeExperience(int amount)
    {
        knifeExperience += amount;
        if (knifeExperience >= GetExperienceToLevelUpCategory(knifeLevel))
        {
            knifeLevel++;
            knifeExperience = 0;
            attackPower += 0.8f; // Bonus do obra¿eñ no¿y za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia dla mieczy
    public void AddSwordExperience(int amount)
    {
        swordExperience += amount;
        if (swordExperience >= GetExperienceToLevelUpCategory(swordLevel))
        {
            swordLevel++;
            swordExperience = 0;
            attackPower += 1.5f; // Bonus do obra¿eñ mieczy za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia dla w³óczni
    public void AddSpearExperience(int amount)
    {
        spearExperience += amount;
        if (spearExperience >= GetExperienceToLevelUpCategory(spearLevel))
        {
            spearLevel++;
            spearExperience = 0;
            attackPower += 1.1f; // Bonus do obra¿eñ w³óczni za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia dla maczug
    public void AddMaceExperience(int amount)
    {
        maceExperience += amount;
        if (maceExperience >= GetExperienceToLevelUpCategory(maceLevel))
        {
            maceLevel++;
            maceExperience = 0;
            attackPower += 1.3f; // Bonus do obra¿eñ maczug za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia dla pistoletów
    public void AddPistolExperience(int amount)
    {
        pistolExperience += amount;
        if (pistolExperience >= GetExperienceToLevelUpCategory(pistolLevel))
        {
            pistolLevel++;
            pistolExperience = 0;
            attackPower += 0.5f; // Bonus do obra¿eñ pistoletów za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia dla strzelb
    public void AddShotgunExperience(int amount)
    {
        shotgunExperience += amount;
        if (shotgunExperience >= GetExperienceToLevelUpCategory(shotgunLevel))
        {
            shotgunLevel++;
            shotgunExperience = 0;
            attackPower += 1f; // Bonus do obra¿eñ strzelb za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia dla karabinów
    public void AddRifleExperience(int amount)
    {
        rifleExperience += amount;
        if (rifleExperience >= GetExperienceToLevelUpCategory(rifleLevel))
        {
            rifleLevel++;
            rifleExperience = 0;
            attackPower += 0.8f; // Bonus do obra¿eñ karabinów za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia dla snajperki
    public void AddSniperRifleExperience(int amount)
    {
        sniperRifleExperience += amount;
        if (sniperRifleExperience >= GetExperienceToLevelUpCategory(sniperRifleLevel))
        {
            sniperRifleLevel++;
            sniperRifleExperience = 0;
            attackPower += 2.0f; // Bonus do obra¿eñ snajperki za awans
        }

        StatsChanged?.Invoke(); // Powiadomienie o zmianie statystyk
    }


    // Metoda zwiêkszania doœwiadczenia w rzucaniu granatów
    public void AddGrenadeExperience(int amount)
    {
        grenadeExperience += amount;
        if (grenadeExperience >= GetExperienceToLevelUpCategory(grenadeLevel))
        {
            grenadeLevel++;
            grenadeExperience = 0;
            grenadeThrowSpeed += 0.1f; // Bonus do szybkoœci rzucania granatów
            grenadeDamageBonus += 0.5f; // Bonus do obra¿eñ granatów
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia w unikaniu
    public void AddEvasionExperience(int amount)
    {
        evasionExperience += amount;
        if (evasionExperience >= GetExperienceToLevelUpCategory(evasionLevel))
        {
            evasionLevel++;
            evasionExperience = 0;
            defense += 0.01f; // Bonus do obrony za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda zwiêkszania doœwiadczenia w leczeniu
    public void AddHealingExperience(int amount)
    {
        healingExperience += amount;
        if (healingExperience >= GetExperienceToLevelUpCategory(healingLevel))
        {
            healingLevel++;
            healingExperience = 0;
            healingEfficiency += 0.1f; // Bonus do efektywnoœci leczenia za awans
        }

        StatsChanged?.Invoke();
    }

    // Metoda u¿ywania przedmiotu leczniczego
    public void UseHealingItem(float baseHealing)
    {
        float actualHealing = baseHealing * healingEfficiency;
        IncreaseHealth(actualHealing);
        AddHealingExperience(10); // Przyk³adowa iloœæ doœwiadczenia za u¿ycie przedmiotu leczniczego
    }

    // Metoda awansu poziomu
    private void LevelUp()
    {
        level++;
        experience = 0;  // Zerowanie doœwiadczenia
        skillPoints++;   // Daj¹c punkt umiejêtnoœci za awans

        // Zwiêkszenie statystyk po awansie
        attackPower += 2f;
        defense += 1f;

        StatsChanged?.Invoke(); // Powiadomienie o zmianie statystyk
    }

    // Obliczenie doœwiadczenia potrzebnego do awansu na kolejny poziom
    private int GetExperienceToLevelUp()
    {
        return 100 * level;  // Przyk³adowa formu³a do zdobycia kolejnego poziomu
    }

    // Obliczenie doœwiadczenia potrzebnego do awansu na kolejny poziom w kategorii
    public int GetExperienceToLevelUpCategory(int currentLevel)
    {
        return 50 * currentLevel; // Przyk³adowa formu³a dla poziomu kategorii
    }


    // Zwrócenie pe³nych statystyk gracza w postaci tekstu
    public string GetStats()
    {
        return $"Level: {level}\nHealth: {health}/{maxHealth}\nExperience: {experience}\nSkill Points: {skillPoints}\n" +
               $"Attack Power: {attackPower}\nDefense: {defense}\n" +
               $"Axe Level: {axeLevel} ({axeExperience}/{GetExperienceToLevelUpCategory(axeLevel)})\n" +
               $"Knife Level: {knifeLevel} ({knifeExperience}/{GetExperienceToLevelUpCategory(knifeLevel)})\n" +
               $"Sword Level: {swordLevel} ({swordExperience}/{GetExperienceToLevelUpCategory(swordLevel)})\n" +
               $"Spear Level: {spearLevel} ({spearExperience}/{GetExperienceToLevelUpCategory(spearLevel)})\n" +
               $"Mace Level: {maceLevel} ({maceExperience}/{GetExperienceToLevelUpCategory(maceLevel)})\n" +
               $"Pistol Level: {pistolLevel} ({pistolExperience}/{GetExperienceToLevelUpCategory(pistolLevel)})\n" +
               $"Shotgun Level: {shotgunLevel} ({shotgunExperience}/{GetExperienceToLevelUpCategory(shotgunLevel)})\n" +
               $"Rifle Level: {rifleLevel} ({rifleExperience}/{GetExperienceToLevelUpCategory(rifleLevel)})\n" +
               $"Sniper Rifle Level: {sniperRifleLevel} ({sniperRifleExperience}/{GetExperienceToLevelUpCategory(sniperRifleLevel)})\n" + // Dodano SniperRifle
               $"Evasion Level: {evasionLevel} ({evasionExperience}/{GetExperienceToLevelUpCategory(evasionLevel)})\n" +
               $"Grenade Level: {grenadeLevel} ({grenadeExperience}/{GetExperienceToLevelUpCategory(grenadeLevel)})\n" +
               $"Grenade Throw Speed: {grenadeThrowSpeed:F2}\nGrenade Damage Bonus: {grenadeDamageBonus:F2}\n" +
               $"Healing Level: {healingLevel} ({healingExperience}/{GetExperienceToLevelUpCategory(healingLevel)})\n" +
               $"Healing Efficiency: {healingEfficiency:F2}";
    }


}

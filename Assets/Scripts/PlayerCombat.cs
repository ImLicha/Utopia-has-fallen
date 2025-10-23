
using UnityEngine;
using Items;
using static ItemData;
using System.Collections;
using TMPro;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField]
    GameObject BulletSpawnPoint;

    public GameObject grenadePrefab;

    [SerializeField]
    GameObject muzzleEffectPrefab;

    [SerializeField]
    GameObject Bullet;

    public float projectileSpeed = 10f;
    public float projectileLifetime = 5f;

    Equipment equipment;
    Inventory inventory;

    private string currentWeaponType = "Melee";
    private string subWeaponType = "None";

    private float lastAttackTime = 0f;

    [SerializeField]
    private float meleeCooldown = 1.0f;
    private float lastMeleeAttackTime = 0f;

    private bool isReloading = false;
    private float reloadTime = 2f;

    [SerializeField]
    TMP_Text ammoCounterText;

    private int currentMagazineAmmo;
    private int maxMagazineAmmo;

    void Start()
    {
        equipment = GetComponent<Equipment>();
        inventory = GetComponent<Inventory>();
        UpdateAmmoDisplay();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) UseWeapon("Rifle");
        if (Input.GetKeyDown(KeyCode.Alpha2)) UseWeapon("Pistol");
        if (Input.GetKeyDown(KeyCode.Alpha3)) UseWeapon("Melee");
        if (Input.GetKeyDown(KeyCode.G)) ThrowGrenade();

        if (Input.GetKeyDown(KeyCode.Mouse0) && !isReloading)
        {
            Attack();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
        }
    }

    // New method to update the ammo counter
    private void UpdateAmmoDisplay()
    {
        if (ammoCounterText != null)
        {
            if (currentWeaponType == "Melee")
            {
                ammoCounterText.text = ""; // Hide ammo counter for melee weapons
            }
            else
            {
                int totalAmmo = GetAvailableAmmo();
                ammoCounterText.text = $"{currentMagazineAmmo}/{maxMagazineAmmo} ({totalAmmo})";
            }
        }
    }

    void UseWeapon(string weaponType)
    {
        if (currentWeaponType == weaponType)
        {
            Debug.Log("Switching to fists.");
            currentWeaponType = "Melee";
            subWeaponType = "None";
            currentMagazineAmmo = 0;
            maxMagazineAmmo = 0;
        }
        else
        {
            Item weapon = equipment.GetWeaponInSlot(weaponType);
            if (weapon != null)
            {
                Debug.Log($"Now using {weaponType}: {weapon.itemDataContainer.name}");
                currentWeaponType = weaponType;
                subWeaponType = GetItemSubCategory(weapon);

                maxMagazineAmmo = weapon.itemDataContainer.capacity;
                currentMagazineAmmo = maxMagazineAmmo; // Initially fill the magazine
            }
            else
            {
                Debug.LogWarning($"No weapon equipped in {weaponType} slot!");
            }
        }
        UpdateAmmoDisplay(); // Update display when switching weapons
    }

    private Item FindAmmoInInventory()
    {
        foreach (Item item in inventory.items)
        {
            if (item.itemDataContainer.type == ItemType.Ammo)
            {
                return item;
            }
        }
        return null;
    }

    private int GetAvailableAmmo()
    {
        Item ammo = FindAmmoInInventory();
        if (ammo != null)
        {
            return ammo.quantity;
        }
        return 0;
    }

    private bool ConsumeAmmo(int amount)
    {
        Item ammo = FindAmmoInInventory();
        if (ammo != null && ammo.quantity >= amount)
        {
            Item tempAmmo = new Item(ammo.itemDataContainer);
            tempAmmo.quantity = amount;

            bool removed = false;
            for (int i = 0; i < amount; i++)
            {
                removed = inventory.RemoveItem(tempAmmo);
                if (!removed) break;
            }
            UpdateAmmoDisplay(); // Update display after consuming ammo
            return removed;
        }
        return false;
    }

    IEnumerator Reload()
    {
        Item weapon = equipment.GetWeaponInSlot(currentWeaponType);
        if (weapon != null && weapon.itemDataContainer.type != ItemType.Melee)
        {
            if (!isReloading && currentMagazineAmmo < maxMagazineAmmo)
            {
                int availableAmmo = GetAvailableAmmo();

                if (availableAmmo <= 0)
                {
                    Debug.Log("No ammunition available in inventory!");
                    yield break;
                }

                isReloading = true;
                Debug.Log("Reloading...");

                yield return new WaitForSeconds(reloadTime);

                int ammoNeeded = maxMagazineAmmo - currentMagazineAmmo;
                int ammoToLoad = Mathf.Min(ammoNeeded, availableAmmo);

                if (ConsumeAmmo(ammoToLoad))
                {
                    currentMagazineAmmo += ammoToLoad;
                    Debug.Log($"Reload complete. Magazine: {currentMagazineAmmo}/{maxMagazineAmmo}");
                    UpdateAmmoDisplay(); // Update display after reload
                }
                else
                {
                    Debug.Log("Failed to consume ammunition from inventory!");
                }

                isReloading = false;
            }
            else
            {
                Debug.Log("Magazine is already full or melee weapon doesn't need reload.");
            }
        }
    }

    void Attack()
    {
        Item weapon = equipment.GetWeaponInSlot(currentWeaponType);
        if (weapon != null)
        {
            if ((weapon.itemDataContainer.type == ItemData.ItemType.Rifle ||
                 weapon.itemDataContainer.type == ItemData.ItemType.Pistol) &&
                currentMagazineAmmo > 0)
            {
                if (Time.time >= lastAttackTime + weapon.itemDataContainer.firerate)
                {
                    lastAttackTime = Time.time;

                    switch (weapon.itemDataContainer.type)
                    {
                        case ItemData.ItemType.Rifle:
                            if (subWeaponType == "Shotgun")
                            {
                                currentMagazineAmmo--;
                                ShotgunMode();
                            }
                            else
                            {
                                currentMagazineAmmo--;
                                FireProjectile();
                            }
                            break;

                        case ItemData.ItemType.Pistol:
                            currentMagazineAmmo--;
                            FireProjectile();
                            break;

                        case ItemData.ItemType.Melee:
                            PerformMeleeAttack();
                            break;
                    }

                    UpdateAmmoDisplay(); // Update display after shooting

                    if (currentMagazineAmmo <= 0)
                    {
                        StartCoroutine(Reload());
                    }
                }
            }
            else if (weapon.itemDataContainer.type == ItemData.ItemType.Melee)
            {
                PerformMeleeAttack();
            }
            else if (currentMagazineAmmo <= 0)
            {
                Debug.Log("No ammunition in magazine.");
                StartCoroutine(Reload());
            }
        }
        else
        {
            Debug.LogWarning($"No weapon equipped in {currentWeaponType} slot, performing melee attack.");
            PerformMeleeAttack();
        }
    }

    void PerformMeleeAttack()
    {
        // Sprawdzenie, czy od ostatniego ataku wrêcz min¹³ czas cooldownu
        if (Time.time >= lastMeleeAttackTime + meleeCooldown)
        {
            lastMeleeAttackTime = Time.time; // Zaktualizuj czas ostatniego ataku

            Debug.Log("Player performs a melee attack!");

            // Zasiêg ataku, obra¿enia, promieñ wykrywania
            float attackRange = 2f; // Zasiêg ataku
            float attackDamage = 2f; // Bazowe obra¿enia
            float attackRadius = 1f; // Promieñ obszaru wykrywania przeciwników

            // Sprawdzenie kolizji z przeciwnikami w zasiêgu
            Collider[] hitColliders = Physics.OverlapSphere(transform.position + transform.forward * attackRange, attackRadius, LayerMask.GetMask("Entity"));

            if (hitColliders.Length == 0)
            {
                Debug.Log("No targets detected within melee range.");
            }

            foreach (Collider hitCollider in hitColliders)
            {
                Debug.Log($"Detected object: {hitCollider.name}");

                // SprawdŸ, czy trafiony obiekt to przeciwnik (np. posiada komponent Stats)
                Stats targetStats = hitCollider.GetComponent<Stats>();
                if (targetStats != null)
                {
                    targetStats.AddAttackExperience("Melee");
                    targetStats.TakeDamage(attackDamage);

                    Debug.Log($"Hit {hitCollider.name} for {attackDamage} damage!");
                }
                else
                {
                    Debug.Log($"Object {hitCollider.name} does not have Stats component.");
                }
            }

            // Opcjonalnie: dodaj animacjê lub efekty wizualne
            // GetComponent<PlayerMovement>().TriggerMeleeAttackAnimation();
        }
        else
        {
            Debug.Log("Melee attack is on cooldown!");
        }
    }




    void ThrowGrenade()
    {
        // Tworzymy granat w punkcie startowym
        GameObject grenade = Instantiate(grenadePrefab, BulletSpawnPoint.transform.position, BulletSpawnPoint.transform.rotation);

        // Pobieramy kierunek rzutu (np. w kierunku, w którym patrzy gracz)
        Vector3 throwDirection = transform.forward;

        GetComponent<Stats>().AddGrenadeExperience(10);

        // Rzucamy granat
        grenade.GetComponent<Grenade>().Throw(throwDirection);
    }

    void FireProjectile()
    {
        float raycastRange = 100f; // Maksymalny zasiêg strza³u
        float spreadAngle = 2f; // K¹t rozrzutu w stopniach
        float damage = 10f;

        // Dodaj losowoœæ do kierunku wystrza³u
        Quaternion spreadRotation = Quaternion.Euler(
            BulletSpawnPoint.transform.rotation.eulerAngles +
            new Vector3(Random.Range(-spreadAngle, spreadAngle), Random.Range(-spreadAngle, spreadAngle), 0)
        );

        Vector3 rayDirection = spreadRotation * Vector3.forward;

        // Perform the raycast
        if (Physics.Raycast(BulletSpawnPoint.transform.position, rayDirection, out RaycastHit hit, raycastRange))
        {
            // Log the object hit (optional)
            Debug.Log("Hit: " + hit.collider.name);

            // Apply damage or other effects to the hit object
            var target = hit.collider.GetComponent<Stats>(); // Przyk³adowy skrypt celu
            if (target != null)
            {
                GetComponent<Stats>().AddAttackExperience(subWeaponType);
                target.TakeDamage(damage + target.GetWeaponTypeLevel(subWeaponType)); // Wywo³aj funkcjê obra¿eñ
            }

            // Optional: Visualize the hit with a debug line
            Debug.DrawLine(BulletSpawnPoint.transform.position, hit.point, Color.blue, 1f);
        }
        else
        {
            // Optional: Visualize a missed shot
            Debug.DrawRay(BulletSpawnPoint.transform.position, rayDirection * raycastRange, Color.red, 1f);
        }

        // Instantiate and play muzzle effect
        if (muzzleEffectPrefab != null)
        {
            GameObject muzzleEffect = Instantiate(muzzleEffectPrefab, BulletSpawnPoint.transform.position, BulletSpawnPoint.transform.rotation);
            ParticleSystem particleSystem = muzzleEffect.GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                particleSystem.Play();
            }
            Destroy(muzzleEffect, 2f); // Cleanup after effect is done
        }
    }

    void ShotgunMode()
    {
        int pellets = 5; // Number of projectiles in a shotgun spread
        float spreadAngle = 5f; // Angle between each projectile
        float raycastRange = 50f; // Maximum range of the raycast
        float damagePerPellet = 10f;
        for (int i = 0; i < pellets; i++)
        {
            // Calculate rotation for each raycast
            Quaternion spreadRotation = Quaternion.Euler(
                BulletSpawnPoint.transform.rotation.eulerAngles +
                new Vector3(Random.Range(-spreadAngle, spreadAngle), Random.Range(-spreadAngle, spreadAngle), 0)
            );

            // Define the direction for the raycast
            Vector3 rayDirection = spreadRotation * Vector3.forward;

            // Perform the raycast
            if (Physics.Raycast(BulletSpawnPoint.transform.position, rayDirection, out RaycastHit hit, raycastRange))
            {
                // Log the object hit (optional)
                Debug.Log("Hit: " + hit.collider.name);

                // Apply damage or other effects to the hit object
                var target = hit.collider.GetComponent<Stats>(); // Example target script
                if (target != null)
                {
                    GetComponent<Stats>().AddAttackExperience(subWeaponType);
                    target.TakeDamage(damagePerPellet); // Call a custom damage function
                }
                Debug.DrawRay(BulletSpawnPoint.transform.position, rayDirection * raycastRange, Color.blue, 1f);
            }
            else
            {
                // Optional: Visualize missed shots
                Debug.DrawRay(BulletSpawnPoint.transform.position, rayDirection * raycastRange, Color.red, 1f);
            }
        }
        // Play muzzle effect
        if (muzzleEffectPrefab != null)
        {
            GameObject muzzleEffect = Instantiate(muzzleEffectPrefab, BulletSpawnPoint.transform.position, BulletSpawnPoint.transform.rotation);
            ParticleSystem particleSystem = muzzleEffect.GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                particleSystem.Play();
            }
            Destroy(muzzleEffect, 2f);
        }
    }
    string GetItemSubCategory(Item item)
    {
        string subcategory = string.Empty;

        switch (item.itemDataContainer.type)
        {
            case ItemType.Rifle:
                switch (item.itemDataContainer.rifleType)
                {
                    case RifleType.Rifle:
                        subcategory = "Rifle";
                        break;
                    case RifleType.Shotgun:
                        subcategory = "Shotgun";
                        break;
                    case RifleType.SniperRifle:
                        subcategory = "SniperRifle";
                        break;
                }
                break;

            case ItemType.Pistol:
                switch (item.itemDataContainer.pistolType)
                {
                    case PistolType.Pistol:
                        subcategory = "Pistol";
                        break;
                }
                break;

            case ItemType.Melee:
                switch (item.itemDataContainer.meleeType)
                {
                    case MeleeType.Mace:
                        subcategory = "Mace";
                        break;
                    case MeleeType.Knife:
                        subcategory = "Knife";
                        break;
                    case MeleeType.Sword:
                        subcategory = "Sword";
                        break;
                    case MeleeType.Spear:
                        subcategory = "Spear";
                        break;
                    case MeleeType.Axe:
                        subcategory = "Axe";
                        break;
                }
                break;

            default:
                Debug.Log($"Unknown item type.");
                break;
        }

        return subcategory;
    }

    public string GetCurrentWeaponType()
    {
        return currentWeaponType;
    }
}

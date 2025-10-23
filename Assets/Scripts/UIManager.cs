using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region Singleton
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    public static UIManager instance;

    public Stats playerStats;

    // S³ownik przechowuj¹cy wszystkie panele UI
    public Dictionary<string, UIElement> uiElements = new Dictionary<string, UIElement>();

    private void Start()
    {
        // Ukryj wszystkie UI na pocz¹tku
        foreach (var element in uiElements.Values)
        {
            element.panel.SetActive(false);
        }

        if (playerStats != null)
        {
            playerStats.StatsChanged += UpdateStatsUI;
        }
    }

    private void OnDestroy()
    {
        if (playerStats != null)
        {
            playerStats.StatsChanged -= UpdateStatsUI;
        }
    }

    // Metoda do dodawania UI elementu do s³ownika
    public void RegisterUIElement(string elementName, GameObject panel, TMP_Text textComponent)
    {
        if (!uiElements.ContainsKey(elementName))
        {
            UIElement newElement = new UIElement(panel, textComponent);
            uiElements.Add(elementName, newElement);
        }
    }

    // Metoda do pobierania UI elementu przez nazwê i typ (np. LootUI)
    public T GetUIElement<T>(string elementName) where T : MonoBehaviour
    {
        if (uiElements.ContainsKey(elementName))
        {
            // Przekszta³camy panel w typ T, zak³adaj¹c, ¿e panel jest odpowiedniego typu
            return uiElements[elementName].panel.GetComponent<T>();
        }
        else
        {
            Debug.LogWarning($"UI Element o nazwie {elementName} nie zosta³ znaleziony.");
            return null;
        }
    }

    // Metoda aktualizuj¹ca UI statystyk gracza
    private void UpdateStatsUI()
    {
        if (playerStats != null && uiElements.ContainsKey("Stats"))
        {
            // uiElements["Stats"].textComponent.text = playerStats.GetStats();
        }
    }

    // Ogólna metoda otwieraj¹ca UI element
    public void OpenUIElement(string elementName, string description)
    {
        if (uiElements.ContainsKey(elementName))
        {
            uiElements[elementName].panel.SetActive(true);
            uiElements[elementName].textComponent.text = description;
        }
    }

    // Ogólna metoda zamykaj¹ca UI element
    public void CloseUIElement(string elementName)
    {
        if (uiElements.ContainsKey(elementName))
        {
            uiElements[elementName].panel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("Stats UI Opened!");
            OpenUIElement("Stats", "Player Stats!");
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("Inventory UI and Equipment UI Opened!");
            OpenUIElement("Equipment", "Equipment");
            OpenUIElement("Inventory", "Inventory");
        }

        // Zamkniêcie aktywnych UI elementów, np. przycisk ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            foreach (var element in uiElements)
            {
                if (element.Value.panel.activeSelf)
                {
                    element.Value.panel.SetActive(false);
                }
            }
        }
    }

    // Struktura przechowuj¹ca UI element (panel i tekst)
    public struct UIElement
    {
        public GameObject panel;
        public TMP_Text textComponent;

        public UIElement(GameObject panel, TMP_Text textComponent)
        {
            this.panel = panel;
            this.textComponent = textComponent;
        }
    }
}

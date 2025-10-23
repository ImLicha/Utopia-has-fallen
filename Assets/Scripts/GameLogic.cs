using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLogic : MonoBehaviour
{
    [SerializeField] Transform spawnPoint;

    List<GameObject> allEnemiesToKill = new();

    [SerializeField] LevelGenerator levelGenerator;

    Enemy enemy;

    public static GameLogic instance;

    private void Awake()
    {
        if(instance == null) instance = this;
        else Destroy(instance);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //allEnemiesToKill.Add(enemy);
    }

    bool isReloading = false;

    void Update()
    {
        if (GetComponent<Stats>().health <= 0 && !isReloading)
        {
            isReloading = true;
            StartCoroutine(ReloadScene());
        }

        if (allEnemiesToKill.Count == 0 && !isReloading)
        {
            isReloading = true;
            StartCoroutine(ReloadScene());
        }
    }

    IEnumerator ReloadScene()
    {
        yield return new WaitForSeconds(1f); // Czekaj 1 sekundê
        SceneManager.LoadScene("GameScene");
    }


    public void AddToEnemyList(List<GameObject> enemy)
    {
        enemy.ForEach(go =>
        {
            allEnemiesToKill.Add(go);
        });
        //allEnemiesToKill.
    }

    public void RemoveGameObjectFromList(GameObject enemy)
    {
        allEnemiesToKill.Remove(enemy);
    }
}

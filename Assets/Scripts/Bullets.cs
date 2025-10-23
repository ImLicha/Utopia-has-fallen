using UnityEngine;
using UnityEngine.SceneManagement;

public class Bullets : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Przeciwnik trafiony!");
            //GameLogic.instance.Die();
            Destroy(gameObject);
            // OnDeath.SaveHighScore();
            //SceneManager.LoadScene("SampleScene");
        }
        else
        {
            Destroy(gameObject);
        }
        //else
        //{
        //    Debug.Log("Pocisk trafi� w co� innego.");
        //}
    }
}

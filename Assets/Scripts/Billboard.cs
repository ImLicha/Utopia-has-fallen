using UnityEngine;

public class Billboard : MonoBehaviour
{
    Transform camera;

    private void Start()
    {
        camera = Camera.main.transform;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.LookAt(transform.position + camera.forward);
    }
}

using UnityEngine;

public class MenuCharacterController : MonoBehaviour
{
    private bool canvEnabled => canvas != null ? canvas.gameObject.activeSelf : false;
    private Canvas canvas;
    private void Start()
    {
        canvas = transform.GetChild(0).GetComponent<Canvas>();
    }

    void Update()
    {
        if (!canvEnabled)
            HandleOpenCanvas();
        else HandleCloseCanvas();
    }

    void HandleOpenCanvas()
    {
        if (Input.GetKey(KeyCode.Mouse0))
            canvas.gameObject.SetActive(true);
    }

    void HandleCloseCanvas()
    {
        if (Input.GetKey(KeyCode.Escape))
            canvas.gameObject.SetActive(false);
    }
}

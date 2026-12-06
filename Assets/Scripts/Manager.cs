using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Manager : MonoBehaviour
{
    // This is the manager for the UI, and anything else that needs an external script managing it.

    public GameObject startScreen;
    public GameObject endScreen;


    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void startGame()
    {
        startScreen.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;



    }
    private void OnCollisionEnter(Collision collision)
    {
       
            endScreen.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        
    }


}

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonOptions : MonoBehaviour
{
    public GameObject ControlsMenu;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void LoadScene()
    {
        
        SceneManager.LoadScene("Game Scene");
    
    
    
    }



    public void ShowControlMenu()
    {
        
        ControlsMenu.SetActive(true);
        
   
   
    }


    public void HideControlMenu()
    {
        
   
        ControlsMenu.SetActive(false);
   
   
    }



}

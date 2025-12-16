using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {


    }


    //THIS FUNCTION RESTARTS THE GAME//

    public void Restart()
    {


        Debug.Log("RESTART CLICKED");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);



    }




}







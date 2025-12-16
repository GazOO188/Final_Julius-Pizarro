using UnityEngine;

public class RotateToFacePlayer : MonoBehaviour
{
    
    //GET THE TRANSFORM OF THE PLAYER TO ROTATR TOWARDS
    public Transform Player;
    
   
    void Awake()
    {
        
        Player = GameObject.Find("Player").GetComponent<Transform>();
   
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        
        if(Player == null)
        {
            return;   
        
        }

        //GET THE DIRECTION TO THE PLAYER//

        Vector3 direction = Player.position - transform.position;


        direction.y = 0;


        if(direction != Vector3.zero)
        {
            
            transform.rotation = Quaternion.LookRotation(direction);
        
        
        }




    }



}

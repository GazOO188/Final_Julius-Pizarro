using System.Collections;
using UnityEngine;

public class Disappear : MonoBehaviour
{
    //MAKE THE WOMAN DISAPPEAR WHEN PLAYER COLLIDES WITH TRIGGER//


    //REFERENCE TO PLAYER SCRIPT//

    public PlayerMovement Pm;

    public TimerCountdown TC;

    public GameObject Woman;


    public Transform player;





    public float rotationSpeed = 5f;


 




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

       



    }


    void LateUpdate()
    {

        //Get the direction to the Player//
        Vector3 direction = player.position - transform.position;
        
        direction.y = 0; // ignore vertical differences
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }


    }


    public IEnumerator Vanish()
    {
        yield return new WaitForSeconds(0f);

        if (Pm.disappear)
        {

            yield return new WaitForSeconds(0.9f);





        }



    }


    




}

using System.Collections.Generic;
using UnityEngine;

public class SpawnAtRandomLocations : MonoBehaviour
{
    //MAKE THE WOMAN SPAWN AT RANDOM LOCATIONS//


    public List<Vector3> Locations= new List<Vector3>();


    public GameObject Woman;



    public PlayerMovement PM;


    private int lastIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {



    }

    // Update is called once per frame
    void Update()
    {

    if (PM.disappear)
    {
        //SpawnAtRandomPosition();
        PM.disappear = false; // reset
    }

    }


    //THIS FUNCTION PICKS A RANDOM NUMBER (INDEX) IN THE LOCATION LIST AND SETS THE POSITION OF THE EVIL WOMAN//
   public void SpawnAtRandomPosition()
   {
    if (Locations.Count == 0) return; // safety check

    int randomIndex;
    do
    {
        randomIndex = Random.Range(0, Locations.Count);
    } while (randomIndex == lastIndex && Locations.Count > 1);

    Woman.transform.position = Locations[randomIndex];
    lastIndex = randomIndex;
   
   }


}

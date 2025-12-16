using System.Threading;
using UnityEngine;
using UnityEngine.AI;

public class UVGuideLight : MonoBehaviour
{
    public Transform player;
    public Transform woman;
    public LineRenderer line;

    private NavMeshPath path;

    public Color hexCode;


    public UvLIght UV;

    public TimerCountdown TC;

    public ChooseObjtoHide COTH;

    public PlayerMovement PM;

    public float stopDistance = 8f;



    //REFERENCE TO NIGHT3 AREA//


    public GameObject Night3Area;

    void Start()
    {
        path = new NavMeshPath();
      


        if (ColorUtility.TryParseHtmlString("8C8A16", out hexCode))
        {
            line.startColor = hexCode;
            line.endColor = hexCode;
        }
   
    }

    void Update()
    {
       float distToWoman = Vector3.Distance(player.position, woman.position);

    // ---- NIGHT 1 PATH TO WOMAN ----
    if (UV.InUVMode && PM.GameStarted)
    {
        if (NavMesh.CalculatePath(player.position, woman.position, NavMesh.AllAreas, path))
        {
            line.positionCount = path.corners.Length;
            line.SetPositions(path.corners);
            line.enabled = true;
        }
    }
    // Disable when close
    else if (distToWoman <= stopDistance)
    {
        line.enabled = false;
    }

    // ---- PATH TO NIGHT 3 AREA ----
    else if (COTH.Night3CanStart && UV.InUVMode && !PM.CanTurnOFFUVPath)
    {
        if (NavMesh.CalculatePath(player.position, Night3Area.transform.position, NavMesh.AllAreas, path))
        {
            line.positionCount = path.corners.Length;
            line.SetPositions(path.corners);
            line.enabled = true;
        }
    }
    else
    {
        if (!UV.InUVMode || PM.FoundNight3Area)
        {
            line.enabled = false;
        }
    }
}
}

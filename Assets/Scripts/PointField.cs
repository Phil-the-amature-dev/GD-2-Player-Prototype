using System.Runtime.CompilerServices;
using UnityEngine;

public class PointField : MonoBehaviour
{

    public PlayerMovement p1;
    public PlayerMovement p2;

    private float p1TimeStamp;
    private float p2TimeStamp;

    public void FetchPlayers (PlayerMovement p1, PlayerMovement p2)
    {
        this.p1 = p1;
        this.p2 = p2;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

        p1TimeStamp = 0;
        p2TimeStamp = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (p1.inField && Time.time - p1TimeStamp > p1.getPointFrequency)
        {
            GameManager.instance.UpdateScore(1, p1.getPointFieldCount);
            p1TimeStamp = Time.time;
        }

        if (p2.inField && Time.time - p2TimeStamp > p2.getPointFrequency)
        {
            GameManager.instance.UpdateScore(2, p2.getPointFieldCount);
            p2TimeStamp = Time.time;
        }
    }




    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<PlayerMovement>().Equals(p1))
        {
            p1.inField = true;
        }
        else if (other.gameObject.GetComponent<PlayerMovement>().Equals(p2))
        {
            p2.inField = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<PlayerMovement>().Equals(p1))
        {
            p1.inField = false;
        }
        else if (other.gameObject.GetComponent<PlayerMovement>().Equals(p2))
        {
            p2.inField = false;
        }
    }
}

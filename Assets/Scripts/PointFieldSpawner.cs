using UnityEditor;
using UnityEngine;

public class PointFieldSpawner : MonoBehaviour
{
    [SerializeField] private PointField field;
    [SerializeField] private GameObject[] spawns;

    private PlayerMovement p1;
    private PlayerMovement p2;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FirstInstantiate(PlayerMovement p1, PlayerMovement p2)
    {
        this.p1 = p1;
        this.p2 = p2;
        field = Instantiate(field, spawns[0].transform.position, transform.rotation);
        field.FetchPlayers(p1, p2);
    }

    public void MoveSpawner()
    {
        Vector3 nextPosition = new Vector3();
        nextPosition = spawns[Random.Range(0, spawns.Length)].transform.position;
        if (transform.position != nextPosition)
        {
            field.transform.position = transform.position;


            transform.position = nextPosition;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        MoveSpawner();
    }
}

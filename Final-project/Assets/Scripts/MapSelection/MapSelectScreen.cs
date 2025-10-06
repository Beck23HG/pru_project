using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MapSelectScreen : MonoBehaviour
{
    [SerializeField]
    GameObject selector;

    [SerializeField]
    GameObject[] row1;

    [SerializeField]
    GameObject[] row2;
    
    const int cols = 2;
    const int rows = 2;

    Vector2 positionIndex;
    GameObject currentSlot;

    [SerializeField] AudioSource musicSource;
    public AudioClip Effect;
    public AudioClip Select;

    bool isMoving = false;

    public GameObject[,] grid = new GameObject[cols, rows];

    // Start is called before the first frame update
    void Start()
    {
        AddRowToGrid(0, row1);
        AddRowToGrid(1, row2);

        positionIndex = new Vector2(0, 0);
        currentSlot = grid[0, 0];
    }

    void AddRowToGrid(int index, GameObject[] row)
    {
        for(int i = 0; i < 2; i++) 
        {
            grid[index, i] = row[i];
        }
    }
    // Update is called once per frame
    void Update()
    {
        float xAxis = Input.GetAxisRaw("Horizontal");
        float yAxis = Input.GetAxisRaw("Vertical");

        if(xAxis < 0)
        {
            //input left
            MoveSelector("left");
        }
        else if(xAxis > 0)
        {
            //input right
            MoveSelector("right");
        }
        else if(yAxis < 0)
        {
            //input down
            MoveSelector("down");
        }
        else if(yAxis > 0)
        {
            //input up
            MoveSelector("up");
        }

        if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Mouse0))
        {
            musicSource.clip = Select;
            musicSource.Play();
            string mapID = currentSlot.GetComponent<MapSlection>().mapID;
            SceneManager.LoadScene(mapID);
        }
    }

    void MoveSelector(string direction)
    {
        musicSource.clip = Effect;
        musicSource.Play();
        if (isMoving==false)
        {
            isMoving = true;

            if (direction == "right")
            {
                if(positionIndex.x < cols - 1)
                {
                    positionIndex.x += 1;
                }
            }
            else if(direction == "left")
            {
                if (positionIndex.x > 0)
                {
                    positionIndex.x -= 1;
                }
            }
            else if(direction == "up")
            {
                if (positionIndex.y > 0)
                {
                    positionIndex.y -= 1;
                }
            }
            else if(direction == "down")
            {
                if(positionIndex.y < rows - 1)
                {
                    positionIndex.y += 1;
                }
            }

            currentSlot = grid[(int)positionIndex.y, (int)positionIndex.x];
            selector.transform.position = currentSlot.transform.position;

            Invoke("ResetMoving", 0.2f);
        }
    }

    void ResetMoving()
    {
        isMoving = false;
    }
}

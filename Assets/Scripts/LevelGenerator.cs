using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public Transform player;
    public GameManager gameManager;

    public GameObject floorTile;
    public GameObject ceilingTile;
    public GameObject spike;
    public GameObject wall;
    public GameObject coin;
    public GameObject gem;

    float tileWidth = 2f;
    float nextX = -12f; 
    int safeTiles = 14; 
    float coinY = -3f;

    void Start()
    {

    }

    void Update()
    {
       
        while (nextX < player.position.x + 24)
        {
            if (safeTiles > 0) {
                SpawnSafeColumn();
                safeTiles = safeTiles - 1;
            }
            else
            {
                SpawnObstacle();
                safeTiles = 8 - gameManager.difficulty + Random.Range(0, 3);

                if (Random.value < 0.5f) coinY = -3f;
                else coinY = 3;
            }
        }
    }

    void SpawnSafeColumn()
    {
        Spawn(floorTile, nextX, -4.5f, false);
        Spawn(ceilingTile, nextX, 4.5f, false);

        if (nextX > 4) 
        {
            if (Random.value < 0.06f) // gems are rare
            {
                Spawn(gem, nextX, 0, false);
            }
            else if (Random.value < 0.6f)
            {
                Spawn(coin, nextX, coinY, false);
            }
        }

        nextX = nextX + tileWidth;
    }

    
    void SpawnObstacle()
    {
        int type;
        if (gameManager.difficulty < 2)
        {
            type = Random.Range(0, 2);
        }
        else if (gameManager.difficulty < 3) {
            type = Random.Range(0, 4);
        }
        else
            type = Random.Range(0, 6);

        
        if (type == 0)
        {
            GameObject f = Instantiate(floorTile, new Vector3(nextX, -4.5f, 0), Quaternion.identity);
            Destroy(f, 20);
            GameObject c = Instantiate(ceilingTile, new Vector3(nextX, 4.5f, 0), Quaternion.identity);
            Destroy(c, 20);
            GameObject s = Instantiate(spike, new Vector3(nextX, -3.375f, 0), Quaternion.identity); // took a lot of tries to get this number right
            Destroy(s, 20);
            nextX = nextX + 2;
        }
        else if (type == 1)
        {
            GameObject f = Instantiate(floorTile, new Vector3(nextX, -4.5f, 0), Quaternion.identity);
            Destroy(f, 20);
            GameObject c = Instantiate(ceilingTile, new Vector3(nextX, 4.5f, 0), Quaternion.identity);
            Destroy(c, 20);
            GameObject s = Instantiate(spike, new Vector3(nextX, 3.375f, 0), Quaternion.Euler(0, 0, 180)); // upside down spike
            Destroy(s, 20);
            nextX = nextX + 2;
        }
        else if (type == 2)
        {
            // gap in floor
            Spawn(ceilingTile, nextX, 4.5f, false);
            Spawn(ceilingTile, nextX + tileWidth, 4.5f, false);
            nextX += tileWidth * 2;
        }
        else if (type == 3)
        {
            // gap in ceiling
            Spawn(floorTile, nextX, -4.5f, false);
            Spawn(floorTile, nextX + 2, -4.5f, false);
            nextX += 4;
        }
        else if (type == 4)
        {
            GameObject f = Instantiate(floorTile, new Vector3(nextX, -4.5f, 0), Quaternion.identity);
            Destroy(f, 20);
            GameObject c = Instantiate(ceilingTile, new Vector3(nextX, 4.5f, 0), Quaternion.identity);
            Destroy(c, 20);
            GameObject w = Instantiate(wall, new Vector3(nextX, -3, 0), Quaternion.identity);
            Destroy(w, 20);
            nextX = nextX + 2;
        }
        else
        {
            Spawn(floorTile, nextX, -4.5f, false);
            Spawn(ceilingTile, nextX, 4.5f, false);
            Spawn(wall, nextX, 3f, true);
            nextX += tileWidth;
        }
    }

    void Spawn(GameObject prefab, float x, float y, bool upsideDown)
    {
        Quaternion rot = Quaternion.identity;
        if (upsideDown == true)
        {
            rot = Quaternion.Euler(0, 0, 180);
        }

        GameObject obj = Instantiate(prefab, new Vector3(x, y, 0), rot);
        Destroy(obj, 20f); 
    }
}

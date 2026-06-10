using UnityEngine;
using System.Collections.Generic;


public enum TileType
{
    Goal,
    Crate,
    Player,
    Wall,
    Floor
}
/*
 * 
 * 
 * 
 */
public interface ITileType
{
    TileType Type { get; }
}

public class Goal : ITileType
{
    private TileType Type => TileType.Goal;
    private bool isFull { get; } = false;
}

public class  Crate : ITileType
{
    private TileType Type => TileType.Crate;
}

public class Player : ITileType
{
    private TileType Type => TileType.Player;
    private var position(int i, int j) { get; };
    Player(int x, int y)
    {
        position = (x, y);
    }
}

public class Wall : ITileType
{
    private TileType Type => TileType.Wall;  
}

public class Floor : ITileType
{
    private TileType Type => TileType.Floor;
}
/*
 * 
 * 
 * 
 */
public class S_GridManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    var grid;
    TextAsset txt;
    [SerializedField]
    pint level;

    void Awake()
    {

    }

    void Start()
    {
        LoadLevel("Level" + level);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadLevel(string levelName)
    {
        txt = Resources.Load<TextAsset>("Levels/" + levelName);
        string[] lines = txt.text.Split('\n');
        grid = new ITileType[lines.Length, lines[0].Length];
        for (int i = 0; i < lines.Length; i++)
        {
            for (int j = 0; j < lines[i].Length; j++)
            {
                switch (lines[i][j])
                {
                    case '.':
                        grid[i, j] = new Goal();
                        break;
                    case '$':
                        grid[i, j] = new Crate();
                        break;
                    case '@':
                        grid[i, j] = new Player();
                        break;
                    case '#':
                        grid[i, j] = new Wall();
                        break;
                    case ' ':
                        grid[i, j] = new Floor();
                        break;
                }
            }
        }
    }
}

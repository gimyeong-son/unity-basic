using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MainScript : MonoBehaviour
{
    GameObject prefab;

    public List<Player> players = new List<Player>();
    void Start()
    {
        prefab = Resources.Load<GameObject>("Prefabs/Player");
        for(int i = 0; i < 5; i++)
            CreatePlayer();
    }

    void CreatePlayer()
    {
        GameObject go = Object.Instantiate(prefab); // 프리팹을 복제해 인스턴스를 만든다.
        go.name = prefab.name;

        Player player = go.GetComponent<Player>();
        players.Add(player);
    }
    
}

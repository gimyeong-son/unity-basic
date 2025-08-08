using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MainScript : MonoBehaviour
{
    public Sprite sprite;
    public List<Player> players = new List<Player>();
    void Start()
    {
        for(int i = 0; i < 10; i++)
        {
            CreatePlayer();
        }

        int idx = Random.Range(0, 9);
        RemovePlayer(players[idx]);
    }

    void Update()
    {
        foreach(Player player in players)
        {
            if(player == null)
            {
                continue; // player가 null인 경우를 처리
            }
            GameObject go = player.gameObject;
        }
    }

    // 반드시 만든쪽에서 소멸 또한 관리해야 한다.
    // 리스트형태로 관리하는 것이 생성 소멸등의 관리에 용이하며 정석적인 방법이다.
    void CreatePlayer()
    {
        GameObject go = new GameObject();
        go.name = "Player";
        go.tag = "Player";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        //SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Color.green;

        Player player = go.AddComponent<Player>();
        player.level = 2;
        //go.SetActive(false);  게임 오브젝트 비활성화
        //player.enabled = false; 컴포넌트 비활성화
        
        players.Add(player);

        //GameObject.Destroy(go, 3);
    }

    void RemovePlayer(Player player)
    {
        GameObject.Destroy(player.gameObject);
        players.Remove(player);
    }
    
}

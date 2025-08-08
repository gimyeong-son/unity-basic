using UnityEngine;

public class Player : MonoBehaviour
{
    public int level = 1;
    public int hp = 100;
    public int damage = 10;

    void Start()
    {
        GameObject go = gameObject;
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        sr.color = Color.blue;

        Transform t = transform;
        t.position = new Vector3(5, 0, 0);
    }

    void Update()
    {

    }
}

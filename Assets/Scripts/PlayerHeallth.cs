using UnityEngine;

public class PlayerHeallth : MonoBehaviour
{

    public Health health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = new Health(100, 100);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

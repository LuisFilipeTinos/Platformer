using System;
using UnityEngine;

public class BackgroundMovement : MonoBehaviour
{
    [SerializeField]
    MeshRenderer meshRendererBg;

    [SerializeField]
    float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRendererBg = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        meshRendererBg.material.mainTextureOffset += new Vector2(
            speed * Time.deltaTime,
            speed * Time.deltaTime
        );
    }
}

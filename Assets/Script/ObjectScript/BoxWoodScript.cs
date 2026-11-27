using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxWoodScript : MonoBehaviour
{
    Animator animator;
    int openBoxHash;
    int plugBoardLidOpenHash;

    [Header("Box Details")]
    [SerializeField] BoxCollider lidCollider;
    [SerializeField] BoxCollider plugBoardFlapCollider;

private Material mat;

    private void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        mat = rend.material;

        Debug.Log("Shader: " + mat.shader.name);
        Debug.Log("Has BaseColor: " + mat.HasProperty("_BaseColor"));


    Debug.Log($@"Shader: {mat.shader.name}
        Has BaseColor: {mat.HasProperty("_BaseColor")}
        Surface: {mat.GetFloat("_Surface")}
        Blend: {mat.GetFloat("_Blend")}
        SrcBlend: {mat.GetFloat("_SrcBlend")}
        DstBlend: {mat.GetFloat("_DstBlend")}
        ZWrite: {mat.GetFloat("_ZWrite")}
        Transparent Keyword: {mat.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT")}
        Render Queue: {mat.renderQueue}");
        }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            Color c = mat.GetColor("_BaseColor");
            c.a = 0.1f;
            mat.SetColor("_BaseColor", c);

            Debug.Log("Alpha changed to 0.1");
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            Color c = mat.GetColor("_BaseColor");
            c.a = 1f;
            mat.SetColor("_BaseColor", c);
        }
    }
}

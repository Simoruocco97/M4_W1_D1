using UnityEngine;

public class SetColor : MonoBehaviour
{
    [SerializeField] private Color color;
    private Color defColor;
    private MeshRenderer mr;
    private ColorManager cm;

    private void Awake()
    {
        mr = GetComponent<MeshRenderer>();
        cm = FindObjectOfType<ColorManager>();
    }

    private void OnMouseDown()
    {
        mr.material.color = cm.GetColor();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1)) 
        {
            mr.material.SetColor("_BaseColor", defColor);
        }   
    }
}

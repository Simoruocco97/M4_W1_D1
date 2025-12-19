using UnityEngine;

public class ColorManager : MonoBehaviour
{
    private Color colorPicked;
    private MeshRenderer mr;

    private void Awake()
    {
        mr = GetComponent<MeshRenderer>();
    }

    public Color GetColor() => colorPicked;

    public void ColorPicked(Color color)
    {
        colorPicked = color;
    }

    private void Update()
    {
        mr.material.color = colorPicked;
    }
}
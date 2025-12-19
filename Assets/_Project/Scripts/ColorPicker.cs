using UnityEngine;

public class ColorPicker : MonoBehaviour
{
    private ColorManager cm;
    private MeshRenderer mr;

    private void Awake()
    {
        mr = GetComponent<MeshRenderer>();
        cm = FindObjectOfType<ColorManager>();
    }

    private void OnMouseDown()
    {
        cm.ColorPicked(mr.material.color);
    }
}

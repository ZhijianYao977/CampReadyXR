using UnityEngine;

public sealed class CampReadyModel : MonoBehaviour
{
    [SerializeField] private Renderer[] colorSlots;
    [SerializeField] private GameObject[] doorsOpen, doorsClosed;

    public void SetColor(CampReadyProduct.Colorway color)
    {
        if (color?.materials == null || colorSlots == null) return;
        for (int i = 0; i < Mathf.Min(color.materials.Length, colorSlots.Length); i++)
            if (colorSlots[i] && color.materials[i]) colorSlots[i].sharedMaterial = color.materials[i];
    }

    public void SetDoors(bool open)
    {
        foreach (var door in doorsOpen ?? System.Array.Empty<GameObject>())
            if (door) door.SetActive(open);
        foreach (var door in doorsClosed ?? System.Array.Empty<GameObject>())
            if (door) door.SetActive(!open);
    }
}

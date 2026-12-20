using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPanel : MonoBehaviour
{
    [SerializeField] GameObject root;          // the SpawnPanel object (toggled on/off)
    [SerializeField] Transform buttonParent;   // usually the same object
    [SerializeField] Unit_Button buttonPrefab;
    [SerializeField] Unit_base[] unitTypes;
    [SerializeField] Resource_Manager resources;

    public event Action<Unit_base> UnitChosen;
    readonly List<Unit_Button> buttons = new();

    void Start()
    {
        foreach (Unit_base type in unitTypes)
        {
            Unit_Button b = Instantiate(buttonPrefab, buttonParent);
            b.Init(type, t => UnitChosen?.Invoke(t));
            buttons.Add(b);
        }
        resources.ResourceOperated += Refresh;
        Hide();
    }

    void OnDestroy() => resources.ResourceOperated -= Refresh;

    public void Show() { root.SetActive(true); Refresh(); }
    public void Hide() => root.SetActive(false);

    void Refresh()
    {
        foreach (Unit_Button b in buttons)
            b.SetAffordable(resources.CanAfford(b.Type));
    }
}
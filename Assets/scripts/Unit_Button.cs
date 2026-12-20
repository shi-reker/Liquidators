using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Unit_Button : MonoBehaviour{
    [SerializeField] Button button;
    [SerializeField] TMP_Text label;
    [SerializeField] Image icon;

    public Unit_base Type { get; private set; }

    public void Init(Unit_base type, Action<Unit_base> onClick){
        Type = type;

        var sb = new StringBuilder(type.displayName);
        for (int i = 0; i < type.materials.Length; i++)
            sb.Append($"\n{type.materials[i]} x{type.costs[i]}");
        label.text = sb.ToString();

        if (icon != null) icon.color = type.tint; // or icon.sprite = type.icon;
        button.onClick.AddListener(() => onClick(type));
    }

    public void SetAffordable(bool ok) => button.interactable = ok;
}
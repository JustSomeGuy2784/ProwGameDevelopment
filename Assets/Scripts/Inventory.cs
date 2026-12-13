using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    [Serializable]
    public class Entry { public string id; public Sprite icon; }

    public List<Entry> items = new List<Entry>();
    public string SelectedId { get; private set; } = "";

    public event Action OnChanged;

    void Awake() { Instance = this; }

    public void Add(string id, Sprite icon)
    {
        items.Add(new Entry { id = id, icon = icon });
        OnChanged?.Invoke();
    }

    public void Remove(string id)
    {
        items.RemoveAll(e => e.id == id);
        if (SelectedId == id) SelectedId = "";
        OnChanged?.Invoke();
    }

    public bool Has(string id) => items.Exists(e => e.id == id);

    public void Select(string id)
    {
        // clicking the selected item again deselects it
        SelectedId = (SelectedId == id) ? "" : id;
        OnChanged?.Invoke();
    }
}




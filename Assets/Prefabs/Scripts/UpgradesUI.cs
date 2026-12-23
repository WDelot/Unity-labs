using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Меню прокачки: рядки створюються з Scriptable Objects
public class UpgradesUI : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text coinsLabel;
    [SerializeField] private RectTransform rowsParent;

    private class Row
    {
        public UpgradeData data;
        public TMP_Text label;
        public TMP_Text buttonLabel;
        public Button button;
    }

    private readonly List<Row> rows = new List<Row>();

    private void Start()
    {
        BuildRows();
        Refresh();
    }

    public void Open()
    {
        mainPanel.SetActive(false);
        panel.SetActive(true);
        Refresh();
    }

    public void Close()
    {
        panel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void ResetProgress()
    {
        SaveSystem.Reset();
        Refresh();
    }

    private void BuildRows()
    {
        var all = UpgradeLibrary.All;
        rowsParent.sizeDelta = new Vector2(900f, all.Length * 95f);

        foreach (var upgrade in all)
        {
            var row = new Row { data = upgrade };

            var go = new GameObject("Row", typeof(RectTransform));
            go.transform.SetParent(rowsParent, false);
            ((RectTransform)go.transform).sizeDelta = new Vector2(900f, 80f);
            var layout = go.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 20f;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            row.label = CreateText(go.transform, new Vector2(600f, 80f), 28f,
                TextAlignmentOptions.Left, Color.white);

            var buttonGo = new GameObject("BuyButton", typeof(RectTransform));
            buttonGo.transform.SetParent(go.transform, false);
            ((RectTransform)buttonGo.transform).sizeDelta = new Vector2(260f, 70f);
            buttonGo.AddComponent<Image>();
            row.button = buttonGo.AddComponent<Button>();
            row.buttonLabel = CreateText(buttonGo.transform, Vector2.zero, 34f,
                TextAlignmentOptions.Center, Color.black);
            var rect = (RectTransform)row.buttonLabel.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            var captured = row;
            row.button.onClick.AddListener(() => Buy(captured));
            rows.Add(row);
        }
    }

    private void Buy(Row row)
    {
        if (UpgradeLibrary.TryBuy(row.data)) Refresh();
    }

    private void Refresh()
    {
        coinsLabel.text = "Coins: " + SaveSystem.Data.coins;

        foreach (var row in rows)
        {
            int level = UpgradeLibrary.Level(row.data);
            bool max = level >= row.data.maxLevel;
            int cost = UpgradeLibrary.Cost(row.data);

            row.label.text = $"{row.data.displayName}  Lv {level}/{row.data.maxLevel}\n{row.data.description}";
            row.buttonLabel.text = max ? "MAX" : $"Buy ({cost})";
            row.button.interactable = !max && SaveSystem.Data.coins >= cost;
        }
    }

    private static TMP_Text CreateText(Transform parent, Vector2 size, float fontSize,
        TextAlignmentOptions alignment, Color color)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        ((RectTransform)go.transform).sizeDelta = size;
        var text = go.AddComponent<TextMeshProUGUI>();
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        return text;
    }
}

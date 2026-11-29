using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供物品数据的搜索、品级展示及单选或多选交互。</summary>
public class ItemSelectCombo : LuminaComboBase<Item>
{
    /// <summary>创建物品选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="items">可选物品；未指定时使用全部具名物品。</param>
    public ItemSelectCombo(string id, IEnumerable<Item> items = null) : base
    (
        id,
        items ?? LuminaGetter.Get<Item>().Where(x => !string.IsNullOrEmpty(x.Name.ToString())),
        [
            x => x.RowId.ToString(),
            x => x.Name.ToString(),
            x => x.Description.ToString(),
            x => x.LevelEquip.ToString(),
            x => x.LevelItem.RowId.ToString(),
            x => x.ItemUICategory.ValueNullable?.Name.ToString() ?? string.Empty
        ]
    ) =>
        Columns =
        [
            ComboColumn.Fixed
            (
                LuminaWrapper.GetAddonText(7873),
                () => ImGui.CalcTextSize($"14{LuminaWrapper.GetAddonText(7873)}").X,
                x => DrawTextCell(x.LevelItem.RowId.ToString())
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(520),
                x => DrawIconTextCell(x.Icon, x.Name.ToString()),
                80
            )
        ];

    protected override string GetItemPreviewText
    (
        Item item
    ) =>
        $"[{item.LevelItem.RowId}] {item.Name.ToString()}";

    protected override string GetTooltipText
    (
        Item               item,
        ComboSelectionMode mode
    ) =>
        item.Description.ToString();
}

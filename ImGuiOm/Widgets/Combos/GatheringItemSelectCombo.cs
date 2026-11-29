using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供采集物数据行的搜索、等级展示及单选或多选交互。</summary>
public class GatheringItemSelectCombo : LuminaComboBase<GatheringItem>
{
    /// <summary>创建采集物下拉控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="items">可选采集物；未指定时使用全部关联普通物品的采集物。</param>
    public GatheringItemSelectCombo(string id, IEnumerable<GatheringItem> items = null) : base
    (
        id,
        items ?? LuminaGetter.Get<GatheringItem>().Where(item => item.Item.RowId is > 0 and < 1000000),
        [
            item => item.RowId.ToString(),
            item => item.Item.RowId.ToString(),
            item => LuminaGetter.GetRow<Item>(item.Item.RowId).GetValueOrDefault().Name.ToString(),
            item => item.GatheringItemLevel.Value.GatheringItemLevel.ToString()
        ],
        resultLimit: int.MaxValue
    ) =>
        Columns =
        [
            ComboColumn.Fixed
            (
                LuminaWrapper.GetAddonText(335),
                () => ImGui.GetFrameHeight() * 2,
                x => DrawTextCell(x.GatheringItemLevel.Value.GatheringItemLevel.ToString())
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(520),
                DrawItemCell
            )
        ];

    protected override string GetItemPreviewText
    (
        GatheringItem item
    ) =>
        LuminaGetter.GetRow<Item>(item.Item.RowId).GetValueOrDefault().Name.ToString();

    private static void DrawItemCell
    (
        GatheringItem item
    )
    {
        var data = LuminaGetter.GetRow<Item>(item.Item.RowId).GetValueOrDefault();
        DrawIconTextCell(data.Icon, data.Name.ToString());
    }
}

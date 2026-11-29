using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供理符任务的名称、职业、等级和发行地点搜索及选择。</summary>
public class LeveSelectCombo : LuminaComboBase<Leve>
{
    /// <summary>创建理符任务选择控件。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="items">允许选择的理符任务；未指定时使用全部具名任务。</param>
    public LeveSelectCombo(string id, IEnumerable<Leve> items = null) : base
    (
        id,
        items ?? LuminaGetter.Get<Leve>().Where(item => !item.Name.IsEmpty),
        [
            item => item.RowId.ToString(),
            item => item.Name.ToString(),
            item => item.ClassJobCategory.Value.Name.ToString(),
            item => item.ClassJobLevel.ToString(),
            item => item.PlaceNameIssued.Value.Name.ToString()
        ],
        resultLimit: int.MaxValue
    ) =>
        Columns =
        [
            ComboColumn.Fixed
            (
                LuminaWrapper.GetAddonText(334),
                () => ImGui.GetFrameHeight() * 4,
                x => DrawIconTextCell(GetJobIconID(x), x.ClassJobCategory.Value.Name.ToString())
            ),
            ComboColumn.Fixed
            (
                LuminaWrapper.GetAddonText(335),
                () => ImGui.GetFrameHeight() * 2,
                x => DrawTextCell(x.ClassJobLevel.ToString())
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(574),
                x => DrawTextCell(x.Name.ToString())
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(416),
                x => DrawTextCell(x.PlaceNameIssued.Value.Name.ToString())
            )
        ];

    protected override string GetPreviewText
    (
        ComboSelectionMode mode
    )
    {
        var rowID = mode == ComboSelectionMode.Radio ?
                        SelectedID :
                        SelectedIDs.FirstOrDefault();
        if (rowID == 0 || !LuminaGetter.TryGetRow<Leve>(rowID, out var item))
            return string.Empty;

        return mode == ComboSelectionMode.Radio ?
                   $"[{item.ClassJobCategory.Value.Name}] \ue06a{item.ClassJobLevel.ToSESmallCount()} {item.Name}" :
                   $"[{SelectedIDs.Count}] {item.Name}";
    }

    private static uint GetJobIconID
    (
        Leve item
    ) =>
        62100 +
        (item.ClassJobCategory.RowId == 0 ?
             44 :
             item.ClassJobCategory.RowId - 1);
}

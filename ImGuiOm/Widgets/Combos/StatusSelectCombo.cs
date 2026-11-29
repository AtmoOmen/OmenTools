using OmenTools.Info.Lumina;
using OmenTools.Interop.Game.Lumina;
using Status = Lumina.Excel.Sheets.Status;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供状态数据的搜索、图标与适用职业展示，以及单选或多选交互。</summary>
public class StatusSelectCombo : LuminaComboBase<Status>
{
    /// <summary>创建状态选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="statuses">可选状态；未指定时使用全部状态。</param>
    public StatusSelectCombo(string id, IEnumerable<Status> statuses = null) : base
    (
        id,
        statuses ?? Sheets.Statuses.Values,
        [
            x => x.RowId.ToString(),
            x => x.Name.ToString(),
            x => x.Description.ToString() ?? string.Empty
        ]
    ) =>
        Columns =
        [
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(294),
                x => DrawTextCell(x.ClassJobCategory.ValueNullable?.Name.ToString() ?? string.Empty),
                40
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(1340),
                x => DrawIconTextCell(x.Icon, x.Name.ToString()),
                50
            )
        ];

    protected override string GetItemPreviewText
    (
        Status status
    ) =>
        status.Name.ToString();

    protected override string GetTooltipText
    (
        Status             status,
        ComboSelectionMode mode
    ) =>
        status.Description.ToString();

    protected override bool CanDrawItem
    (
        Status item
    ) =>
        ITextureProvider.Instance().TryGetFromGameIcon(new(item.Icon), out _);
}

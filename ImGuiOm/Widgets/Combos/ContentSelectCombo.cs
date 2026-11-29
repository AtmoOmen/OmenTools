using Lumina.Excel.Sheets;
using OmenTools.Info.Lumina;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供副本数据的搜索、等级与所在地展示，以及单选或多选交互。</summary>
public class ContentSelectCombo : LuminaComboBase<ContentFinderCondition>
{
    /// <summary>创建副本选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="contents">可选副本；未指定时使用全部副本。</param>
    public ContentSelectCombo(string id, IEnumerable<ContentFinderCondition> contents = null) : base
    (
        id,
        contents ?? Sheets.Contents.Values,
        [
            x => x.RowId.ToString(),
            x => x.Name.ToString(),
            x => x.TerritoryType.ValueNullable?.PlaceName.ValueNullable?.Name.ToString() ?? string.Empty
        ]
    ) =>
        Columns =
        [
            ComboColumn.Fixed
            (
                string.Empty,
                ImGui.GetFrameHeight,
                x => DrawIconCell(x.ContentType.ValueNullable?.Icon ?? 0)
            ),
            ComboColumn.Fixed
            (
                LuminaWrapper.GetAddonText(335),
                () => ImGui.CalcTextSize(LuminaWrapper.GetAddonText(335)).X,
                x => DrawTextCell(x.ClassJobLevelRequired.ToString())
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(14098),
                x => DrawTextCell(x.Name.ToString()),
                40
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(870),
                x => DrawTextCell(x.TerritoryType.ValueNullable?.PlaceName.ValueNullable?.Name.ToString() ?? string.Empty),
                40
            )
        ];

    protected override string GetItemPreviewText
    (
        ContentFinderCondition content
    ) =>
        content.Name.ToString();

    protected override void DrawTooltip
    (
        ContentFinderCondition content,
        ComboSelectionMode     mode
    )
    {
        if (!ITextureProvider.Instance().TryGetFromGameIcon(new(content.Image), out var image))
            return;

        using (ImRaii.Tooltip())
            ImGui.Image(image.GetWrapOrEmpty().Handle, image.GetWrapOrEmpty().Size / 2);
    }
}

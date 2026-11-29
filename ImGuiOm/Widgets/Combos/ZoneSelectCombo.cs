using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供区域数据的搜索、所属大区与副本展示，以及单选或多选交互。</summary>
public class ZoneSelectCombo : LuminaComboBase<TerritoryType>
{
    /// <summary>创建区域选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="zones">可选区域；未指定时使用全部具名区域。</param>
    public ZoneSelectCombo(string id, IEnumerable<TerritoryType> zones = null) : base
    (
        id,
        zones ?? LuminaGetter.Get<TerritoryType>().Where(x => !string.IsNullOrEmpty(x.Name.ToString())),
        [
            x => x.RowId.ToString(),
            x => x.Name.ToString(),
            x => x.PlaceName.ValueNullable?.Name.ToString()              ?? string.Empty,
            x => x.PlaceNameZone.ValueNullable?.Name.ToString()          ?? string.Empty,
            x => x.PlaceNameRegion.ValueNullable?.Name.ToString()        ?? string.Empty,
            x => x.ContentFinderCondition.ValueNullable?.Name.ToString() ?? string.Empty
        ]
    ) =>
        Columns =
        [
            ComboColumn.Stretch
            (
                string.Empty,
                x => DrawTextCell(x.PlaceNameRegion.ValueNullable?.Name.ToString() ?? string.Empty),
                20
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(870),
                x => DrawTextCell(x.ExtractPlaceName()),
                50
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(2225),
                x => DrawTextCell(x.ContentFinderCondition.ValueNullable?.Name.ToString() ?? string.Empty),
                50
            )
        ];

    protected override string GetItemPreviewText
    (
        TerritoryType zone
    ) =>
        zone.ExtractPlaceName();

    protected override string GetTooltipText
    (
        TerritoryType      zone,
        ComboSelectionMode mode
    ) =>
        mode == ComboSelectionMode.Radio ?
            zone.ExtractPlaceName() :
            string.Empty;
}

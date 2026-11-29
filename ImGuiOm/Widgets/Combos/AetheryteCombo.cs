using Lumina.Excel.Sheets;
using OmenTools.Info.Lumina;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供以太之光的搜索及单选或多选交互。</summary>
public class AetheryteCombo : LuminaComboBase<Aetheryte>
{
    /// <summary>创建以太之光选择控件，并建立可搜索的数据集合。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="aetherytes">可供选择的以太之光；未指定时使用全部具名以太之光。</param>
    public AetheryteCombo(string id, IEnumerable<Aetheryte> aetherytes = null) : base
    (
        id,
        aetherytes ?? Sheets.Aetherytes.Values.Where(aetheryte => aetheryte.IsAetheryte),
        [
            aetheryte => aetheryte.RowId.ToString(),
            aetheryte => aetheryte.PlaceName.Value.Name.ToString(),
            aetheryte => aetheryte.Territory.Value.ExtractPlaceName()
        ],
        resultLimit: int.MaxValue
    ) =>
        Columns =
        [
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(6382),
                aetheryte => DrawTextCell(aetheryte.PlaceName.Value.Name.ToString())
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(870),
                aetheryte => DrawTextCell(aetheryte.Territory.Value.ExtractPlaceName())
            )
        ];

    protected override string GetItemPreviewText
    (
        Aetheryte aetheryte
    ) =>
        aetheryte.PlaceName.Value.Name.ToString();
}

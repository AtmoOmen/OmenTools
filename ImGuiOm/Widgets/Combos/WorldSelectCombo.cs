using OmenTools.Info.Lumina;
using OmenTools.Info.Lumina.ExtraSheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供服务器数据的搜索、大区展示及单选或多选交互。</summary>
public class WorldSelectCombo : LuminaComboBase<WorldTemp>
{
    /// <summary>创建服务器选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="worlds">可选服务器；未指定时使用全部服务器。</param>
    public WorldSelectCombo(string id, IEnumerable<WorldTemp> worlds = null) : base
    (
        id,
        worlds ?? Sheets.Worlds.Values,
        [
            x => x.RowId.ToString(),
            x => x.Name.ToString(),
            x => x.DataCenter.Value.Name.ToString()
        ],
        x => x.OrderBy(w => w.UserType)
              .ThenBy(w => w.DataCenter.RowId)
    ) =>
        Columns =
        [
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(16222),
                x => DrawTextCell(x.Name.ToString()),
                50
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetLobbyText(802),
                x => DrawTextCell(x.DataCenter.Value.Name.ToString()),
                40
            )
        ];

    protected override string GetItemPreviewText
    (
        WorldTemp world
    ) =>
        $"[{world.DataCenter.Value.Name.ToString()}] {world.Name.ToString()}";

    protected override string GetTooltipText
    (
        WorldTemp          world,
        ComboSelectionMode mode
    ) =>
        world.Name.ToString();
}

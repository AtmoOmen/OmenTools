using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供坐骑数据的搜索及单选或多选交互。</summary>
public class MountSelectCombo : LuminaComboBase<Mount>
{
    /// <summary>创建坐骑选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="mounts">可选坐骑；未指定时使用全部具名坐骑。</param>
    public MountSelectCombo(string id, IEnumerable<Mount> mounts = null) : base
    (
        id,
        mounts ?? LuminaGetter.Get<Mount>().Where(x => !string.IsNullOrEmpty(x.Singular.ToString())),
        [
            x => x.RowId.ToString(),
            x => x.Singular.ToString(),
            x => (x.ExtraSeats + 1).ToString()
        ]
    ) =>
        Columns =
        [
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(6382),
                x => DrawIconTextCell(x.Icon, x.Singular.ToString())
            )
        ];

    protected override string GetItemPreviewText
    (
        Mount mount
    ) =>
        mount.Singular.ToString();
}

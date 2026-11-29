using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供临危受命数据的搜索、等级展示，以及单选或多选交互。</summary>
public class FateSelectCombo : LuminaComboBase<Fate>
{
    /// <summary>创建临危受命选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="fates">可选临危受命；未指定时使用全部具名临危受命。</param>
    public FateSelectCombo(string id, IEnumerable<Fate> fates = null) : base
    (
        id,
        fates ??
        LuminaGetter.Get<Fate>()
                    .Where(x => !string.IsNullOrEmpty(x.Name.ToString()))
                    .OrderBy(x => x.ClassJobLevel),
        [
            x => x.RowId.ToString(),
            x => x.Name.ToString(),
            x => x.Description.ToString(),
            x => x.Objective.ToString()
        ]
    ) =>
        Columns =
        [
            ComboColumn.Fixed
            (
                LuminaWrapper.GetAddonText(335),
                () => ImGui.CalcTextSize("1234").X,
                x => DrawTextCell(x.ClassJobLevel.ToString())
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(1340),
                x => DrawIconTextCell(x.Icon, x.Name.ToString()),
                40
            )
        ];

    protected override string GetItemPreviewText
    (
        Fate fate
    ) =>
        fate.Name.ToString();

    protected override string GetTooltipText
    (
        Fate               fate,
        ComboSelectionMode mode
    ) =>
        fate.Description.ToString();

    protected override bool CanDrawItem
    (
        Fate item
    ) =>
        ITextureProvider.Instance().TryGetFromGameIcon(new(item.Icon), out _);
}

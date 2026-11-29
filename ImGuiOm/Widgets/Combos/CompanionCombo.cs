using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供宠物数据的搜索及单选或多选交互。</summary>
public class CompanionCombo : LuminaComboBase<Companion>
{
    /// <summary>创建宠物选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="companions">可选宠物；未指定时使用全部具名宠物。</param>
    public CompanionCombo(string id, IEnumerable<Companion> companions = null) : base
    (
        id,
        companions ?? LuminaGetter.Get<Companion>().Where(x => !string.IsNullOrEmpty(x.Singular.ToString())),
        [
            x => x.RowId.ToString(),
            x => x.Singular.ToString(),
            GetDescription
        ]
    ) =>
        Columns =
        [
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(6382),
                x => DrawIconTextCell(x.Icon, x.Singular.ToString()),
                50
            )
        ];

    protected override string GetItemPreviewText
    (
        Companion companion
    ) =>
        companion.Singular.ToString();

    protected override string GetTooltipText
    (
        Companion          companion,
        ComboSelectionMode mode
    ) =>
        GetDescription(companion);

    protected override bool CanDrawItem
    (
        Companion item
    ) =>
        ITextureProvider.Instance().TryGetFromGameIcon(new(item.Icon), out _);

    private static string GetDescription
    (
        Companion companion
    ) =>
        LuminaGetter.TryGetRow<CompanionTransient>(companion.RowId, out var transient) ?
            transient.Description.ToString() ?? string.Empty :
            string.Empty;
}

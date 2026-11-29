using OmenTools.Info.Lumina;
using OmenTools.Interop.Game.Lumina;
using Action = Lumina.Excel.Sheets.Action;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供技能数据的搜索、职业与等级展示，以及单选或多选交互。</summary>
public class ActionSelectCombo : LuminaComboBase<Action>
{
    /// <summary>创建技能选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="actions">可选技能；未指定时使用全部玩家技能。</param>
    public ActionSelectCombo(string id, IEnumerable<Action> actions = null) : base
    (
        id,
        actions ?? Sheets.PlayerActions.Values,
        [
            x => x.RowId.ToString(),
            x => x.Name.ToString(),
            x => x.ClassJobCategory.ValueNullable?.Name.ToString() ?? string.Empty
        ]
    ) =>
        Columns =
        [
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(294),
                x => DrawTextCell(x.ClassJobCategory.ValueNullable?.Name.ToString() ?? string.Empty),
                20
            ),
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
                50
            )
        ];

    protected override string GetItemPreviewText
    (
        Action action
    ) =>
        $"[{action.ClassJobCategory.ValueNullable?.Name.ToString()}] {action.Name.ToString()}";

    protected override bool CanDrawItem
    (
        Action item
    ) =>
        ITextureProvider.Instance().TryGetFromGameIcon(new(item.Icon), out _);
}

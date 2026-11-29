using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供职业数据的搜索、图标与职能展示，以及单选或多选交互。</summary>
public class JobSelectCombo : LuminaComboBase<ClassJob>
{
    /// <summary>创建职业选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="jobs">可选职业；未指定时使用全部具名职业。</param>
    public JobSelectCombo(string id, IEnumerable<ClassJob> jobs = null) : base
    (
        id,
        jobs ?? LuminaGetter.Get<ClassJob>().Where(x => !string.IsNullOrEmpty(x.Name.ToString())),
        [
            x => x.RowId.ToString(),
            x => x.Name.ToString(),
            x => x.Abbreviation.ToString(),
            x => x.ClassJobCategory.ValueNullable?.Name.ToString() ?? string.Empty
        ],
        x => x.OrderBy(d => d.Role)
              .ThenBy(d => d.DohDolJobIndex)
              .ThenBy(d => d.ClassJobCategory.RowId)
    ) =>
        Columns =
        [
            ComboColumn.Fixed
            (
                string.Empty,
                ImGui.GetFrameHeight,
                x => DrawIconCell(GetIconID(x))
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(294),
                x => DrawTextCell(x.Name.ToString()),
                70
            ),
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(7542),
                x => DrawTextCell(x.ClassJobCategory.ValueNullable?.Name.ToString() ?? string.Empty),
                30
            )
        ];

    protected override string GetItemPreviewText
    (
        ClassJob job
    ) =>
        $"[{job.ClassJobCategory.ValueNullable?.Name.ToString()}] {job.Name.ToString()}";

    private static uint GetIconID
    (
        ClassJob job
    ) =>
        62100 +
        (job.RowId == 0 ?
             44 :
             job.RowId);
}

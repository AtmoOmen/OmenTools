using Dalamud.Interface.Utility;
using Lumina.Excel.Sheets;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供聊天记录文本的搜索、渲染及单选或多选交互。</summary>
public class LogMessageCombo : LuminaComboBase<LogMessage>
{
    /// <summary>创建聊天记录选择控件，可通过数据源限定可选范围。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="logMessages">可选聊天记录；未指定时使用全部聊天记录。</param>
    public LogMessageCombo(string id, IEnumerable<LogMessage> logMessages = null) : base
    (
        id,
        logMessages ?? LuminaGetter.Get<LogMessage>(),
        [
            x => x.RowId.ToString(),
            x => x.LogKind.Value.Format.ToMacroString(),
            x => x.Text.ToMacroString()
        ]
    ) =>
        Columns =
        [
            ComboColumn.Stretch
            (
                LuminaWrapper.GetAddonText(2581),
                x =>
                {
                    ImGui.AlignTextToFramePadding();
                    ImGuiHelpers.SeStringWrapped(ISeStringEvaluator.Instance().EvaluateFromLogMessage(x.RowId));
                }
            )
        ];

    protected override string GetItemPreviewText
    (
        LogMessage logMessage
    ) =>
        $"{ISeStringEvaluator.Instance().EvaluateFromLogMessage(logMessage.RowId)}";

    protected override void DrawTooltip
    (
        LogMessage         logMessage,
        ComboSelectionMode mode
    ) =>
        DrawTextTooltip
        (
            $"{LuminaWrapper.GetAddonText(4098)}:\n\t{logMessage.LogKind.Value.Format.ToMacroString().Trim()}\n\n" +
            $"{LuminaWrapper.GetAddonText(2581)}:\n\t{logMessage.Text.ToMacroString()}",
            40f
        );
}

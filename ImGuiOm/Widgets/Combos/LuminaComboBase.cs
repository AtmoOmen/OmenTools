using System.Numerics;
using Lumina.Excel;
using OmenTools.Interop.Game.Lumina;

namespace OmenTools.ImGuiOm.Widgets.Combos;

/// <summary>提供游戏数据搜索、分组、裁剪及单选或多选交互的下拉控件基类。</summary>
/// <typeparam name="T">游戏数据行类型。</typeparam>
/// <param name="id">控件唯一标识。</param>
/// <param name="searcher">数据搜索器。</param>
public abstract class LuminaComboBase<T>
(
    string            id,
    LuminaSearcher<T> searcher
)
    where T : struct, IExcelRow<T>
{
    private static Vector2 PopupSize => ScaledVector2(600f, 400f);

    private string searchWord = string.Empty;
    private bool   isSelectedOnly;

    /// <summary>使用给定数据集合与搜索字段创建下拉控件基类。</summary>
    /// <param name="id">控件唯一标识。</param>
    /// <param name="data">可供选择的数据集合。</param>
    /// <param name="searchFuncs">提取搜索字段的函数集合。</param>
    /// <param name="orderFunc">数据排序函数；未指定时按行标识排序。</param>
    /// <param name="resultLimit">搜索结果上限。</param>
    protected LuminaComboBase
    (
        string                                    id,
        IEnumerable<T>                            data,
        Func<T, string>[]                         searchFuncs,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderFunc   = null,
        int                                       resultLimit = 200
    ) : this(id, new LuminaSearcher<T>(data, searchFuncs, orderFunc, resultLimit))
    {
    }

    /// <summary>获取数据搜索器。</summary>
    protected LuminaSearcher<T> Searcher { get; } = searcher;

    /// <summary>获取控件唯一标识。</summary>
    protected string ID { get; } = id;

    /// <summary>获取或设置除选择器以外的数据列声明。</summary>
    protected IReadOnlyList<ComboColumn> Columns { get; init; } = [];

    /// <summary>获取或设置单选模式下选中的数据行标识，零表示未选择。</summary>
    public virtual uint SelectedID { get; set; }

    /// <summary>获取或设置多选模式下选中的数据行标识集合。</summary>
    public virtual HashSet<uint> SelectedIDs { get; set; } = [];

    /// <summary>获取单选模式下选中的数据行；未选择时返回默认值。</summary>
    public T SelectedItem =>
        LuminaGetter.GetRow<T>(SelectedID).GetValueOrDefault();

    /// <summary>获取多选模式下选中的有效数据行。</summary>
    public List<T> SelectedItems =>
    [
        .. SelectedIDs.Select(x => LuminaGetter.GetRow<T>(x).GetValueOrDefault())
                      .Where(x => x.RowId > 0)
    ];

    /// <summary>绘制允许清空选择的单选下拉控件。</summary>
    /// <returns>选中项发生变化时返回真。</returns>
    public bool DrawRadio() =>
        DrawCore(ComboSelectionMode.Radio);

    /// <summary>绘制允许同时选择多个数据行的下拉控件。</summary>
    /// <returns>选中项集合发生变化时返回真。</returns>
    public bool DrawCheckbox() =>
        DrawCore(ComboSelectionMode.Checkbox);

    protected enum ComboSelectionMode
    {
        Radio,
        Checkbox
    }

    /// <summary>声明一列数据，列宽在绘制期求值，单元格内容由回调绘制。</summary>
    /// <param name="Header">表头文本；为空时不显示表头。</param>
    /// <param name="Flags">列宽策略标志。</param>
    /// <param name="WidthProvider">绘制期返回列宽或伸缩权重的函数。</param>
    /// <param name="DrawCell">绘制该列单元格的回调。</param>
    protected readonly record struct ComboColumn
    (
        string                Header,
        ImGuiTableColumnFlags Flags,
        Func<float>           WidthProvider,
        Action<T>             DrawCell
    )
    {
        /// <summary>声明按权重伸缩的列。</summary>
        /// <param name="header">表头文本。</param>
        /// <param name="drawCell">绘制该列单元格的回调。</param>
        /// <param name="weight">伸缩权重；零表示使用默认权重。</param>
        public static ComboColumn Stretch(string header, Action<T> drawCell, float weight = 0f) =>
            new(header, ImGuiTableColumnFlags.WidthStretch, () => weight, drawCell);

        /// <summary>声明固定宽度的列。</summary>
        /// <param name="header">表头文本。</param>
        /// <param name="width">绘制期返回列宽的函数。</param>
        /// <param name="drawCell">绘制该列单元格的回调。</param>
        public static ComboColumn Fixed(string header, Func<float> width, Action<T> drawCell) =>
            new(header, ImGuiTableColumnFlags.WidthFixed, width, drawCell);
    }

    protected virtual ImGuiTableFlags GetTableFlags() =>
        ImGuiTableFlags.Borders | ImGuiTableFlags.ScrollY;

    protected virtual bool CanDrawItem
    (
        T item
    ) =>
        true;

    /// <summary>获取用于下拉框预览的单行文本。</summary>
    /// <param name="item">需要生成预览文本的数据行。</param>
    protected virtual string GetItemPreviewText
    (
        T item
    ) =>
        string.Empty;

    protected virtual string GetPreviewText
    (
        ComboSelectionMode mode
    )
    {
        if (mode == ComboSelectionMode.Radio)
        {
            var selected = SelectedItem;
            return selected.RowId == 0 ?
                       string.Empty :
                       GetItemPreviewText(selected);
        }

        foreach (var selectedID in SelectedIDs)
        {
            if (!LuminaGetter.TryGetRow<T>(selectedID, out var item) || item.RowId == 0)
                continue;

            return $"[{SelectedIDs.Count}] {GetItemPreviewText(item)}";
        }

        return string.Empty;
    }

    /// <summary>获取整行悬停时显示的提示文本。</summary>
    /// <param name="item">当前悬停的数据行。</param>
    /// <param name="mode">当前选择模式。</param>
    protected virtual string GetTooltipText
    (
        T                  item,
        ComboSelectionMode mode
    ) =>
        string.Empty;

    /// <summary>绘制整行悬停时显示的提示。</summary>
    /// <param name="item">当前悬停的数据行。</param>
    /// <param name="mode">当前选择模式。</param>
    protected virtual void DrawTooltip
    (
        T                  item,
        ComboSelectionMode mode
    ) =>
        DrawTextTooltip(GetTooltipText(item, mode));

    protected virtual uint? GetGroupID(T item) => null;

    protected virtual bool DrawGroupHeader(uint groupID, IReadOnlyList<T> items, ComboSelectionMode mode) => false;

    /// <summary>绘制按控件内边距对齐的非格式化文本单元格。</summary>
    /// <param name="text">单元格文本。</param>
    protected static void DrawTextCell
    (
        string text
    ) =>
        ImGuiOm.Text(text);

    /// <summary>绘制尺寸与控件行高一致的图标单元格。</summary>
    /// <param name="iconID">游戏图标编号。</param>
    protected static void DrawIconCell
    (
        uint iconID
    )
    {
        if (!ITextureProvider.Instance().TryGetFromGameIcon(new(iconID), out var texture))
            return;

        ImGui.Image(texture.GetWrapOrEmpty().Handle, new(ImGui.GetFrameHeight()));
    }

    /// <summary>绘制图标在左、文本在右的单元格；图标不可用时仅绘制文本。</summary>
    /// <param name="iconID">游戏图标编号。</param>
    /// <param name="text">单元格文本。</param>
    protected static void DrawIconTextCell
    (
        uint   iconID,
        string text
    )
    {
        if (!ITextureProvider.Instance().TryGetFromGameIcon(new(iconID), out var texture))
        {
            DrawTextCell(text);
            return;
        }

        ImGuiOm.TextImage(text, texture.GetWrapOrEmpty().Handle, new(ImGui.GetFrameHeight()));
    }

    /// <summary>绘制自动换行的文本提示。</summary>
    /// <param name="text">提示文本；为空白时不显示。</param>
    /// <param name="wrapPos">换行位置，相对于当前字体大小与界面缩放计算。</param>
    protected static void DrawTextTooltip(string text, float wrapPos = 20f)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        using (ImRaii.Tooltip())
        using (ImRaii.TextWrapPos(ImGui.GetFontSize() * GlobalUIScale * wrapPos))
            ImGui.TextUnformatted(text);
    }

    private bool DrawCore
    (
        ComboSelectionMode mode
    )
    {
        using var drawID = ImRaii.PushId(ID);

        ImGui.SetNextWindowSize(PopupSize);
        using var combo = ImRaii.Combo("###Combo", GetPreviewText(mode), ImGuiComboFlags.HeightLarge);
        if (!combo)
            return false;

        var selectedOnlyLabel = $"##SelectedOnly_{ID}";
        ImGui.Checkbox(selectedOnlyLabel, ref isSelectedOnly);
        ImGui.SameLine();
        ImGui.SetNextItemWidth(-1f);
        if (ImGui.InputTextWithHint("###Search", LuminaWrapper.GetAddonText(8128), ref searchWord, 128))
            Searcher.Search(searchWord);

        ImGui.Separator();

        var       tableSize = ImGui.GetContentRegionAvail();
        using var table     = ImRaii.Table("###Table", Columns.Count + 1, GetTableFlags(), tableSize);
        if (!table)
            return false;

        var tableMinX = ImGui.GetCursorScreenPos().X;
        var tableMaxX = tableMinX + ImGui.GetContentRegionAvail().X;

        ImGui.TableSetupColumn("###Selected", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());

        for (var i = 0; i < Columns.Count; i++)
        {
            var column = Columns[i];
            var label = string.IsNullOrEmpty(column.Header) ?
                            $"###Col_{i}" :
                            $"{column.Header}###Col_{i}";

            ImGui.TableSetupColumn(label, column.Flags, column.WidthProvider());
        }

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableHeadersRow();

        var visibleItems = BuildVisibleItems(mode);
        if (visibleItems.Count == 0)
            return false;

        if (visibleItems.Any(item => GetGroupID(item) is not null))
        {
            var changed = false;

            foreach (var group in visibleItems.GroupBy(GetGroupID).OrderBy(group => group.Key))
            {
                if (group.Key is { } groupID)
                    changed |= DrawGroupHeader(groupID, [.. group], mode);

                foreach (var item in group)
                    changed |= DrawRow(item, mode, tableMinX, tableMaxX);
            }

            return changed;
        }

        var clipper     = new ImGuiListClipper();
        var selectState = false;

        clipper.Begin(visibleItems.Count);

        while (clipper.Step())
        {
            for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                selectState |= DrawRow(visibleItems[i], mode, tableMinX, tableMaxX);
        }

        clipper.End();
        return selectState;
    }

    private bool DrawRow
    (
        T                  item,
        ComboSelectionMode mode,
        float              tableMinX,
        float              tableMaxX
    )
    {
        var       isSelected   = IsSelected(item, mode);
        var       style        = ImGui.GetStyle();
        var       cellPaddingY = style.CellPadding.Y;
        using var rowID        = ImRaii.PushId($"Row_{item.RowId}");

        ImGui.TableNextRow();
        ImGui.TableNextColumn();

        var rowTopY         = ImGui.GetCursorScreenPos().Y - cellPaddingY;
        var selectorChanged = DrawSelector(mode, isSelected);
        var rowBottomY      = ImGui.GetItemRectMax().Y + cellPaddingY;

        foreach (var column in Columns)
        {
            ImGui.TableNextColumn();
            column.DrawCell(item);

            rowBottomY = MathF.Max
            (
                rowBottomY,
                MathF.Max(ImGui.GetItemRectMax().Y, ImGui.GetCursorScreenPos().Y - style.ItemSpacing.Y) + cellPaddingY
            );
        }

        var drawList  = ImGui.GetWindowDrawList();
        var hitMin    = new Vector2(tableMinX, MathF.Max(rowTopY, drawList.GetClipRectMin().Y));
        var hitMax    = new Vector2(tableMaxX, MathF.Min(rowBottomY, drawList.GetClipRectMax().Y));
        var isHovered = hitMax.X > hitMin.X && hitMax.Y > hitMin.Y && ImGui.IsWindowHovered() && ImGui.IsMouseHoveringRect(hitMin, hitMax, false);

        if (isHovered)
        {
            ImGui.TableSetBgColor
            (
                ImGuiTableBgTarget.RowBg1,
                ImGui.GetColorU32
                (
                    ImGui.IsMouseDown(ImGuiMouseButton.Left) ?
                        ImGuiCol.HeaderActive :
                        ImGuiCol.HeaderHovered
                )
            );

            DrawTooltip(item, mode);
        }
        else if (isSelected)
            ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg1, ImGui.GetColorU32(ImGuiCol.Header));

        var clicked = !selectorChanged && isHovered && ImGui.IsMouseClicked(ImGuiMouseButton.Left);

        if (!selectorChanged && !clicked)
            return false;

        var changed = ApplySelection(item.RowId, mode);

        if (mode == ComboSelectionMode.Radio)
            ImGui.CloseCurrentPopup();

        return changed;
    }

    private List<T> BuildVisibleItems
    (
        ComboSelectionMode mode
    )
    {
        var result = new List<T>();
        var seen   = new HashSet<uint>();

        if (!isSelectedOnly)
        {
            foreach (var item in Searcher.SearchResult)
                AppendVisibleItem(item, seen, result);

            return result;
        }

        if (mode == ComboSelectionMode.Radio)
        {
            AppendVisibleItem(SelectedItem, seen, result);
            return result;
        }

        foreach (var item in SelectedItems)
            AppendVisibleItem(item, seen, result);

        return result;
    }

    private void AppendVisibleItem
    (
        T             item,
        HashSet<uint> seen,
        List<T>       result
    )
    {
        if (item.RowId == 0 || !CanDrawItem(item) || !seen.Add(item.RowId)) return;
        result.Add(item);
    }

    private bool IsSelected
    (
        T                  item,
        ComboSelectionMode mode
    ) =>
        mode           == ComboSelectionMode.Radio ?
            SelectedID == item.RowId :
            SelectedIDs.Contains(item.RowId);

    private static bool DrawSelector
    (
        ComboSelectionMode mode,
        bool               isSelected
    ) =>
        mode == ComboSelectionMode.Radio ?
            ImGui.RadioButton(string.Empty, isSelected) :
            ImGui.Checkbox(string.Empty, ref isSelected);

    private bool ApplySelection
    (
        uint               rowID,
        ComboSelectionMode mode
    )
    {
        if (mode == ComboSelectionMode.Radio)
        {
            SelectedID = SelectedID == rowID ?
                             0 :
                             rowID;
            return true;
        }

        if (!SelectedIDs.Remove(rowID))
            SelectedIDs.Add(rowID);

        return true;
    }
}

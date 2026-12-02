using Dalamud;
using OmenTools.Interop.Game.Models;

namespace OmenTools.Interop.Game;

/// <summary>
///     在内存补丁的基础上, 额外支持对补丁地址处的值进行读写。
/// </summary>
/// <typeparam name="T">指针指向的非托管类型。</typeparam>
public class MemoryPatchWithPointer<T> : MemoryPatch
    where T : unmanaged
{
    /// <summary>
    ///     读写值的目标地址。
    /// </summary>
    public nint PointerAddress { get; }

    /// <summary>
    ///     首次写入前的原始值。
    /// </summary>
    public T OriginalValue { get; private set; }

    /// <summary>
    ///     当前写入的值。
    /// </summary>
    public T CurrentValue { get; private set; }

    private bool isPatched;

    /// <summary>
    ///     写入指定值, 首次写入时会记录原始值。
    /// </summary>
    /// <param name="value">要写入的值。</param>
    public void Set
    (
        T value
    )
    {
        if (!IsEnabled)
            return;

        if (!isPatched)
        {
            if (!SafeMemory.Read<T>(PointerAddress, out var result))
                return;

            OriginalValue = result;
            isPatched     = true;
        }

        if (!SafeMemory.Write(PointerAddress, value))
            return;

        CurrentValue = value;
    }

    /// <summary>
    ///     还原首次写入前的原始值。
    /// </summary>
    public void Reset()
    {
        if (!isPatched ||
            !IsEnabled)
            return;

        if (!SafeMemory.Write(PointerAddress, OriginalValue))
            return;

        CurrentValue = OriginalValue;
        isPatched    = false;
    }

    /// <summary>
    ///     还原原始值后停用补丁并从服务中注销。
    /// </summary>
    public override void Dispose()
    {
        Reset();
        base.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    ///     以目标地址创建带指针操作的内存补丁。
    /// </summary>
    /// <param name="address">补丁的目标地址。</param>
    /// <param name="bytes">补丁字节, 其中 <see langword="null"/> 表示保留原值。</param>
    /// <param name="pointerOffset">相对于补丁地址的指针偏移量。</param>
    public MemoryPatchWithPointer
    (
        nint                address,
        ReadOnlySpan<byte?> bytes,
        nint                pointerOffset = 0
    ) :
        base(address, bytes) =>
        PointerAddress = Address == nint.Zero ?
                             nint.Zero :
                             Address + pointerOffset;

    /// <summary>
    ///     以目标地址创建带指针操作的内存补丁。
    /// </summary>
    /// <param name="address">补丁的目标地址。</param>
    /// <param name="bytesString">补丁字节字符串, 其中 `??` 或 `**` 表示保留原值。</param>
    /// <param name="pointerOffset">相对于补丁地址的指针偏移量。</param>
    public MemoryPatchWithPointer
    (
        nint   address,
        string bytesString,
        nint   pointerOffset = 0
    ) :
        base(address, bytesString) =>
        PointerAddress = Address == nint.Zero ?
                             nint.Zero :
                             Address + pointerOffset;

    internal MemoryPatchWithPointer
    (
        CompSig             signature,
        ReadOnlySpan<byte?> bytes,
        nint                scanOffset    = 0,
        nint                pointerOffset = 0
    ) :
        base(signature, bytes, scanOffset) =>
        PointerAddress = Address == nint.Zero ?
                             nint.Zero :
                             Address + pointerOffset;

    internal MemoryPatchWithPointer
    (
        CompSig signature,
        string  bytesString,
        nint    scanOffset    = 0,
        nint    pointerOffset = 0
    ) :
        base(signature, bytesString, scanOffset) =>
        PointerAddress = Address == nint.Zero ?
                             nint.Zero :
                             Address + pointerOffset;
}

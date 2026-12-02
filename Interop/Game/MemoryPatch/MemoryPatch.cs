using System.Globalization;
using Dalamud;
using OmenTools.Interop.Game.Models;

namespace OmenTools.Interop.Game;

/// <summary>
///     内存补丁, 用于在指定地址处写入或还原原始字节。
/// </summary>
public class MemoryPatch : IDisposable
{
    /// <summary>
    ///     补丁的目标地址。
    /// </summary>
    public nint Address { get; }

    /// <summary>
    ///     创建补丁时使用的复合签名, 直接以地址创建时为 <see langword="null"/>。
    /// </summary>
    public CompSig? Signature { get; }

    /// <summary>
    ///     补丁写入的字节。
    /// </summary>
    public byte[] NewBytes { get; } = null!;

    /// <summary>
    ///     补丁覆盖前的原始字节。
    /// </summary>
    public byte[] OldBytes { get; } = null!;

    /// <summary>
    ///     补丁当前是否已启用。
    /// </summary>
    public bool IsEnabled { get; private set; }

    /// <summary>
    ///     补丁的目标地址是否有效。
    /// </summary>
    public bool IsValid => Address != nint.Zero;

    /// <summary>
    ///     以目标地址创建内存补丁。
    /// </summary>
    /// <param name="address">补丁的目标地址。</param>
    /// <param name="bytes">补丁字节, 其中 <see langword="null"/> 表示保留原值。</param>
    public MemoryPatch
    (
        nint                address,
        ReadOnlySpan<byte?> bytes
    )
    {
        if (address == nint.Zero)
            return;

        var trimmedBytes = TrimBytes(bytes, out var skip);

        if (trimmedBytes.Length == 0)
            return;

        Address = address + skip;
        SafeMemory.ReadBytes(Address, trimmedBytes.Length, out var oldBytes);
        OldBytes = oldBytes;
        NewBytes = MergeBytes(trimmedBytes, OldBytes);

        DService.Instance().RegMemoryPatch(this);
    }

    /// <summary>
    ///     以目标地址创建内存补丁。
    /// </summary>
    /// <param name="address">补丁的目标地址。</param>
    /// <param name="bytesString">补丁字节字符串, 其中 `??` 或 `**` 表示保留原值。</param>
    public MemoryPatch
    (
        nint   address,
        string bytesString
    ) :
        this(address, ParseByteString(bytesString))
    {
    }

    internal MemoryPatch
    (
        CompSig             signature,
        ReadOnlySpan<byte?> bytes,
        nint                offset = 0
    ) :
        this(ResolveAddress(signature, offset), bytes) =>
        Signature = signature;

    internal MemoryPatch
    (
        CompSig signature,
        string  bytesString,
        nint    offset = 0
    ) :
        this(signature, ParseByteString(bytesString), offset)
    {
    }

    /// <summary>
    ///     启用补丁。
    /// </summary>
    public void Enable()
    {
        if (IsEnabled ||
            !IsValid)
            return;

        SafeMemory.WriteBytes(Address, NewBytes);
        IsEnabled = true;
    }

    /// <summary>
    ///     停用补丁并还原原始字节。
    /// </summary>
    public void Disable()
    {
        if (!IsEnabled ||
            !IsValid)
            return;

        SafeMemory.WriteBytes(Address, OldBytes);
        IsEnabled = false;
    }

    /// <summary>
    ///     切换补丁的启用状态。
    /// </summary>
    public void Toggle() =>
        Set(!IsEnabled);

    /// <summary>
    ///     设置补丁的启用状态。
    /// </summary>
    /// <param name="enable">是否启用。</param>
    public void Set
    (
        bool enable
    ) =>
        (enable ?
             (Action)Enable :
             Disable)();

    /// <summary>
    ///     停用补丁并从服务中注销。
    /// </summary>
    public virtual void Dispose()
    {
        Disable();
        DService.Instance().UnregMemoryPatch(this);
        GC.SuppressFinalize(this);
    }

    #region 私有

    private static nint ResolveAddress
    (
        CompSig signature,
        nint    offset
    )
    {
        var address = signature.ScanText();

        return address == nint.Zero ?
                   nint.Zero :
                   address + offset;
    }

    private static byte?[] ParseByteString
    (
        string bytesString
    ) =>
    [
        .. bytesString.Replace(" ", "")
                      .Chunk(2)
                      .Select
                      (chunk => chunk.SequenceEqual("??") || chunk.SequenceEqual("**") ?
                                    (byte?)null :
                                    byte.Parse(new string(chunk), NumberStyles.HexNumber)
                      )
    ];

    private static ReadOnlySpan<byte?> TrimBytes
    (
        ReadOnlySpan<byte?> bytes,
        out int             skip
    )
    {
        skip = 0;

        while (skip < bytes.Length &&
               !bytes[skip].HasValue)
            skip++;

        return bytes[skip..];
    }

    private static byte[] MergeBytes
    (
        ReadOnlySpan<byte?> newBytes,
        byte[]              oldBytes
    )
    {
        var mergedBytes = new byte[newBytes.Length];

        for (var i = 0; i < newBytes.Length; i++)
            mergedBytes[i] = newBytes[i] ?? oldBytes[i];

        return mergedBytes;
    }

    #endregion
}

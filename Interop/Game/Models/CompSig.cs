using System.Runtime.InteropServices;
using System.Runtime.Loader;
using Dalamud.Hooking;
using OmenTools.Dalamud;

namespace OmenTools.Interop.Game.Models;

/// <summary>
///     Composite Signatures 复合签名
/// </summary>
public record CompSig
{
    private readonly string[] signatures;

    private string resolvedSignature = null!;
    private nint   scannedTextAddress;
    private bool   hasResolvedText;

    /// <summary>
    ///     当前客户端适用的特征码。
    /// </summary>
    public string Signature
    {
        get
        {
            if (hasResolvedText)
                return resolvedSignature;

            if (signatures.Length == 1)
            {
                resolvedSignature = signatures[0];
                return resolvedSignature;
            }

            ResolveText();
            return resolvedSignature;
        }
    }

    /// <summary>
    ///     构造复合签名。
    /// </summary>
    /// <param name="signature">主特征码。</param>
    /// <param name="supplementalSignatures">补充特征码, 在主特征码不适用于当前客户端时依次尝试。</param>
    public CompSig
    (
        string          signature,
        params string[] supplementalSignatures
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(signature);

        signatures =
        [
            signature.Trim(),
            .. supplementalSignatures.Where(s => !string.IsNullOrWhiteSpace(s))
                                     .Select(s => s.Trim())
        ];
    }

    /// <summary>
    ///     在 .text 段中搜寻当前客户端适用的特征码。
    /// </summary>
    /// <returns>特征码地址, 搜寻失败时返回 <see cref="nint.Zero"/>。</returns>
    public nint ScanText()
    {
        ResolveText();

        if (scannedTextAddress != nint.Zero)
            return scannedTextAddress;

        DLog.Error($"尝试为签名“{Signature}” ScanText 时失败。");
        return nint.Zero;
    }

    /// <summary>
    ///     在 .text 段中搜寻当前客户端适用的特征码并转换为指定类型的指针。
    /// </summary>
    /// <typeparam name="T">非托管类型。</typeparam>
    /// <returns>特征码地址转换而来的指针, 搜寻失败时为空指针。</returns>
    public unsafe T* ScanText<T>() where T : unmanaged =>
        (T*)ScanText();

    /// <summary>
    ///     搜寻静态数据的地址。
    /// </summary>
    /// <param name="offset">相对于特征码命中位置的偏移量。</param>
    /// <returns>静态数据地址, 搜寻失败时返回 <see cref="nint.Zero"/>。</returns>
    public nint GetStatic
    (
        int offset = 0
    )
    {
        if (ISigScanner.Instance().TryGetStaticAddressFromSig(Signature, out var address, offset))
            return address;

        DLog.Error($"尝试为签名“{Signature}” GetStaticAddress 时失败。");
        return nint.Zero;
    }

    /// <summary>
    ///     搜寻静态数据的地址并转换为指定类型的指针。
    /// </summary>
    /// <param name="offset">相对于特征码命中位置的偏移量。</param>
    /// <typeparam name="T">非托管类型。</typeparam>
    /// <returns>静态数据地址转换而来的指针, 搜寻失败时为空指针。</returns>
    public unsafe T* GetStatic<T>
    (
        int offset = 0
    ) where T : unmanaged =>
        (T*)GetStatic(offset);

    /// <summary>
    ///     搜寻函数地址并转换为指定的委托类型。
    /// </summary>
    /// <typeparam name="T">委托类型。</typeparam>
    /// <returns>委托实例。</returns>
    public T GetDelegate<T>() where T : Delegate =>
        Marshal.GetDelegateForFunctionPointer<T>(ScanText());

    /// <summary>
    ///     搜寻函数地址并创建 Hook。
    /// </summary>
    /// <param name="detour">目标函数被调用时执行的委托。</param>
    /// <typeparam name="T">委托类型。</typeparam>
    /// <returns>已创建并注册的 Hook。</returns>
    public Hook<T> GetHook<T>
    (
        T detour
    ) where T : Delegate
    {
        var hook = IGameInteropProvider.Instance().HookFromSignature(Signature, detour);
        DService.Instance().RegHook(hook, AssemblyLoadContext.GetLoadContext(typeof(T).Assembly));
        return hook;
    }

    /// <summary>
    ///     搜寻特征码并创建内存补丁。
    /// </summary>
    /// <param name="bytes">补丁字节, 其中 <see langword="null"/> 表示保留原值。</param>
    /// <param name="offset">相对于特征码命中位置的偏移量。</param>
    /// <returns>内存补丁实例。</returns>
    public MemoryPatch GetMemoryPatch
    (
        ReadOnlySpan<byte?> bytes,
        nint                offset = 0
    ) =>
        new(this, bytes, offset);

    /// <summary>
    ///     搜寻特征码并创建内存补丁。
    /// </summary>
    /// <param name="bytesString">补丁字节字符串, 其中 `??` 或 `**` 表示保留原值。</param>
    /// <param name="offset">相对于特征码命中位置的偏移量。</param>
    /// <returns>内存补丁实例。</returns>
    public MemoryPatch GetMemoryPatch
    (
        string bytesString,
        nint   offset = 0
    ) =>
        new(this, bytesString, offset);

    /// <summary>
    ///     搜寻特征码并创建带指针操作的内存补丁。
    /// </summary>
    /// <param name="bytes">补丁字节, 其中 <see langword="null"/> 表示保留原值。</param>
    /// <param name="scanOffset">相对于特征码命中位置的偏移量。</param>
    /// <param name="pointerOffset">相对于补丁地址的指针偏移量。</param>
    /// <typeparam name="T">指针指向的非托管类型。</typeparam>
    /// <returns>带指针操作的内存补丁实例。</returns>
    public MemoryPatchWithPointer<T> GetMemoryPatchWithPointer<T>
    (
        ReadOnlySpan<byte?> bytes,
        nint                scanOffset    = 0,
        nint                pointerOffset = 0
    ) where T : unmanaged =>
        new(this, bytes, scanOffset, pointerOffset);

    /// <summary>
    ///     搜寻特征码并创建带指针操作的内存补丁。
    /// </summary>
    /// <param name="bytesString">补丁字节字符串, 其中 `??` 或 `**` 表示保留原值。</param>
    /// <param name="scanOffset">相对于特征码命中位置的偏移量。</param>
    /// <param name="pointerOffset">相对于补丁地址的指针偏移量。</param>
    /// <typeparam name="T">指针指向的非托管类型。</typeparam>
    /// <returns>带指针操作的内存补丁实例。</returns>
    public MemoryPatchWithPointer<T> GetMemoryPatchWithPointer<T>
    (
        string bytesString,
        nint   scanOffset    = 0,
        nint   pointerOffset = 0
    ) where T : unmanaged =>
        new(this, bytesString, scanOffset, pointerOffset);

    private void ResolveText()
    {
        if (hasResolvedText)
            return;

        hasResolvedText = true;

        var scanner = ISigScanner.Instance();

        foreach (var signature in signatures)
        {
            if (!scanner.TryScanText(signature, out var address))
                continue;

            resolvedSignature  = signature;
            scannedTextAddress = address;
            return;
        }

        resolvedSignature = signatures[0];
    }
}

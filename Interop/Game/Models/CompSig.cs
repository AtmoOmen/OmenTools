using System.Collections.Concurrent;
using System.Reflection;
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
    private static readonly ConcurrentDictionary<string, nint> TextAddressCache = new(StringComparer.Ordinal);

    private static readonly ConcurrentDictionary<(string Signature, int Offset), nint> StaticAddressCache = new();

    private readonly string[] signatures;
    private readonly Lock     resolveLock = new();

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
            if (Volatile.Read(ref hasResolvedText))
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
        var signature = Signature;

        if (StaticAddressCache.TryGetValue((signature, offset), out var cachedAddress))
            return cachedAddress;

        if (ISigScanner.Instance().TryGetStaticAddressFromSig(signature, out var address, offset))
        {
            StaticAddressCache[(signature, offset)] = address;
            return address;
        }

        DLog.Error($"尝试为签名“{signature}” GetStaticAddress 时失败。");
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
        var address = ScanText();

        if (address == nint.Zero)
            throw new KeyNotFoundException($"无法解析签名: {Signature}");

        var hook = IGameInteropProvider.Instance().HookFromAddress(address, detour);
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

    /// <summary>
    ///     在不依赖游戏主线程的环境下预先解析当前签名。
    /// </summary>
    public void PreResolve() =>
        ResolveText();

    /// <summary>
    ///     预先解析指定类型及其基类中声明的全部静态复合签名。
    /// </summary>
    /// <param name="type">要预先解析的类型。</param>
    public static void PreResolveType
    (
        Type type
    )
    {
        for (var current = type; current != null && current != typeof(object); current = current.BaseType)
        {
            FieldInfo[] fields;

            try
            {
                fields = current.GetFields(PRERESOLVE_FIELD_FLAGS);
            }
            catch (Exception ex)
            {
                DLog.Debug($"[CompSig] 读取类型 {current.FullName} 的字段信息失败, 跳过签名预解析。{ex.Message}");
                continue;
            }

            foreach (var field in fields)
            {
                if (field.FieldType != typeof(CompSig))
                    continue;

                try
                {
                    (field.GetValue(null) as CompSig)?.PreResolve();
                }
                catch (Exception ex)
                {
                    DLog.Debug($"[CompSig] 预解析 {current.FullName}.{field.Name} 时发生错误。{ex.Message}");
                }
            }
        }
    }

    internal static void ClearCache()
    {
        TextAddressCache.Clear();
        StaticAddressCache.Clear();
    }

    private void ResolveText()
    {
        if (Volatile.Read(ref hasResolvedText))
            return;

        lock (resolveLock)
        {
            if (hasResolvedText)
                return;

            var scanner = ISigScanner.Instance();

            foreach (var signature in signatures)
            {
                if (TextAddressCache.TryGetValue(signature, out var cachedAddress))
                {
                    resolvedSignature  = signature;
                    scannedTextAddress = cachedAddress;
                    Volatile.Write(ref hasResolvedText, true);
                    return;
                }

                if (!scanner.TryScanText(signature, out var address))
                    continue;

                TextAddressCache[signature] = address;
                resolvedSignature           = signature;
                scannedTextAddress          = address;
                Volatile.Write(ref hasResolvedText, true);
                return;
            }

            resolvedSignature = signatures[0];
            Volatile.Write(ref hasResolvedText, true);
        }
    }

    #region 常量

    private const BindingFlags PRERESOLVE_FIELD_FLAGS = BindingFlags.Static    |
                                                        BindingFlags.Public    |
                                                        BindingFlags.NonPublic |
                                                        BindingFlags.DeclaredOnly;

    #endregion
}

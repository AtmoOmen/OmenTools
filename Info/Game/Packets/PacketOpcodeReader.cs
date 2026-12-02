using System.Runtime.InteropServices;
using OmenTools.Dalamud;
using OmenTools.Interop.Game.Models;

namespace OmenTools.Info.Game.Packets;

internal static class PacketOpcodeReader
{
    internal static int Read(string name, params ReadOnlySpan<(CompSig Signature, int Offset)> signatures)
    {
        var scanner = ISigScanner.Instance();

        foreach (var (signature, offset) in signatures)
        {
            if (scanner.TryScanText(signature.Signature, out var address))
                return Marshal.ReadInt32(address, offset);
        }

        DLog.Error($"无法定位“{name}”数据包操作码。");
        return -1;
    }
}

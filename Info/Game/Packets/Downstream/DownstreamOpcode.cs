using OmenTools.Interop.Game.Models;

namespace OmenTools.Info.Game.Packets.Downstream;

/// <summary>
///     统一解析客户端下行数据包的操作码。
/// </summary>
public static class DownstreamOpcode
{
    /// <summary>
    ///     从心跳处理逻辑中解析的下行心跳操作码。
    /// </summary>
    public static int HeartbeatOpcode { get; }

    static DownstreamOpcode() =>
        HeartbeatOpcode = PacketOpcodeReader.Read("Heartbeat", (HeartbeatOpcodeBaseSig, 2));

    #region 常量

    private static readonly CompSig HeartbeatOpcodeBaseSig =
        new("41 BC ?? ?? ?? ?? 49 8D 8E");

    #endregion
}

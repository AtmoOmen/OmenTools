namespace OmenTools.Info.Lumina.ULD;

/// <summary>
///     描述界面布局文件中单个部件的纹理路径、纹理坐标与尺寸。
/// </summary>
/// <param name="TexturePath">部件纹理在游戏资源中的路径。</param>
/// <param name="U">纹理左上角横坐标。</param>
/// <param name="V">纹理左上角纵坐标。</param>
/// <param name="Width">纹理裁剪宽度。</param>
/// <param name="Height">纹理裁剪高度。</param>
/// <param name="SupportsTheme">纹理是否支持界面主题变体。</param>
public readonly record struct ULDPartInfo
(
    string TexturePath,
    ushort U,
    ushort V,
    ushort Width,
    ushort Height,
    bool   SupportsTheme
);

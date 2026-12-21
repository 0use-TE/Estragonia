using System.Diagnostics.CodeAnalysis;
using Avalonia.Platform;
using Avalonia.Skia;
using SkiaSharp;

namespace JLeb.Estragonia;

/// <summary>A render target that uses an underlying Skia surface.</summary>
internal sealed class GodotSkiaRenderTarget : ISkiaGpuRenderTarget {

	private readonly GodotSkiaSurface _surface;
	private readonly GRContext _grContext;
	private readonly double _renderScaling;

	[SuppressMessage("ReSharper", "CompareOfFloatsByEqualityOperator", Justification = "Doesn't affect correctness")]
	public PlatformRenderTargetState State
		=> _surface.IsDisposed || _surface.IsRetired || _grContext.IsAbandoned || _renderScaling != _surface.RenderScaling
			? PlatformRenderTargetState.Corrupted
			: PlatformRenderTargetState.Ready;

	public GodotSkiaRenderTarget(GodotSkiaSurface surface, GRContext grContext) {
		_renderScaling = surface.RenderScaling;
		_surface = surface;
		_grContext = grContext;
	}

	public ISkiaGpuRenderSession BeginRenderingSession(IRenderTarget.RenderTargetSceneInfo sceneInfo)
		=> new GodotSkiaGpuRenderSession(_surface, _grContext);

	public void Dispose() {
	}

}

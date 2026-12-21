using System;
using Avalonia.Platform.Surfaces;
using Godot;

namespace JLeb.Estragonia;

/// <summary>A surface Avalonia renders into, exposed to Godot as a texture.</summary>
/// <remarks>Either GPU-backed (<see cref="GodotSkiaSurface"/>) or CPU-backed (<see cref="GodotSoftwareSurface"/>).</remarks>
internal interface IGodotRenderSurface : IPlatformRenderSurface, IDisposable {

	Texture2D GdTexture { get; }

	double RenderScaling { get; set; }

	ulong DrawCount { get; }

	bool IsDisposed { get; }

	/// <summary>
	/// Kept only to show its last frame while a new surface (another size) is drawn: Avalonia must not draw into it any more, so it
	/// is not ready and its render target is corrupted — Avalonia then makes a target on the new surface.
	/// </summary>
	bool IsRetired { get; set; }

}

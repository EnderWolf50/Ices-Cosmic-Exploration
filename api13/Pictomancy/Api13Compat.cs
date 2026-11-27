// API 13 build of Pictomancy (see api13/Api13.BeforeSdk.targets).
global using ISigScanner = Dalamud.Game.ISigScanner; // Dalamud.Plugin.Services.ISigScanner in API 14+

using Dalamud.Plugin;
using FFXIVClientStructs.FFXIV.Client.Graphics.Kernel;
using FFXIVClientStructs.FFXIV.Client.Graphics.Render;
using System.Runtime.CompilerServices;
using SharpDX.Direct3D11;

namespace Pictomancy
{
    internal static unsafe class Api13ClientStructsCompat
    {
        // API 14+ names RenderTargetManager+0x70 DepthStencil; API 13 calls the same field Unk70
        // (both FFXIVClientStructs builds place it at 0x70 between Unk68 and Unk78).
        extension(ref RenderTargetManager manager)
        {
            // Unk70 is private in the API 13 build, so read the slot directly.
            public Texture* DepthStencil => *(Texture**)((byte*)Unsafe.AsPointer(ref manager) + 0x70);
        }
    }
}

// KamiToolKit stubs: only the PctOptions.EnableKtkOutput path reaches these types.
namespace KamiToolKit
{
    internal static class KamiToolKitLibrary
    {
        public static void Initialize(IDalamudPluginInterface pluginInterface, string name)
            => throw new NotSupportedException("KamiToolKit output is unavailable in the Dalamud API 13 build of Pictomancy.");

        public static void Dispose() { }
    }
}

namespace KamiToolKit.Overlay.UiOverlay
{
    internal sealed class OverlayController : IDisposable
    {
        public void AddNode(object node) { }

        public void Dispose() { }
    }
}

namespace Pictomancy
{
    internal sealed class PctOverlayNode
    {
        public bool IsVisible { get; set; }

        public void UpdateTexture(Texture2D? texture2D, ShaderResourceView? shaderResourceView) { }
    }
}

using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using System;

namespace gcgcg
{
    public static class Program
    {
        private static void Main(string[] args)
        {
            var nativeWindowSettings = new NativeWindowSettings()
            {
                ClientSize = new Vector2i(800, 800),
                Title = "CG_N4",
                // This is needed to run on macos
                Flags = ContextFlags.ForwardCompatible,
            };

            using var window = new Mundo(GameWindowSettings.Default, nativeWindowSettings);

            // "--prints [pasta]": gera os prints do README e fecha (ver Captura.cs)
            int i = Array.IndexOf(args, "--prints");
            if (i >= 0)
                window.RoteiroPrints(i + 1 < args.Length ? args[i + 1] : "prints");

            window.Run();
        }
    }
}

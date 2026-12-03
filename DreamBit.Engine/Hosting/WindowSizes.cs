using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace DreamBit.Engine.Hosting
{
    /// <summary>
    /// Tamanhos de janela 16:9 para a opção "Tamanho da janela": os que cabem no monitor (menores que a tela, para a
    /// barra de título caber) e a escolha do próximo ao apertar esquerda/direita.
    /// </summary>
    public static class WindowSizes
    {
        public static readonly IReadOnlyList<Point> Standard = new[]
        {
            new Point(1280, 720), new Point(1600, 900), new Point(1920, 1080),
            new Point(2560, 1440), new Point(3200, 1800), new Point(3840, 2160),
        };

        /// <summary>Os tamanhos que cabem num monitor de <paramref name="display"/> pixels (pelo menos o menor).</summary>
        public static IReadOnlyList<Point> Fitting(Point display)
        {
            var fitting = Standard.Where(size => size.X <= display.X && size.Y < display.Y).ToList();
            return fitting.Count > 0 ? fitting : new List<Point> { Standard[0] };
        }

        /// <summary>O tamanho <paramref name="step"/> casas depois de <paramref name="current"/> na lista (dá a volta). Um
        /// tamanho fora da lista conta como o mais próximo dela.</summary>
        public static Point Next(IReadOnlyList<Point> sizes, Point current, int step)
        {
            int index = Nearest(sizes, current);
            return sizes[((index + step) % sizes.Count + sizes.Count) % sizes.Count];
        }

        /// <summary>O tamanho da lista mais perto de <paramref name="size"/> (pela largura).</summary>
        public static Point Closest(IReadOnlyList<Point> sizes, Point size) => sizes[Nearest(sizes, size)];

        private static int Nearest(IReadOnlyList<Point> sizes, Point size)
        {
            int best = 0;
            for (int i = 1; i < sizes.Count; i++)
                if (Math.Abs(sizes[i].X - size.X) < Math.Abs(sizes[best].X - size.X))
                    best = i;
            return best;
        }
    }
}

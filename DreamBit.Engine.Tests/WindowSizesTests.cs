using DreamBit.Engine.Hosting;
using Microsoft.Xna.Framework;
using Xunit;

namespace DreamBit.Engine.Tests
{
    public class WindowSizesTests
    {
        [Fact]
        public void Fitting_SoOsQueCabemNoMonitor()
        {
            Assert.Equal(new[] { new Point(1280, 720), new Point(1600, 900) }, WindowSizes.Fitting(new Point(1920, 1080)));
            Assert.Equal(new[] { new Point(1280, 720) }, WindowSizes.Fitting(new Point(1024, 768)));
        }

        [Fact]
        public void Next_DaAVoltaEAproximaTamanhoForaDaLista()
        {
            var sizes = WindowSizes.Fitting(new Point(2560, 1440));
            Assert.Equal(new Point(1920, 1080), WindowSizes.Next(sizes, new Point(1600, 900), 1));
            Assert.Equal(new Point(1280, 720), WindowSizes.Next(sizes, new Point(1920, 1080), 1));
            Assert.Equal(new Point(1920, 1080), WindowSizes.Next(sizes, new Point(1280, 720), -1));
            Assert.Equal(new Point(1600, 900), WindowSizes.Closest(sizes, new Point(1700, 950)));
        }
    }
}

using System;
using System.IO;
using DreamBit.Engine.Hosting;
using DreamBit.Engine.Saving;
using Xunit;

namespace DreamBit.Engine.Tests
{
    public class CrashLogTests
    {
        [Fact]
        public void Write_AnexaAFalhaNaPastaDosSaves()
        {
            var folder = Path.Combine(Path.GetTempPath(), "dbcrash_" + Guid.NewGuid().ToString("N"));
            SaveGame.Folder = folder;
            try
            {
                CrashLog.Write(new InvalidOperationException("primeira"), "1.2.0");
                CrashLog.Write(new InvalidOperationException("segunda"), "1.2.0");

                var text = File.ReadAllText(Path.Combine(folder, CrashLog.FileName));
                Assert.Contains("versão 1.2.0", text);
                Assert.Contains("primeira", text);
                Assert.Contains("segunda", text);
            }
            finally
            {
                SaveGame.Folder = null!;
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
            }
        }
    }
}

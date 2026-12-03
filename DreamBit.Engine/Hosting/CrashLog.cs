using System;
using System.Globalization;
using System.IO;
using DreamBit.Engine.Saving;

namespace DreamBit.Engine.Hosting
{
    /// <summary>
    /// Registro de falhas: uma exceção que derruba o jogo é anexada a <c>crash.log</c>, na pasta dos saves
    /// (<see cref="SaveGame.Folder"/>), com a data e a versão do jogo. Chame <see cref="Install"/> no começo do Main.
    /// </summary>
    public static class CrashLog
    {
        public const string FileName = "crash.log";

        /// <summary>Caminho do registro (na pasta dos saves do jogo).</summary>
        public static string FilePath => Path.Combine(SaveGame.Folder, FileName);

        /// <summary>Passa a gravar no registro toda exceção não tratada do processo.</summary>
        public static void Install(string gameVersion)
        {
            AppDomain.CurrentDomain.UnhandledException += (_, arguments) => Write(arguments.ExceptionObject, gameVersion);
        }

        /// <summary>Anexa uma falha ao registro. Nunca lança: se nem o registro der para gravar, desiste em silêncio.</summary>
        public static void Write(object exception, string gameVersion)
        {
            try
            {
                Directory.CreateDirectory(SaveGame.Folder);
                var stamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                File.AppendAllText(FilePath,
                    $"==== {stamp} · versão {gameVersion} · {Environment.OSVersion} · .NET {Environment.Version}{Environment.NewLine}" +
                    $"{exception}{Environment.NewLine}{Environment.NewLine}");
            }
            catch (Exception writeFailure) when (writeFailure is IOException or UnauthorizedAccessException)
            {
            }
        }
    }
}

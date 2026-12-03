using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace DreamBit.Engine.Saving
{
    /// <summary>
    /// Progresso persistente do jogo (save game): um dicionário chave→valor tipado, salvo em
    /// JSON. Pensado para ser usado por scripts (<c>SaveGame.SetInt("fase", 2)</c>,
    /// <c>SaveGame.Save()</c>). Simples e sem dependências: um único arquivo por perfil.
    /// </summary>
    public static class SaveGame
    {
        private static readonly Dictionary<string, string> _data = new(StringComparer.Ordinal);

        /// <summary>Nome da pasta do jogo em %AppData% (o jogo define; padrão "DreamBit").</summary>
        public static string GameFolderName { get; set; } = "DreamBit";

        /// <summary>Pasta dos saves (%AppData%/&lt;GameFolderName&gt;), ou outra definida pelo jogo.</summary>
        public static string Folder
        {
            get => _folder ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), GameFolderName);
            set => _folder = value;
        }
        private static string? _folder;

        /// <summary>Caminho padrão do arquivo de save (na pasta de dados do usuário).</summary>
        public static string DefaultPath => Path.Combine(Folder, "savegame.json");

        // ---- leitura/escrita tipada ----

        public static void SetString(string key, string value) => _data[key] = value ?? string.Empty;
        public static void SetInt(string key, int value) => _data[key] = value.ToString(CultureInfo.InvariantCulture);
        public static void SetFloat(string key, float value) => _data[key] = value.ToString(CultureInfo.InvariantCulture);
        public static void SetBool(string key, bool value) => _data[key] = value ? "1" : "0";

        public static string GetString(string key, string fallback = "")
            => _data.TryGetValue(key, out var v) ? v : fallback;

        public static int GetInt(string key, int fallback = 0)
            => _data.TryGetValue(key, out var v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var r) ? r : fallback;

        public static float GetFloat(string key, float fallback = 0f)
            => _data.TryGetValue(key, out var v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var r) ? r : fallback;

        public static bool GetBool(string key, bool fallback = false)
            => _data.TryGetValue(key, out var v) ? v == "1" || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase) : fallback;

        public static bool Has(string key) => _data.ContainsKey(key);
        public static void Delete(string key) => _data.Remove(key);
        public static void Clear() => _data.Clear();

        /// <summary>Instantâneo atual (para inspeção/testes).</summary>
        public static IReadOnlyDictionary<string, string> Snapshot() => new Dictionary<string, string>(_data);

        // ---- persistência ----

        /// <summary>Grava no arquivo (padrão <see cref="DefaultPath"/>). Escreve num temporário ao lado e só então troca
        /// pelo save antigo: uma queda no meio da gravação deixa o save anterior inteiro.</summary>
        public static void Save(string? path = null)
        {
            path ??= DefaultPath;
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
            var temporary = path + ".tmp";
            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, _data);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporary, path, overwrite: true);
        }

        /// <summary>Carrega do arquivo, substituindo o estado atual. Retorna false (sem mexer no estado) se o arquivo não
        /// existir ou não puder ser lido.</summary>
        public static bool Load(string? path = null)
        {
            var loaded = Peek(path ?? DefaultPath);
            if (loaded == null)
                return false;
            _data.Clear();
            foreach (var entry in loaded)
                _data[entry.Key] = entry.Value;
            return true;
        }

        /// <summary>Lê um arquivo de save sem alterar o estado atual (null se não existir ou não puder ser lido).</summary>
        public static IReadOnlyDictionary<string, string>? Peek(string path)
        {
            if (!File.Exists(path))
                return null;
            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));
            }
            catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>True se existe um arquivo de save no caminho informado (ou no padrão).</summary>
        public static bool Exists(string? path = null) => File.Exists(path ?? DefaultPath);
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace GarudaLauncher
{
    internal static class CoopBackend
    {
        internal const string Setting = "GARUDA_4PLAYERS_COOP";
        internal const string FolderName = "4PlayersCoop";
        private static string RuntimeBin { get { return Path.Combine(Paths.RepoRoot, @"larp_engine\bin"); } }
        internal static string Root { get { return Path.Combine(RuntimeBin, "mods", FolderName); } }
        // Keep the same executable name so NVIDIA selects the existing GARUDA profile.
        internal static string Runner(LauncherConfig cfg)
        {
            return Path.Combine(Path.GetDirectoryName(cfg.RunnerPath) ?? "", FolderName, Path.GetFileName(cfg.RunnerPath));
        }
        internal static string Guide { get { return Path.Combine(Root, "PANDUAN-ID.md"); } }
        internal static string DataDir { get { return Paths.DataDir + "-4playerscoop-v210"; } }
        internal static string SettingsFile { get { return Path.Combine(DataDir, @"7952987A\settings.ini"); } }

        internal static bool Selected(LauncherConfig cfg)
        {
            return cfg.CoopEnabled && !cfg.ModsDisabled;
        }

        internal static Dictionary<string, string> BuildEnv(LauncherConfig cfg, SystemStatus status)
        {
            var env = AmerBackend.BuildEnv(cfg, status, false, persistSettings: false);
            env["LARP_DATA_DIR"] = DataDir;
            env["LARP_LAZY_PIPELINES"] = "0";
            env["LARP_LAZY_DRAWN_REPLAY"] = "0";
            env["LARP_CUT_PSO_PRELOAD"] = "0";
            env["LARP_HIDE_PIPELINE_BANNER"] = "0";
            env["LARP_LOG"] = "info";
            env["NO_COLOR"] = "1";
            env["VICTORY_SCRIPTHOOK"] = "1";
            env["VICTORY_SCRIPTHOOK_DIR"] = Path.Combine(Root, "runtime");
            string controls = Path.Combine(DataDir, "bindings.ini");
            if (File.Exists(controls) || File.Exists(SourceBindingsFile)) env["LARP_MNK_BINDINGS"] = controls;
            return env;
        }

        private static string SourceBindingsFile
        {
            get { return File.Exists(Paths.BindingsFile) ? Paths.BindingsFile : Path.Combine(Paths.RepoRoot, "bindings.ini"); }
        }

        internal static void PrepareData()
        {
            string destination = DataDir;
            if (Directory.Exists(destination)) return;
            string stage = destination + ".seed-" + Guid.NewGuid().ToString("N");
            try
            {
                string title = Path.Combine(stage, "7952987A");
                Directory.CreateDirectory(title);
                if (File.Exists(Paths.TitleSettingsFile))
                    File.Copy(Paths.TitleSettingsFile, Path.Combine(title, "settings.ini"));
                string saves = Path.Combine(Paths.DataDir, @"7952987A\saves");
                if (Directory.Exists(saves)) SaveStore.CopyTree(saves, Path.Combine(title, "saves"));
                if (File.Exists(SourceBindingsFile))
                    File.Copy(SourceBindingsFile, Path.Combine(stage, "bindings.ini"));
                string input = Path.Combine(Paths.DataDir, "coop-input.cfg");
                if (File.Exists(input))
                    File.Copy(input, Path.Combine(stage, "coop-input.cfg"));
                try { Directory.Move(stage, destination); }
                catch (IOException) { if (!Directory.Exists(destination)) throw; }
            }
            finally
            {
                if (Directory.Exists(stage)) Directory.Delete(stage, true);
            }
        }

        internal static void ApplyEnvironment(ProcessStartInfo psi, LauncherConfig cfg, SystemStatus status)
        {
            psi.WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(Runner(cfg)));
            foreach (string key in psi.EnvironmentVariables.Keys.Cast<string>().ToArray())
                if (key.StartsWith("LARP_", StringComparison.OrdinalIgnoreCase)
                    || key.StartsWith("GARUDA_", StringComparison.OrdinalIgnoreCase)
                    || key.StartsWith("VICTORY_SCRIPTHOOK", StringComparison.OrdinalIgnoreCase))
                    psi.EnvironmentVariables.Remove(key);
            foreach (var item in BuildEnv(cfg, status)) psi.EnvironmentVariables[item.Key] = item.Value;
        }

        internal static string Validate(LauncherConfig cfg, string gameExe)
        {
            string runner = Runner(cfg);
            if (!File.Exists(runner)) return Strings.Get(cfg.Language, "coop_engine_missing");

            string bin = Path.GetDirectoryName(runner);
            string[] payload = {
                Path.Combine(bin, @"D3D12\D3D12Core.dll"), Path.Combine(bin, "SDL3.dll"),
                Path.Combine(Root, @"runtime\shvi\shvi_core.dll"),
                Path.Combine(Root, @"runtime\shvi\plugins\story_probe.asi")
            };
            if (payload.Any(path => !File.Exists(path)))
                return Strings.Get(cfg.Language, "coop_missing");

            try
            {
                using (var reader = new BinaryReader(File.OpenRead(gameExe)))
                {
                    reader.BaseStream.Position = 0x3c;
                    reader.BaseStream.Position = reader.ReadUInt32();
                    if (reader.ReadUInt32() != 0x00004550)
                        return Strings.Get(cfg.Language, "coop_wrong_game");
                    reader.BaseStream.Position += 4;
                    if (reader.ReadUInt32() != 1794606036)
                        return Strings.Get(cfg.Language, "coop_wrong_game");
                }
            }
            catch (IOException) { return Strings.Get(cfg.Language, "coop_wrong_game"); }
            catch (UnauthorizedAccessException) { return Strings.Get(cfg.Language, "coop_wrong_game"); }

            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
                "larp", "larp-znver5", "garuda", "vodka", "vodka-coop", "vodka-launcher", "victory",
                Path.GetFileNameWithoutExtension(cfg.RunnerPath)
            };
            var processes = Process.GetProcesses();
            try
            {
                return processes.Any(process => names.Contains(process.ProcessName))
                    ? Strings.Get(cfg.Language, "coop_game_running") : "";
            }
            finally { foreach (var process in processes) process.Dispose(); }
        }
    }
}

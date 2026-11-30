using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Launching
{
    public sealed record LaunchResult(bool Success, string Code = "", string Title = "", string Message = "")
    {
        public static LaunchResult Ok() => new(true);
        public static LaunchResult Fail(string code, string title, string message) => new(false, code, title, message);
    }

    public static class GameLauncher
    {
        public const string ExecutableRelativePath = @"FortniteGame\Binaries\Win64\FortniteClient-Win64-Shipping.exe";

        private const string BaseArguments = "-epicapp=Fortnite -epicenv=Prod -epiclocale=en-us -epicportal -skippatchcheck -nobe -fromfl=eac -fltoken=none";

        private static readonly SemaphoreSlim LaunchLock = new(1, 1);
        private static Process? _process;

        public static event EventHandler<int>? GameExited;

        public static bool IsRunning
        {
            get
            {
                try { return _process is { HasExited: false }; }
                catch (InvalidOperationException) { return false; }
            }
        }

        public static string GetExecutablePath(string gamePath) => Path.Combine(gamePath, ExecutableRelativePath);

        public static async Task<LaunchResult> LaunchAsync(string gamePath, string exchangeCode)
        {
            if (!await LaunchLock.WaitAsync(0))
                return LaunchResult.Fail("LE-0000", "Already launching", "Fortnite is already being launched, give it a second.");

            try
            {
                if (IsRunning)
                {
                    Logger.Log("[GameLaunch] Fortnite is already running.");
                    return LaunchResult.Fail("LE-0001", "Fortnite is already running", "Close Fortnite before launching it again.");
                }

                string exePath = GetExecutablePath(gamePath);
                if (!File.Exists(exePath))
                {
                    Logger.Log($"[GameLaunch] Executable not found at {exePath}");
                    return LaunchResult.Fail("LE-0005", "Launch failed", "The game files selected are either corrupted or incomplete. Try importing the build again.");
                }

                // Prerequisites (redirect / console DLLs) would go here, see the commented section at the bottom.
                // var prereq = await Prerequisites.InstallAsync(gamePath);
                // if (!prereq.Success) return prereq;

                var startInfo = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = BuildArguments(exchangeCode),
                    WorkingDirectory = Path.GetDirectoryName(exePath)!,
                    UseShellExecute = false
                };

                Logger.Log($"[GameLaunch] Starting {exePath}");

                Process? process;
                try
                {
                    process = Process.Start(startInfo);
                }
                catch (Win32Exception ex)
                {
                    Logger.Log($"[GameLaunch] Process.Start failed: {ex.Message}");
                    return LaunchResult.Fail("LE-0007", "Launch failed", "Windows refused to start the game executable. Check that your antivirus isn't blocking it.");
                }

                if (process == null)
                {
                    Logger.Log("[GameLaunch] Process.Start returned null.");
                    return LaunchResult.Fail("LE-0008", "Launch failed", "The Fortnite process did not start correctly.");
                }

                process.EnableRaisingEvents = true;
                process.Exited += OnProcessExited;
                _process = process;

                Logger.Log($"[GameLaunch] Fortnite started (pid {process.Id}).");

                // DLL injection would go here once the process is up, see the commented section at the bottom.
                // await Prerequisites.InjectAsync(process, gamePath);

                return LaunchResult.Ok();
            }
            catch (Exception ex)
            {
                Logger.Log($"[GameLaunch] Unexpected error while launching: {ex}");
                Kill();
                return LaunchResult.Fail("LE-0009", "Launch failed", "An unknown error stopped Fortnite from launching. Try again or contact support.");
            }
            finally
            {
                LaunchLock.Release();
            }
        }

        public static void Kill()
        {
            try
            {
                if (IsRunning)
                {
                    Logger.Log("[GameLaunch] Killing Fortnite.");
                    _process!.Kill(entireProcessTree: true);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"[GameLaunch] Failed to kill Fortnite: {ex.Message}");
            }
        }

        private static string BuildArguments(string exchangeCode) => $"{BaseArguments} -AUTH_LOGIN=unused -AUTH_PASSWORD={exchangeCode} -AUTH_TYPE=exchangecode";

        private static void OnProcessExited(object? sender, EventArgs e)
        {
            if (sender is not Process process) return;

            int exitCode;
            try { exitCode = process.ExitCode; }
            catch (InvalidOperationException) { exitCode = -1; }

            process.Exited -= OnProcessExited;
            process.Dispose();
            if (ReferenceEquals(_process, process)) _process = null;

            Logger.Log($"[GameLaunch] Fortnite exited with code {exitCode}.");

            Application.Current?.Dispatcher.BeginInvoke(() => GameExited?.Invoke(null, exitCode));
        }

        /*
        // ---------------------------------------------------------------------------------------------
        // Prerequisites: download the redirect / console DLLs and inject them. Not used yet.
        // ---------------------------------------------------------------------------------------------
        //
        // Changes from the old version:
        //  - one shared HttpClient instead of a new one per download (new ones leak sockets)
        //  - downloads to a .tmp file and moves it into place, so a failed download never leaves a broken DLL
        //  - no UI in here, failures come back as a LaunchResult like everything else
        //  - the console DLL waits for the game's main window instead of a blind 20 second delay
        //  - no .Wait() anywhere, that deadlocks the UI thread
        //
        // You'll still need a DllInjector (the old InjectRedirect) and the backend URLs in Config.

        public static class Prerequisites
        {
            private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };

            private const string RedirectDll = "StormClient.dll";
            private const string ConsoleDll = "StormConsole.dll";

            public static async Task<LaunchResult> InstallAsync(string gamePath)
            {
                bool useLocalhost = Registry.FetchKeyBoolean("UseLocalhostRedirect");
                string redirectUrl = $"{Config.BackendConfiguration.LauncherServiceUrl}/api/prerequisites/{(useLocalhost ? "StormClientLH.dll" : RedirectDll)}";

                if (!await DownloadAsync(redirectUrl, Path.Combine(gamePath, RedirectDll)))
                    return LaunchResult.Fail("LE-0010", "Failed to install prerequisites", "Couldn't download the files needed to launch Fortnite.");

                if (Registry.FetchKeyBoolean("ConsoleEnabled"))
                {
                    string consoleUrl = $"{Config.BackendConfiguration.LauncherServiceUrl}/api/prerequisites/{ConsoleDll}";
                    // console is optional, don't fail the launch over it
                    await DownloadAsync(consoleUrl, Path.Combine(gamePath, ConsoleDll));
                }

                return LaunchResult.Ok();
            }

            public static async Task InjectAsync(Process process, string gamePath)
            {
                // give the process a moment to map its modules before injecting the redirect
                await Task.Delay(2000);
                DllInjector.Inject(process.Id, Path.Combine(gamePath, RedirectDll));

                string consolePath = Path.Combine(gamePath, ConsoleDll);
                if (Registry.FetchKeyBoolean("ConsoleEnabled") && File.Exists(consolePath))
                {
                    // wait until the game window actually exists (up to 60s) instead of guessing
                    for (int i = 0; i < 120 && !process.HasExited; i++)
                    {
                        process.Refresh();
                        if (process.MainWindowHandle != IntPtr.Zero) break;
                        await Task.Delay(500);
                    }

                    if (!process.HasExited)
                        DllInjector.Inject(process.Id, consolePath);
                }
            }

            private static async Task<bool> DownloadAsync(string url, string destination)
            {
                string tempPath = destination + ".tmp";
                try
                {
                    Logger.Log($"[GameLaunch] Downloading {Path.GetFileName(destination)}");

                    using (var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
                    {
                        response.EnsureSuccessStatusCode();
                        await using var file = File.Create(tempPath);
                        await response.Content.CopyToAsync(file);
                    }

                    File.Move(tempPath, destination, overwrite: true);
                    return true;
                }
                catch (Exception ex)
                {
                    Logger.Log($"[GameLaunch] Download of {url} failed: {ex.Message}");
                    try { File.Delete(tempPath); } catch { }
                    return false;
                }
            }
        }
        */
    }
}

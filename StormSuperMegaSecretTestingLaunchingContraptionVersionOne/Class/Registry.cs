using Microsoft.Win32;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class
{
    class Registry
    {
        public static string FetchKey(string keyPath)
        {
            try
            {
                string directory = @"StormLauncher";

                using (RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(directory))
                {
                    if (key != null)
                    {
                        object value = key.GetValue(keyPath);
                        if (value != null)
                        {
                            Logger.Log($"[Registry] Found requested key '{keyPath}'");
                            return value.ToString();
                        }

                        Logger.Log("[Registry] Key not found!");
                        return null;
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"[Registry] Failed to get registry key. {ex.Message}");
                return null;
            }
        }

        public static async Task<string> FetchKeyAsync(string keyPath)
        {
            try
            {
                string directory = @"StormLauncher";

                return await Task.Run(() =>
                {
                    using (RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(directory))
                    {
                        if (key != null)
                        {
                            object value = key.GetValue(keyPath);

                            if (value != null)
                            {
                                Logger.Log($"[Registry] Retrieved {keyPath}!");
                                return value.ToString();
                            }

                            Logger.Log($"[Registry] {keyPath} not found!");
                            return null;
                        }

                        return null;
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.Log($"[Registry] Failed to fetch {keyPath}! {ex}");
                return null;
            }
        }

        public static bool FetchKeyBoolean(string keyPath)
        {
            try
            {
                string directory = @"StormLauncher";

                using (RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(directory))
                {
                    if (key == null)
                    {
                        return false;
                    }

                    object value = key.GetValue(keyPath);

                    if (value == null)
                    {
                        Logger.Log($"[Registry] {keyPath} not found!");
                        return false;
                    }

                    Logger.Log($"[Registry] Retrieved {keyPath}!");
                    return string.Equals(value.ToString(),"true", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"[Registry] Failed to fetch {keyPath}! {ex}");
                return false;
            }
        }

        public static async Task<bool> FetchKeyBooleanAsync(string keyPath)
        {
            try
            {
                string directory = @"StormLauncher";

                return await Task.Run(() =>
                {
                    using (RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(directory))
                    {
                        if (key != null)
                        {
                            object value = key.GetValue(keyPath);
                            if (value != null)
                            {
                                Logger.Log($"[Registry] Retrieved {keyPath}!");

                                if (value.ToString().ToLowerInvariant() == "true")
                                {
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }
                            }

                            Logger.Log($"[Registry] {keyPath} not found!");
                            return false;
                        }

                        return false;
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.Log($"[Registry] Failed to fetch {keyPath}! {ex}");
                return false;
            }
        }

        public static void SaveKey(string field, string value)
        {
            try
            {
                string registryKey = @"StormLauncher";

                using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(registryKey))
                {
                    if (key != null)
                    {
                        Logger.Log($"[Registry] Saved {field}!");
                        key.SetValue(field, value);
                    }
                    else
                    {
                        Logger.Log($"[Registry] Failed to create registry {field}!");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"[Registry] Failed to save {field}! {ex}");
            }
        }

        public static async Task SaveKeyAsync(string field, string value)
        {
            try
            {
                string registryKey = @"StormLauncher";

                await Task.Run(() =>
                {
                    using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(registryKey))
                    {
                        if (key != null)
                        {
                            Logger.Log($"[Registry] Saved {field}!");
                            key.SetValue(field, value);
                        }
                        else
                        {
                            Logger.Log($"[Registry] Failed to save {field}");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.Log($"[Registry] Failed to save {field}! {ex}");
            }
        }


        public static void DeleteKey(string keyPath)
        {
            try
            {
                string directory = @"StormLauncher";

                using (RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(directory, writable: true))
                {
                    if (key != null)
                    {
                        Logger.Log($"[Registry] Deleted {keyPath}!");
                        key.DeleteValue(keyPath);
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.Log($"[Registry] Failed to delete {keyPath}! {ex}");
            }
        }

        public static async Task DeleteKeyAsync(string keyPath)
        {
            try
            {
                string directory = @"StormLauncher";

                await Task.Run(() =>
                {
                    using (RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(directory, writable: true))
                    {
                        if (key != null)
                        {
                            Logger.Log($"[Registry] Deleted {keyPath}!");
                            key.DeleteValue(keyPath);
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.Log($"[Registry] Failed to delete {keyPath}! {ex}");
            }
        }
    }
}

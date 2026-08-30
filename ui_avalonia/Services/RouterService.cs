using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Renci.SshNet;

namespace ui_avalonia.Services
{
    public class RouterWebConfig
    {
        public string GatewayIp { get; set; } = string.Empty;
        public string WebProtocol { get; set; } = "http";
        public string WebPort { get; set; } = string.Empty;
        public string WebUsername { get; set; } = string.Empty;
        public string WebPassword { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    public class RouterSshConfig
    {
        public string GatewayIp { get; set; } = string.Empty;
        public string SshUsername { get; set; } = string.Empty;
        public string SshPassword { get; set; } = string.Empty;
        public int SshPort { get; set; } = 22;
        public bool RememberMe { get; set; }
        public string SshInterface { get; set; } = "wan";
    }

    public static class SecureStorage
    {
        private static readonly byte[] AdditionalEntropy = { 42, 11, 89, 23, 77, 90, 12, 55 };

        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return string.Empty;
            try
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = ProtectedData.Protect(plainBytes, AdditionalEntropy, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(encryptedBytes);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"DPAPI Encryption failed: {ex.Message}");
                // Fallback to Base64 in non-Windows environment or if DPAPI fails
                return "ERR_SEC_" + Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));
            }
        }

        public static string Decrypt(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText)) return string.Empty;
            try
            {
                if (encryptedText.StartsWith("ERR_SEC_"))
                {
                    string base64 = encryptedText.Substring(8);
                    return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
                }
                byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
                byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, AdditionalEntropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"DPAPI Decryption failed: {ex.Message}");
                return string.Empty;
            }
        }
    }

    public class RouterService
    {
        private SshClient? _sshClient;
        private ShellStream? _shellStream;

        private string GetConfigPath(string filename)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string configDir = Path.Combine(baseDir, "config");
            if (!Directory.Exists(configDir))
            {
                Directory.CreateDirectory(configDir);
            }
            return Path.Combine(configDir, filename);
        }

        // ═══════════════════════ Configuration Management ═══════════════════════

        public RouterWebConfig LoadWebConfig()
        {
            string path = GetConfigPath("router_web_config.json");
            if (!File.Exists(path)) return new RouterWebConfig();

            try
            {
                string json = File.ReadAllText(path);
                var config = JsonSerializer.Deserialize<RouterWebConfig>(json);
                if (config != null)
                {
                    config.WebPassword = SecureStorage.Decrypt(config.WebPassword);
                    return config;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading web config: {ex.Message}");
            }
            return new RouterWebConfig();
        }

        public void SaveWebConfig(RouterWebConfig config)
        {
            try
            {
                string path = GetConfigPath("router_web_config.json");
                if (!config.RememberMe)
                {
                    if (File.Exists(path)) File.Delete(path);
                    return;
                }

                // Sao chép để tránh thay đổi mật khẩu gốc trên giao diện
                var toSave = new RouterWebConfig
                {
                    GatewayIp = config.GatewayIp,
                    WebProtocol = config.WebProtocol,
                    WebPort = config.WebPort,
                    WebUsername = config.WebUsername,
                    WebPassword = SecureStorage.Encrypt(config.WebPassword),
                    RememberMe = config.RememberMe
                };

                string json = JsonSerializer.Serialize(toSave, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving web config: {ex.Message}");
            }
        }

        public RouterSshConfig LoadSshConfig()
        {
            string path = GetConfigPath("router_ssh_config.json");
            if (!File.Exists(path)) return new RouterSshConfig();

            try
            {
                string json = File.ReadAllText(path);
                var config = JsonSerializer.Deserialize<RouterSshConfig>(json);
                if (config != null)
                {
                    config.SshPassword = SecureStorage.Decrypt(config.SshPassword);
                    return config;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading ssh config: {ex.Message}");
            }
            return new RouterSshConfig();
        }

        public void SaveSshConfig(RouterSshConfig config)
        {
            try
            {
                string path = GetConfigPath("router_ssh_config.json");
                if (!config.RememberMe)
                {
                    if (File.Exists(path)) File.Delete(path);
                    return;
                }

                var toSave = new RouterSshConfig
                {
                    GatewayIp = config.GatewayIp,
                    SshUsername = config.SshUsername,
                    SshPassword = SecureStorage.Encrypt(config.SshPassword),
                    SshPort = config.SshPort,
                    RememberMe = config.RememberMe,
                    SshInterface = config.SshInterface
                };

                string json = JsonSerializer.Serialize(toSave, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving ssh config: {ex.Message}");
            }
        }

        // ═══════════════════════ Web Management ═══════════════════════

        public void OpenWebInterface(string gatewayIp, string protocol, string port, string username, string password, bool tryAutoLogin)
        {
            if (string.IsNullOrEmpty(gatewayIp)) return;

            string urlPort = string.IsNullOrEmpty(port) ? "" : $":{port}";
            string url;

            if (tryAutoLogin && !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                // Format: http://user:pass@ip:port
                url = $"{protocol}://{Uri.EscapeDataString(username)}:{Uri.EscapeDataString(password)}@{gatewayIp}{urlPort}";
            }
            else
            {
                url = $"{protocol}://{gatewayIp}{urlPort}";
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error opening browser: {ex.Message}");
            }
        }

        // ═══════════════════════ SSH Management ═══════════════════════

        public async Task<bool> PingRouterAsync(string gatewayIp)
        {
            if (string.IsNullOrEmpty(gatewayIp) || gatewayIp == "N/A") return false;
            try
            {
                var ping = new Ping();
                var reply = await ping.SendPingAsync(gatewayIp, 1000);
                return reply.Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }

        public void ConnectSshNative(string gatewayIp, string username, int port)
        {
            if (string.IsNullOrEmpty(gatewayIp)) return;

            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    // Mở cmd mới và chạy lệnh ssh
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c start cmd /k ssh -p {port} {username}@{gatewayIp}",
                        UseShellExecute = true
                    });
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    string script = $"tell application \"Terminal\" to do script \"ssh -p {port} {username}@{gatewayIp}\"";
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "osascript",
                        Arguments = $"-e '{script}'",
                        UseShellExecute = true
                    });
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "x-terminal-emulator",
                        Arguments = $"-e ssh -p {port} {username}@{gatewayIp}",
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error starting native SSH: {ex.Message}");
            }
        }

        public async Task<(bool success, string error)> ConnectSshInAppAsync(string gatewayIp, string username, string password, int port)
        {
            DisconnectSsh();

            try
            {
                var connInfo = new ConnectionInfo(gatewayIp, port, username,
                    new PasswordAuthenticationMethod(username, password))
                {
                    Timeout = TimeSpan.FromSeconds(5)
                };

                _sshClient = new SshClient(connInfo);

                await Task.Run(() => _sshClient.Connect());

                if (_sshClient.IsConnected)
                {
                    // Tạo ShellStream giả lập terminal
                    _shellStream = _sshClient.CreateShellStream("AuraLinkTerminal", 80, 24, 800, 600, 1024);
                    return (true, string.Empty);
                }

                return (false, "Không thể kết nối SSH.");
            }
            catch (Exception ex)
            {
                DisconnectSsh();
                return (false, ex.Message);
            }
        }

        public void DisconnectSsh()
        {
            try
            {
                _shellStream?.Close();
                _shellStream?.Dispose();
                _shellStream = null;

                if (_sshClient != null)
                {
                    if (_sshClient.IsConnected) _sshClient.Disconnect();
                    _sshClient.Dispose();
                    _sshClient = null;
                }
            }
            catch { }
        }

        public bool IsSshConnected => _sshClient != null && _sshClient.IsConnected;

        public ShellStream? SshShellStream => _shellStream;

        // ═══════════════════════ Bandwidth Monitoring via SSH ═══════════════════════

        public async Task<(long rxBytes, long txBytes)> GetRouterTrafficBytesAsync(string interfaceName)
        {
            if (_sshClient == null || !_sshClient.IsConnected) return (0, 0);

            try
            {
                // Gửi lệnh đọc file /proc/net/dev
                var cmd = _sshClient.CreateCommand("cat /proc/net/dev");
                var output = await Task.Run(() => cmd.Execute());

                if (string.IsNullOrEmpty(output)) return (0, 0);

                // Tìm dòng chứa interfaceName (ví dụ: pppoe-wan, wan, eth1)
                // Định dạng dòng:  eth0: 2423423  342423    0    0    0     0          0          0  2342342  234234    0    0    0     0       0          0
                string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (line.Contains(interfaceName))
                    {
                        var parts = line.Split(new[] { ' ', ':' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 10)
                        {
                            // parts[0] là tên interface
                            // parts[1] là rx bytes (tải xuống)
                            // parts[9] là tx bytes (tải lên)
                            if (long.TryParse(parts[1], out long rx) && long.TryParse(parts[9], out long tx))
                            {
                                return (rx, tx);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error reading traffic via SSH: {ex.Message}");
            }

            return (0, 0);
        }

        public async Task<(double cpuPercent, double ramUsedMb, double ramTotalMb)> GetRouterSystemStatsAsync()
        {
            if (_sshClient == null || !_sshClient.IsConnected) return (0, 0, 0);

            try
            {
                var cmd = _sshClient.CreateCommand("head -n 1 /proc/stat; grep -E 'MemTotal|MemAvailable|MemFree' /proc/meminfo");
                var output = await Task.Run(() => cmd.Execute());
                if (string.IsNullOrWhiteSpace(output)) return (0, 0, 0);

                double cpuPercent = 0;
                double ramTotalMb = 0;
                double ramAvailableMb = 0;

                var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (line.StartsWith("cpu "))
                    {
                        var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 5 && long.TryParse(parts[1], out long user) && long.TryParse(parts[3], out long sys) && long.TryParse(parts[4], out long idle))
                        {
                            long total = user + sys + idle;
                            if (total > 0)
                            {
                                cpuPercent = Math.Round(((user + sys) * 100.0) / total, 1);
                            }
                        }
                    }
                    else if (line.StartsWith("MemTotal:"))
                    {
                        var parts = line.Split(new[] { ' ', ':' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2 && double.TryParse(parts[1], out double kb))
                        {
                            ramTotalMb = Math.Round(kb / 1024.0, 1);
                        }
                    }
                    else if (line.StartsWith("MemAvailable:") || (ramAvailableMb == 0 && line.StartsWith("MemFree:")))
                    {
                        var parts = line.Split(new[] { ' ', ':' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2 && double.TryParse(parts[1], out double kb))
                        {
                            ramAvailableMb = Math.Round(kb / 1024.0, 1);
                        }
                    }
                }

                double ramUsedMb = Math.Max(0, Math.Round(ramTotalMb - ramAvailableMb, 1));
                return (cpuPercent, ramUsedMb, ramTotalMb);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting router stats: {ex.Message}");
                return (0, 0, 0);
            }
        }
    }
}

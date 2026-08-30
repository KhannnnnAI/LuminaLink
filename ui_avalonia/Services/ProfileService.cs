using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;

namespace ui_avalonia.Services
{
    public class ProfileService
    {
        // === Singleton ===
        public static ProfileService Instance { get; } = new ProfileService();

        // === Event: phát khi danh sách profile thay đổi ===
        public event Action? ProfilesChanged;

        private string GetProfilesFilePath()
        {
            // Tìm thư mục config chứa profiles.json ở các cấp thư mục cha
            string currentDir = AppDomain.CurrentDomain.BaseDirectory;
            while (!string.IsNullOrEmpty(currentDir))
            {
                string configDir = Path.Combine(currentDir, "config");
                string testPath = Path.Combine(configDir, "profiles.json");
                if (File.Exists(testPath)) return testPath;
                
                // Nếu chưa tồn tại file nhưng có thư mục config, trả về đường dẫn này luôn
                if (Directory.Exists(configDir))
                    return testPath;

                currentDir = Path.GetDirectoryName(currentDir) ?? string.Empty;
            }
            
            // Mặc định tạo thư mục config cục bộ
            string fallbackConfig = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");
            if (!Directory.Exists(fallbackConfig))
            {
                Directory.CreateDirectory(fallbackConfig);
            }
            return Path.Combine(fallbackConfig, "profiles.json");
        }

        public List<Models.IPProfile> LoadProfiles()
        {
            string filePath = GetProfilesFilePath();
            if (!File.Exists(filePath))
            {
                // Thử tìm ở thư mục cha của dự án Mang
                string parentDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..");
                string altPath = Path.Combine(parentDir, "config", "profiles.json");
                if (File.Exists(altPath))
                {
                    filePath = altPath;
                }
                else
                {
                    return new List<Models.IPProfile>();
                }
            }

            try
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Models.IPProfile>();

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<Models.IPProfile>>(json, options) ?? new List<Models.IPProfile>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error reading profiles: {ex.Message}");
                return new List<Models.IPProfile>();
            }
        }

        public bool SaveProfiles(List<Models.IPProfile> profiles)
        {
            try
            {
                string filePath = GetProfilesFilePath();
                string dir = Path.GetDirectoryName(filePath) ?? string.Empty;
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(profiles, options);
                File.WriteAllText(filePath, json);

                // Phát tín hiệu: danh sách profile đã thay đổi
                ProfilesChanged?.Invoke();

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving profiles: {ex.Message}");
                return false;
            }
        }

        public bool AddProfile(Models.IPProfile profile)
        {
            var list = LoadProfiles();
            // Loại bỏ profile cũ trùng tên nếu có
            list.RemoveAll(p => p.ProfileName.Equals(profile.ProfileName, StringComparison.OrdinalIgnoreCase));
            list.Add(profile);
            return SaveProfiles(list);
        }

        public bool DeleteProfile(string profileName)
        {
            var list = LoadProfiles();
            int removed = list.RemoveAll(p => p.ProfileName.Equals(profileName, StringComparison.OrdinalIgnoreCase));
            if (removed > 0)
            {
                return SaveProfiles(list);
            }
            return false;
        }

        // ========== Export/Import JSON (không mã hóa - tương thích ngược) ==========

        public bool ExportProfiles(string targetPath, List<Models.IPProfile> profiles)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(profiles, options);
                File.WriteAllText(targetPath, json);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error exporting profiles: {ex.Message}");
                return false;
            }
        }

        public (int added, int skipped) ImportProfiles(string sourcePath)
        {
            if (!File.Exists(sourcePath)) return (0, 0);

            try
            {
                string json = File.ReadAllText(sourcePath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var imported = JsonSerializer.Deserialize<List<Models.IPProfile>>(json, options);
                if (imported == null) return (0, 0);

                var current = LoadProfiles();
                int addedCount = 0;
                int skippedCount = 0;

                foreach (var item in imported)
                {
                    if (current.Any(p => p.ProfileName.Equals(item.ProfileName, StringComparison.OrdinalIgnoreCase)))
                    {
                        skippedCount++;
                    }
                    else
                    {
                        current.Add(item);
                        addedCount++;
                    }
                }

                if (addedCount > 0)
                {
                    SaveProfiles(current);
                }

                return (addedCount, skippedCount);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error importing profiles: {ex.Message}");
                return (0, 0);
            }
        }

        // ========== Export/Import .auralink (AES-256 Encrypted) ==========

        /// <summary>
        /// Xuất danh sách profile ra file .auralink được mã hóa AES-256 với mật khẩu.
        /// </summary>
        public bool ExportEncrypted(string targetPath, List<Models.IPProfile> profiles, string password)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(profiles, options);
                byte[] plainBytes = Encoding.UTF8.GetBytes(json);

                byte[] salt = RandomNumberGenerator.GetBytes(16);
                using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
                byte[] key = deriveBytes.GetBytes(32); // AES-256
                byte[] iv = deriveBytes.GetBytes(16);

                using var aes = Aes.Create();
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using var encryptor = aes.CreateEncryptor();
                byte[] encrypted = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                // File format: [MAGIC 8 bytes][SALT 16 bytes][ENCRYPTED DATA]
                using var fs = File.Create(targetPath);
                byte[] magic = Encoding.ASCII.GetBytes("AURALINK");
                fs.Write(magic, 0, magic.Length);
                fs.Write(salt, 0, salt.Length);
                fs.Write(encrypted, 0, encrypted.Length);

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error exporting encrypted: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Nhập danh sách profile từ file .auralink được mã hóa AES-256 với mật khẩu.
        /// Trả về (added, skipped). Trả về (-1, 0) nếu mật khẩu sai hoặc file lỗi.
        /// </summary>
        public (int added, int skipped) ImportEncrypted(string sourcePath, string password)
        {
            if (!File.Exists(sourcePath)) return (-1, 0);

            try
            {
                byte[] fileBytes = File.ReadAllBytes(sourcePath);

                // Kiểm tra magic header
                if (fileBytes.Length < 24)
                    return (-1, 0);

                string magic = Encoding.ASCII.GetString(fileBytes, 0, 8);
                if (magic != "AURALINK")
                    return (-1, 0);

                byte[] salt = new byte[16];
                Array.Copy(fileBytes, 8, salt, 0, 16);

                byte[] encrypted = new byte[fileBytes.Length - 24];
                Array.Copy(fileBytes, 24, encrypted, 0, encrypted.Length);

                using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
                byte[] key = deriveBytes.GetBytes(32);
                byte[] iv = deriveBytes.GetBytes(16);

                using var aes = Aes.Create();
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using var decryptor = aes.CreateDecryptor();
                byte[] decrypted = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);

                string json = Encoding.UTF8.GetString(decrypted);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var imported = JsonSerializer.Deserialize<List<Models.IPProfile>>(json, options);
                if (imported == null) return (-1, 0);

                var current = LoadProfiles();
                int addedCount = 0;
                int skippedCount = 0;

                foreach (var item in imported)
                {
                    if (current.Any(p => p.ProfileName.Equals(item.ProfileName, StringComparison.OrdinalIgnoreCase)))
                    {
                        skippedCount++;
                    }
                    else
                    {
                        current.Add(item);
                        addedCount++;
                    }
                }

                if (addedCount > 0)
                {
                    SaveProfiles(current);
                }

                return (addedCount, skippedCount);
            }
            catch (CryptographicException)
            {
                // Mật khẩu sai
                return (-1, 0);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error importing encrypted: {ex.Message}");
                return (-1, 0);
            }
        }
    }
}

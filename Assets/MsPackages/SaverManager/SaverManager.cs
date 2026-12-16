using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 세이브 파일 저장·로드 관리. 파일은 SaveData 폴더에 "{FileName}.txt"로 저장되며,
/// 저장은 임시 파일에 쓴 뒤 교체하고(교체 전 파일은 ".bak"로 보관), 암호화 키는 기기와 무관한 고정 시드를 쓴다.
/// 기기 종속 키로 저장된 옛 형식 세이브는 읽을 때 새 형식으로 변환한다
/// </summary>
public static class SaverManager
{
    /// <summary>
    /// 세이브 관리 대상 해쉬 셋
    /// </summary>
    private static readonly HashSet<Saver> _saveTargets = new HashSet<Saver>();

    private static string _savePath;

    /// <summary>
    /// 새 형식(V2) 세이브 파일의 첫머리 표식. Base64에는 ':'가 없어 옛 형식과 구분된다
    /// </summary>
    private const string PREFIX_V2 = "MS2:";

    /// <summary>
    /// 새 형식 암호화 키를 만드는 고정 시드. 기기와 무관하므로 기기 교체나 백업 복원 후에도 읽을 수 있다.
    /// 값을 바꾸면 이미 저장된 새 형식 세이브를 읽을 수 없다
    /// </summary>
    private const string SEED_V2 = "MsUtilPackages.SaverManager.V2";

    /// <summary>
    /// 저장 도중 쓰는 임시 파일 확장자 (완성되면 본 파일과 교체)
    /// </summary>
    private const string EXT_TEMP = ".tmp";

    /// <summary>
    /// 교체 직전의 본 파일을 보관하는 백업 파일 확장자
    /// </summary>
    private const string EXT_BACKUP = ".bak";

    /// <summary>
    /// 저장을 한 번에 하나씩 처리하는 게이트. 같은 임시·백업 파일을 동시에 쓰지 않도록 한다
    /// </summary>
    private static readonly SemaphoreSlim _saveGate = new SemaphoreSlim(1, 1);

    /// <summary>
    /// 세이브 파일 저장 경로
    /// </summary>
    public static string GetFullPath(string fileName)
    {
        if (string.IsNullOrEmpty(_savePath))
        {
            _savePath = Path.Combine(Application.persistentDataPath, "SaveData");

            if (Directory.Exists(_savePath) == false)
            {
                Directory.CreateDirectory(_savePath);
            }
        }

        return Path.Combine(_savePath, $"{fileName}.txt");
    }

    #region 암호화 & 복호화

    private static string _secureKey = string.Empty;

    /// <summary>
    /// 옛 형식(기기 종속) 세이브를 읽기 위한 보안 키. 기기 ID 앞 16자이며 새 저장에는 쓰지 않는다
    /// </summary>
    private static string SecureKey
    {
        get
        {
            if (string.IsNullOrEmpty(_secureKey))
            {
                string rawKey = $"{SystemInfo.deviceUniqueIdentifier}AppleBanana_Salt_77";

                if (rawKey.Length > 16)
                {
                    _secureKey = rawKey.Substring(0, 16);
                }
                else
                {
                    _secureKey = rawKey.PadRight(16, '0');
                }
            }

            return _secureKey;
        }
    }

    private static byte[] _keyV2;

    /// <summary>
    /// 새 형식 암복호화 키(32바이트). 고정 시드의 SHA-256이며 기기와 무관하다
    /// </summary>
    private static byte[] KeyV2
    {
        get
        {
            if (_keyV2 == null)
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    _keyV2 = sha256.ComputeHash(Encoding.UTF8.GetBytes(SEED_V2));
                }
            }

            return _keyV2;
        }
    }

    /// <summary>
    /// 새 형식(V2)으로 암호화. 저장마다 무작위 IV를 만들어 암호문 앞에 붙인다
    /// </summary>
    /// <returns>"MS2:" + Base64(IV 16바이트 + 암호문)</returns>
    private static string EncryptV2(string textToEncrypt)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = KeyV2;
            aes.GenerateIV();

            byte[] iv = aes.IV;
            byte[] plainText = Encoding.UTF8.GetBytes(textToEncrypt);
            byte[] cipherText;

            using (ICryptoTransform transform = aes.CreateEncryptor())
            {
                cipherText = transform.TransformFinalBlock(plainText, 0, plainText.Length);
            }

            byte[] packed = new byte[iv.Length + cipherText.Length];
            Buffer.BlockCopy(iv, 0, packed, 0, iv.Length);
            Buffer.BlockCopy(cipherText, 0, packed, iv.Length, cipherText.Length);

            return PREFIX_V2 + Convert.ToBase64String(packed);
        }
    }

    /// <summary>
    /// 새 형식(V2) 복호화
    /// </summary>
    /// <param name="textToDecrypt">"MS2:"로 시작하는 파일 내용</param>
    /// <exception cref="CryptographicException">내용이 잘렸거나 손상되어 복호화할 수 없을 때</exception>
    private static string DecryptV2(string textToDecrypt)
    {
        // AES 블록 크기와 같은 IV 길이
        const int ivLength = 16;

        byte[] packed = Convert.FromBase64String(textToDecrypt.Substring(PREFIX_V2.Length));

        if (packed.Length <= ivLength)
        {
            throw new CryptographicException("세이브 데이터가 너무 짧습니다.");
        }

        using (Aes aes = Aes.Create())
        {
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = KeyV2;

            byte[] iv = new byte[ivLength];
            Buffer.BlockCopy(packed, 0, iv, 0, ivLength);
            aes.IV = iv;

            using (ICryptoTransform transform = aes.CreateDecryptor())
            {
                byte[] plainText = transform.TransformFinalBlock(packed, ivLength, packed.Length - ivLength);
                return Encoding.UTF8.GetString(plainText);
            }
        }
    }

    /// <summary>
    /// 옛 형식(기기 종속 키, 키와 IV 동일) 복호화. 이미 저장된 세이브를 읽기 위해서만 남겨 둔다
    /// </summary>
    private static string DecryptLegacy(string textToDecrypt)
    {
        using (RijndaelManaged rijndaelCipher = new RijndaelManaged())
        {
            rijndaelCipher.Mode = CipherMode.CBC;
            rijndaelCipher.Padding = PaddingMode.PKCS7;
            rijndaelCipher.KeySize = 128;
            rijndaelCipher.BlockSize = 128;

            byte[] encryptedData = Convert.FromBase64String(textToDecrypt);
            byte[] pwdBytes = Encoding.UTF8.GetBytes(SecureKey);
            byte[] keyBytes = new byte[16];
            int len = pwdBytes.Length;
            if (len > keyBytes.Length) len = keyBytes.Length;

            Array.Copy(pwdBytes, keyBytes, len);
            rijndaelCipher.Key = keyBytes;
            rijndaelCipher.IV = keyBytes;

            byte[] plainText = rijndaelCipher.CreateDecryptor().TransformFinalBlock(encryptedData, 0, encryptedData.Length);
            return Encoding.UTF8.GetString(plainText);
        }
    }

    #endregion

    #region 파일 읽기·쓰기

    /// <summary>
    /// 에디터와 개발 빌드에서만 남기는 디버그 로그. 릴리스 빌드에서는 호출 자체가 제거되어 세이브 내용이 로그로 새지 않는다
    /// </summary>
    [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    private static void LogDebug(string tag, string message)
    {
        Debug.Log($"[{tag}] {message}");
    }

    /// <summary>
    /// 세이브 파일 하나를 읽어 복호화한다. 파일이 없거나 복호화에 실패하면 false
    /// </summary>
    /// <param name="path">읽을 파일 경로</param>
    /// <param name="json">복호화된 JSON</param>
    /// <param name="isLegacy">옛 형식(기기 종속 키)으로 읽었는지</param>
    private static bool TryReadFile(string path, out string json, out bool isLegacy)
    {
        json = null;
        isLegacy = false;

        if (File.Exists(path) == false)
            return false;

        try
        {
            string fileText = File.ReadAllText(path);

            if (fileText.StartsWith(PREFIX_V2, StringComparison.Ordinal))
            {
                json = DecryptV2(fileText);
            }
            else
            {
                json = DecryptLegacy(fileText);
                isLegacy = true;
            }

            return true;
        }
        catch (Exception ex)
        {
            // 세이브 내용은 로그에 남기지 않는다
            Debug.LogError($"[SaverManager] {Path.GetFileName(path)} 읽기 중 오류: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 본 파일을 읽고, 읽지 못하면 백업 파일에서 복구한다. 옛 형식으로 읽었다면 새 형식으로 바꿔 저장한다
    /// </summary>
    /// <param name="fullPath">본 파일 경로</param>
    /// <param name="json">복호화된 JSON</param>
    /// <returns>본 파일이 없거나 본 파일과 백업 모두 읽지 못하면 false (파일은 건드리지 않는다)</returns>
    private static bool TryReadJson(string fullPath, out string json)
    {
        json = null;

        // 본 파일이 없으면 저장된 세이브가 없는 것으로 본다 (HasSaved와 같은 기준)
        if (File.Exists(fullPath) == false)
            return false;

        if (TryReadFile(fullPath, out json, out bool isLegacy))
        {
            if (isLegacy)
            {
                MigrateToV2(fullPath, json);
            }

            return true;
        }

        if (TryReadFile(fullPath + EXT_BACKUP, out json, out _))
        {
            Debug.LogWarning($"[SaverManager] {Path.GetFileName(fullPath)}을(를) 읽지 못해 백업 파일에서 복구했습니다.");
            return true;
        }

        return false;
    }

    /// <summary>
    /// 옛 형식 세이브를 새 형식으로 바꿔 저장한다. 원본은 백업 파일로 남는다.
    /// 저장이 진행 중이면 그 저장이 새 형식으로 덮어쓰므로 건너뛰고, 실패해도 이미 읽은 데이터는 그대로 사용한다
    /// </summary>
    private static void MigrateToV2(string fullPath, string json)
    {
        if (_saveGate.CurrentCount == 0)
            return;

        try
        {
            WriteFile(fullPath, EncryptV2(json));
            LogDebug("MIGRATE", Path.GetFileName(fullPath));
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SaverManager] {Path.GetFileName(fullPath)} 새 형식 변환 중 오류: {ex.Message}");
        }
    }

    /// <summary>
    /// 임시 파일에 먼저 쓴 뒤 본 파일과 교체한다. 쓰는 도중 종료되어도 본 파일은 이전 내용을 유지하며,
    /// 교체 직전의 본 파일은 백업 파일로 남는다
    /// </summary>
    /// <param name="fullPath">본 파일 경로</param>
    /// <param name="content">암호화된 파일 내용</param>
    private static void WriteFile(string fullPath, string content)
    {
        string tempPath = fullPath + EXT_TEMP;
        string backupPath = fullPath + EXT_BACKUP;

        File.WriteAllText(tempPath, content);

        if (File.Exists(fullPath) == false)
        {
            File.Move(tempPath, fullPath);
            return;
        }

        try
        {
            File.Replace(tempPath, fullPath, backupPath);
        }
        catch (Exception ex)
        {
            // 원자적 교체를 지원하지 않는 환경: 백업을 복사한 뒤 덮어쓴다 (원자성은 약해진다)
            Debug.LogWarning($"[SaverManager] 원자적 교체에 실패해 덮어쓰기로 대체합니다: {ex.Message}");

            File.Copy(fullPath, backupPath, true);
            File.Copy(tempPath, fullPath, true);
            File.Delete(tempPath);
        }
    }

    /// <summary>
    /// 본 파일과 백업·임시 파일을 모두 삭제한다. 백업이 남으면 삭제한 세이브가 복구되어 버리므로 함께 지운다
    /// </summary>
    private static void DeleteFiles(string fullPath)
    {
        File.Delete(fullPath);
        File.Delete(fullPath + EXT_BACKUP);
        File.Delete(fullPath + EXT_TEMP);
    }

    #endregion

    /// <summary>
    /// 세이브 관리 대상으로 등록
    /// </summary>
    public static void Register(Saver saver)
    {
        if (saver == null)
            return;

        if (_saveTargets.Contains(saver) == false)
        {
            _saveTargets.Add(saver);
        }
    }

    /// <summary>
    /// 세이브 관리 대상에서 해제
    /// </summary>
    public static void Unregister(Saver saver)
    {
        if (saver == null)
            return;

        if (_saveTargets.Contains(saver))
        {
            _saveTargets.Remove(saver);
        }
    }

    /// <summary>
    /// 비동기 저장. 직렬화와 암호화는 호출 시점의 데이터로 즉시 하고, 파일 쓰기는 백그라운드에서 한 번에 하나씩 처리한다
    /// </summary>
    public static async Task SaveAsync(Saver saver)
    {
        if (saver == null)
            return;

        string fileName = saver.FileName;
        string fullPath = GetFullPath(fileName);
        string json = JsonUtility.ToJson(saver, true);
        LogDebug("SAVE", json);
        string content = EncryptV2(json);

        await _saveGate.WaitAsync();

        try
        {
            await Task.Run(() =>
            {
                try
                {
                    WriteFile(fullPath, content);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[SaverManager] {fileName} 저장 중 오류: {ex.Message}");
                }
            });
        }
        finally
        {
            _saveGate.Release();
        }
    }

    /// <summary>
    /// 세이브 관리 대상 모두 저장. 완료를 기다려야 하면 SaveAllAsync를 사용한다
    /// </summary>
    public static async void SaveAll()
    {
        await SaveAllAsync();
    }

    /// <summary>
    /// 세이브 관리 대상 모두 저장하고 완료까지 기다린다.
    /// 저장하는 동안 Register·Unregister가 호출되어도 예외가 나지 않도록 대상 목록을 복사해 순회한다
    /// </summary>
    public static async Task SaveAllAsync()
    {
        Saver[] targets = new Saver[_saveTargets.Count];
        _saveTargets.CopyTo(targets);

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
            {
                await SaveAsync(targets[i]);
            }
        }
    }

    /// <summary>
    /// 저장 여부 확인
    /// </summary>
    public static bool HasSaved(Saver saver)
    {
        if (saver == null)
            return false;

        string fullPath = GetFullPath(saver.FileName);

        return File.Exists(fullPath);
    }

    /// <summary>
    /// 저장 여부 확인
    /// </summary>
    public static bool HasSaved(string fileName)
    {
        string fullPath = GetFullPath(fileName);

        return File.Exists(fullPath);
    }

    /// <summary>
    /// 가능하다면 로딩 후 덮어쓰기. 본 파일을 읽지 못하면 백업 파일에서 복구하고,
    /// 옛 형식(기기 종속 키) 세이브는 읽으면서 새 형식으로 변환한다
    /// </summary>
    /// <returns>성공 여부 반환</returns>
    public static bool TryLoadAndUpdate(Saver saver)
    {
        if (saver == null)
            return false;

        string fullPath = GetFullPath(saver.FileName);

        if (TryReadJson(fullPath, out string json))
        {
            try
            {
                LogDebug("LOAD", json);

                JsonUtility.FromJsonOverwrite(json, saver);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaverManager] {saver.FileName} 로드 중 오류: {ex.Message}");
            }
        }

        return false;
    }

    /// <summary>
    /// 파일을 읽어 새로운 데이터 객체를 생성하여 반환. 백업 복구와 옛 형식 변환은 TryLoadAndUpdate와 같다
    /// </summary>
    public static bool TryLoad<T>(string fileName, out T loaded) where T : Saver
    {
        string fullPath = GetFullPath(fileName);

        if (TryReadJson(fullPath, out string json) == false)
        {
            loaded = null;
            return false;
        }

        try
        {
            LogDebug("LOAD", json);

            loaded = JsonUtility.FromJson<T>(json);
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SaverManager] {fileName} 제네릭 로드 중 오류: {ex.Message}");

            loaded = null;
            return false;
        }
    }

    /// <summary>
    /// 저장된 파일 삭제. 백업·임시 파일도 함께 삭제한다
    /// </summary>
    public static void DeleteFile(Saver saver)
    {
        if (saver == null)
            return;

        DeleteFiles(GetFullPath(saver.FileName));
    }

    /// <summary>
    /// 저장된 파일 삭제. 백업·임시 파일도 함께 삭제한다
    /// </summary>
    public static void DeleteFile(string fileName)
    {
        DeleteFiles(GetFullPath(fileName));
    }
}
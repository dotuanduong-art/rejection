using System;
using System.IO;
using UnityEngine;

namespace Rejection.Core
{
    /// Đọc/ghi SaveData dạng JSON. Ghi ra file tạm rồi thay file thật, nên tắt máy giữa chừng không làm hỏng save cũ.
    public static class SaveSystem
    {
        public static void Write(string path, SaveData save)
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            var tmp = path + ".tmp";
            File.WriteAllText(tmp, JsonUtility.ToJson(save, true));
            if (File.Exists(path)) File.Replace(tmp, path, null);
            else File.Move(tmp, path);
        }

        /// Không có save, save hỏng, hoặc khác version thì trả null (file cũ vẫn để nguyên, không xóa).
        public static SaveData Read(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                var s = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                // v1 → v2 chỉ thêm list fragments (JsonUtility để rỗng): nâng số là xong. Save mới hơn bản game thì bỏ.
                if (s == null || s.version > SaveData.CurrentVersion || s.version < 1) return null;
                s.version = SaveData.CurrentVersion;
                MigrateFlags(s);
                return s;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Rejection] Save hỏng, bỏ qua: " + e.Message);
                return null;
            }
        }

        /// Bản 27/11 đổi tên Lok → Lộc: flag cũ "ch1.lok_*", "ch1.door_lok_open", "ch1.asked_lok" đổi sang "loc".
        public static void MigrateFlags(SaveData s)
        {
            for (int i = 0; i < s.flags.Count; i++)
                if (s.flags[i].StartsWith("ch1."))   // chỉ flag chương 1; id lá "mem_lok_*" giữ nguyên
                    s.flags[i] = s.flags[i].Replace("ch1.lok_", "ch1.loc_").Replace("_lok_", "_loc_").Replace("ch1.asked_lok", "ch1.asked_loc");
        }
    }
}

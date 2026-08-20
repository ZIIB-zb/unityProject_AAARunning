using UnityEngine;

namespace VoicePaveRunner
{
    public static class SaveSystem
    {
        private const string KEY_UNLOCKED_LEGACY = "UnlockedLevel";
        private const string KEY_UNLOCKED_PREFIX = "Unlocked_";

        private static bool migrated;

        private static void Migrate()
        {
            if (migrated) return;
            migrated = true;

            if (PlayerPrefs.HasKey(KEY_UNLOCKED_LEGACY))
            {
                int maxUnlocked = PlayerPrefs.GetInt(KEY_UNLOCKED_LEGACY, 1);
                for (int i = 1; i <= maxUnlocked; i++)
                {
                    PlayerPrefs.SetInt(KEY_UNLOCKED_PREFIX + i, 1);
                }
                PlayerPrefs.DeleteKey(KEY_UNLOCKED_LEGACY);
                PlayerPrefs.Save();
            }
        }

        private static string UnlockedKey(int level) => KEY_UNLOCKED_PREFIX + level;

        public static bool IsLevelUnlocked(int level)
        {
            Migrate();
            if (level <= 1) return true;
            return PlayerPrefs.GetInt(UnlockedKey(level), 0) == 1;
        }

        public static int GetUnlockedLevel()
        {
            Migrate();
            int highest = 1;
            for (int i = 2; i <= 100; i++)
            {
                if (PlayerPrefs.GetInt(UnlockedKey(i), 0) == 1)
                    highest = i;
            }
            return highest;
        }

        public static void UnlockLevel(int level)
        {
            Migrate();
            if (level <= 1) return;
            PlayerPrefs.SetInt(UnlockedKey(level), 1);
            PlayerPrefs.Save();
        }

        public static int GetStars(int level)
        {
            return PlayerPrefs.GetInt($"Stars_{level}", 0);
        }

        public static void SetStars(int level, int stars)
        {
            int current = GetStars(level);
            if (stars > current)
                PlayerPrefs.SetInt($"Stars_{level}", stars);
        }

        public static void ClearAll()
        {
            PlayerPrefs.DeleteAll();
            migrated = false;
        }
    }
}

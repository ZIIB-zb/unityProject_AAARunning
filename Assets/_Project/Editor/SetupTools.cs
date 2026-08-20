using UnityEngine;
using UnityEditor;
using VoicePaveRunner;
using System.IO;

namespace VoicePaveRunner.Editor
{
    public class SetupTools : EditorWindow
    {
        [MenuItem("Voice Pave Runner/Setup Assets")]
        static void SetupAssets()
        {
            string resFolder = "Assets/_Project/Resources";
            if (!AssetDatabase.IsValidFolder(resFolder))
                AssetDatabase.CreateFolder("Assets/_Project", "Resources");

            string assetsPath = resFolder + "/GameAssets.asset";
            var assets = AssetDatabase.LoadAssetAtPath<GameAssets>(assetsPath);
            if (assets == null)
            {
                assets = ScriptableObject.CreateInstance<GameAssets>();
                AssetDatabase.CreateAsset(assets, assetsPath);
            }

            // Player
            assets.playerRun1 = LoadSprite("Assets/Images/run1.png");
            assets.playerRun2 = LoadSprite("Assets/Images/run2.png");
            assets.playerRun3 = LoadSprite("Assets/Images/run3.png");

            // World
            assets.roadNormal = LoadSprite("Assets/Images/floor_png.png");
            assets.roadContinuous = LoadSprite("Assets/Images/floor_png.png");
            assets.wall = LoadSprite("Assets/Images/wall_png.png");
            assets.spring = LoadSprite("Assets/Images/jump_png.png");
            assets.balloon = LoadSprite("Assets/Images/bomb.png");
            assets.obstacle = LoadSprite("Assets/Images/iron_ball.png");
            assets.micIcon = LoadSprite("Assets/Images/gear.png");
            assets.arrowDown = LoadSprite("Assets/Images/arrow_down.png");

            // Audio
            assets.bgm = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/music.wav");
            assets.sfxPop = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/se_1.wav");
            assets.sfxSpring = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/se_2.wav");
            assets.sfxClick = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/se_3.wav");
            assets.sfxFail = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/se_4.wav");
            assets.sfxWin = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/se_5.wav");

            EditorUtility.SetDirty(assets);
            AssetDatabase.SaveAssets();
            Debug.Log("[SetupTools] GameAssets assigned.");
        }

        static Sprite LoadSprite(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}

using System.IO;
using UnityEditor;
using UnityEngine;

namespace Jimothy.Setup
{
    public static class ProjectSetup
    {
        [MenuItem("Tools/Setup/Create Folders", false, int.MinValue)]
        public static void CreateFolders()
        {
            Folders.Create("_Project", "Animations", "Code", "Input", "Ignore", "Imports",
                "Art", "Prefabs");
            AssetDatabase.Refresh();

            Folders.Move("_Project", "Scenes");
            Folders.Move("_Project", "Settings");
            Folders.Delete("TutorialInfo");
            AssetDatabase.Refresh();

            AssetDatabase.MoveAsset("Assets/InputSystem_Actions.inputactions",
                "Assets/_Project/Input/InputActions.inputactions");
            AssetDatabase.DeleteAsset("Assets/Readme.asset");
            AssetDatabase.Refresh();
        }

        [MenuItem("Tools/Setup/Import vAssets", false, -995)]
        public static void ImportVAssets()
        {
            // vRuler: https://assetstore.unity.com/packages/tools/utilities/vruler-249760
            Assets.ImportAsset("vRuler.unitypackage",
                "kubacho lab/Editor ExtensionsUtilities");

            // vFolders 2: https://assetstore.unity.com/packages/tools/utilities/vfolders-2-255470
            Assets.ImportAsset("vFolders 2.unitypackage",
                "kubacho lab/Editor ExtensionsUtilities");

            // vFavorites 2: https://assetstore.unity.com/packages/tools/utilities/vfavorites-2-263643
            Assets.ImportAsset("vFavorites 2.unitypackage",
                "kubacho lab/Editor ExtensionsUtilities");

            // vInspector 2: https://assetstore.unity.com/packages/tools/utilities/vinspector-2-252297
            Assets.ImportAsset("vInspector 2.unitypackage",
                "kubacho lab/Editor ExtensionsUtilities");

            // vHierarchy 2: https://assetstore.unity.com/packages/tools/utilities/vhierarchy-2-253397
            Assets.ImportAsset("vHierarchy 2.unitypackage",
                "kubacho lab/Editor ExtensionsUtilities");

            // vTabs 2: https://assetstore.unity.com/packages/tools/utilities/vtabs-2-429110
            Assets.ImportAsset("vTabs 2.unitypackage",
                "kubacho lab/Editor ExtensionsUtilities");
        }

        [MenuItem("Tools/Setup/Import Essential Assets", false, -996)]
        public static void ImportEssentialAssets()
        {
            // Editor Console Pro: https://assetstore.unity.com/packages/tools/utilities/editor-console-pro-11889
            Assets.ImportAsset("Editor Console Pro.unitypackage",
                "FlyingWorm/Editor ExtensionsSystem");

            // Selection History: https://assetstore.unity.com/packages/tools/utilities/selection-history-184204
            Assets.ImportAsset("Selection History.unitypackage",
                "Staggart Creations/Editor ExtensionsUtilities");

            // Better Transform: https://assetstore.unity.com/packages/tools/utilities/better-transform-size-notes-global-local-workspace-parent-child--321300
            Assets.ImportAsset(
                "Better Transform - Size Notes Global-Local Workspace ParentChild Inspector.unitypackage",
                "Tiny Giant Studio/Editor ExtensionsUtilities");

            // Better Mesh: https://assetstore.unity.com/packages/tools/utilities/better-mesh-mesh-preview-full-insight-at-a-glance-321364
            Assets.ImportAsset("Better Mesh - Mesh Preview Full-insight at a glance.unitypackage",
                "Tiny Giant Studio/Editor ExtensionsUtilities");

            // Wingman: https://assetstore.unity.com/packages/tools/utilities/wingman-your-inspector-s-best-friend-303181
            Assets.ImportAsset("Wingman - Your Inspectors Best Friend.unitypackage",
                "Kyle Rhoads/Editor ExtensionsUtilities");

            // Scene View Bookmark Tool: https://assetstore.unity.com/packages/tools/utilities/scene-view-bookmark-tool-244521
            Assets.ImportAsset("Scene View Bookmark Tool.unitypackage",
                "Warped Imagination/Editor ExtensionsUtilities");

            // Scene Selection Tool: https://assetstore.unity.com/packages/tools/utilities/scene-selection-tool-244501
            Assets.ImportAsset("Scene Selection Tool.unitypackage",
                "Warped Imagination/Editor ExtensionsUtilities");

            // Ultimate Preview 2 - Pro Edition
            Assets.ImportAsset("Ultimate Preview 2 Pro Edition.unitypackage",
                "Voxel Labs/Editor ExtensionsUtilities");

            // Ultimate Preview 2 - Animator Add-on: https://assetstore.unity.com/packages/tools/utilities/ultimate-preview-2-animator-add-on-365886
            Assets.ImportAsset("Ultimate Preview 2 Animator Add-on.unitypackage",
                "Voxel Labs/Editor ExtensionsUtilities");

            // Ultimate Thumbnails: https://assetstore.unity.com/packages/tools/utilities/ultimate-thumbnails-instant-asset-previews-340970
            Assets.ImportAsset("Ultimate Thumbnails Instant Asset Previews.unitypackage",
                "Voxel Labs/Editor ExtensionsUtilities");
        }

        [MenuItem("Tools/Setup/Specific Assets/Import Advanced FPS Counter", false)]
        public static void ImportAdvancedFPSCounter()
        {
            // Advanced FPS Counter: https://assetstore.unity.com/packages/tools/utilities/advanced-fps-counter-14656#reviews
            Assets.ImportAsset("Advanced FPS Counter.unitypackage",
                "Code Stage/Editor ExtensionsUtilities");
        }

        [MenuItem("Tools/Setup/Specific Assets/Import Audio Preview Tool", false)]
        public static void ImportAudioPreviewTool()
        {
            // Audio Preview Tool: https://assetstore.unity.com/packages/tools/audio/audio-preview-tool-244446
            Assets.ImportAsset("Audio Preview Tool.unitypackage",
                "Warped Imagination/Editor ExtensionsAudio");
        }

        [MenuItem("Tools/Setup/Specific Assets/Grabbit 2", false)]
        public static void ImportGrabbit2()
        {
            // Grabbit 2: https://assetstore.unity.com/packages/tools/level-design/grabbit-2-physics-placement-collider-generation-386736
            Assets.ImportAsset("Grabbit 2 - Physics Placement Collider Generation.unitypackage",
                "Jungle/Editor ExtensionsDesign");
        }

        [MenuItem("Tools/Setup/Install Essential Packages", false, -994)]
        public static void InstallEssentialPackages()
        {
            Packages.InstallPackages(new[]
            {
                "com.unity.cinemachine", // Cinemachine
                "git+https://github.com/itsJimothy/Unity-Utilities.git", // Jimothy's Unity Utilities
                "git+https://github.com/starikcetin/Eflatun.SceneReference.git#upm", // Eflatun Scene Reference
            });
        }

        [MenuItem("Tools/Setup/Remove Junk Packages", false, -993)]
        public static void RemoveJunkPackages()
        {
            Packages.RemovePackages(new[]
            {
                "com.unity.collab-proxy", // Unity's Version Control - Bloated, use git instead
                "com.unity.visualscripting", // Visual Scripting
                "com.unity.ide.visualstudio", // Visual Studio Editor - This is a Rider household
                "com.unity.timeline", // Timeline
            });
        }

        [MenuItem("Tools/Setup/Fetch .gitignore", false, -999)]
        public static async void FetchGitignore()
        {
            const string url =
                "https://gist.githubusercontent.com/jimothy-io/06b39890e0b9e9676fcb8f6265424fa9/raw/.gitignore";

            var content = await Imports.FetchGist(url);

            await File.WriteAllTextAsync(".gitignore", content);

            Debug.Log("Fetched .gitignore.");
        }

        [MenuItem("Tools/Setup/Fetch LFS .gitattributes", false, -998)]
        public static async void FetchLFSGitattributes()
        {
            const string url =
                "https://gist.githubusercontent.com/jimothy-io/270a377f000448979d38b697116faf34/raw/.gitattributes";

            var content = await Imports.FetchGist(url);

            await File.WriteAllTextAsync(".gitattributes", content);

            Debug.Log("Fetched LFS .gitattributes.");
        }

        [MenuItem("Tools/Setup/Fetch non-LFS .gitattributes", false, -997)]
        public static async void FetchGitattributes()
        {
            const string url =
                "https://gist.githubusercontent.com/jimothy-io/d99b35271b24b03b0643e6dcd6867e90/raw/.gitattributes";

            var content = await Imports.FetchGist(url);

            await File.WriteAllTextAsync(".gitattributes", content);

            Debug.Log("Fetched non-LFS .gitattributes.");
        }
    }
}
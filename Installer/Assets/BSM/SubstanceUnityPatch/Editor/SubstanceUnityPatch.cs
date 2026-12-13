// Substance Unity Patch
// © Benoit Saint-Moulin - 2026
// Version du fichier : 1.0.2
// Fonction du fichier : Editor menu that applies or restores the Substance 3D for Unity fixes on the installed plugin.

using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace BSM.SubstanceUnityPatch
{
    public static class SubstanceUnityPatch
    {
        const string menu = "Tools/BSM/Substance Unity Patch/";
        const string backup_name = "SubstanceUnityPatchBackup";
        const string tag = "[Substance Unity Patch] ";

        // The user may have moved the plugin, so it is searched under Assets instead of assumed.
        static string find_root()
        {
            foreach (var d in Directory.GetDirectories(Application.dataPath, "Substance3DForUnity", SearchOption.AllDirectories))
            {
                if (Directory.Exists(Path.Combine(d, "Editor")) && Directory.Exists(Path.Combine(d, "Runtime")))
                    return d;
            }
            return null;
        }

        static string backup_root()
        {
            return Path.Combine(Directory.GetParent(Application.dataPath).FullName, backup_name);
        }

        static int count_of(string text, string part)
        {
            int n = 0;
            int i = 0;
            while ((i = text.IndexOf(part, i, System.StringComparison.Ordinal)) >= 0)
            {
                n++;
                i += part.Length;
            }
            return n;
        }

        // Unity's automatic API updater rewrites this obsolete call in the plugin as soon as the graphical editor opens the project, so both spellings must match.
        static string updated(string text)
        {
            return text.Replace("GraphicsSettings.renderPipelineAsset", "GraphicsSettings.defaultRenderPipeline");
        }

        // Every edit is checked before anything is written, so a different plugin version is never half patched.
        static int apply(bool quiet)
        {
            var root = find_root();
            if (root == null)
            {
                report(quiet, "Plugin not found", "The folder Substance3DForUnity was not found under Assets. Import the Adobe plugin first.", true);
                return 2;
            }
            var texts = new Dictionary<string, string>();
            var crlf = new Dictionary<string, bool>();
            var changed = new HashSet<string>();
            int applied = 0;
            int already = 0;
            foreach (var e in patch_data.edits)
            {
                var path = Path.Combine(root, e.file);
                if (!texts.ContainsKey(e.file))
                {
                    if (!File.Exists(path))
                    {
                        report(quiet, "Patch not applied", "File not found: " + e.file + ". This is probably another version of the plugin. Nothing was changed.", true);
                        return 3;
                    }
                    var raw = File.ReadAllText(path, new UTF8Encoding(false));
                    crlf[e.file] = raw.Contains("\r\n");
                    texts[e.file] = raw.Replace("\r\n", "\n");
                }
                var t = texts[e.file];
                var old_text = e.old_text;
                var new_text = e.new_text;
                if (t.Contains(new_text) || t.Contains(updated(new_text)))
                {
                    already++;
                    continue;
                }
                if (count_of(t, old_text) != 1)
                {
                    old_text = updated(old_text);
                    new_text = updated(new_text);
                }
                if (count_of(t, old_text) != 1)
                {
                    report(quiet, "Patch not applied", "Unexpected content in " + e.file + ". This is probably another version of the plugin. Nothing was changed.", true);
                    return 3;
                }
                var at = t.IndexOf(old_text, System.StringComparison.Ordinal);
                texts[e.file] = t.Substring(0, at) + new_text + t.Substring(at + old_text.Length);
                changed.Add(e.file);
                applied++;
            }
            if (applied == 0)
            {
                report(quiet, "Already patched", "All " + already + " fixes are already in the plugin.", false);
                credit();
                return 0;
            }
            foreach (var f in changed)
            {
                var path = Path.Combine(root, f);
                var copy = Path.Combine(backup_root(), f);
                if (!File.Exists(copy))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(copy));
                    File.Copy(path, copy);
                }
                var outtext = crlf[f] ? texts[f].Replace("\n", "\r\n") : texts[f];
                File.WriteAllText(path, outtext, new UTF8Encoding(false));
            }
            AssetDatabase.Refresh();
            report(quiet, "Patch applied", applied + " fixes applied in " + changed.Count + " files (" + already + " were already there). The originals are kept in the folder " + backup_name + " next to Assets.", false);
            credit();
            return 0;
        }

        // The console renders the a href tags as clickable links.
        static void credit()
        {
            Debug.Log(tag + "Patched by Benoît Saint-Moulin - <a href=\"https://www.bsm3d.com\">www.bsm3d.com</a> - <a href=\"https://github.com/bsm3d/Substance-Unity-Patch\">github.com/bsm3d/Substance-Unity-Patch</a>");
        }

        static int restore(bool quiet)
        {
            var root = find_root();
            var back = backup_root();
            if (root == null || !Directory.Exists(back))
            {
                report(quiet, "Nothing to restore", "No backup found.", false);
                return 0;
            }
            int n = 0;
            foreach (var f in Directory.GetFiles(back, "*", SearchOption.AllDirectories))
            {
                var rel = Path.GetRelativePath(back, f);
                File.Copy(f, Path.Combine(root, rel), true);
                n++;
            }
            Directory.Delete(back, true);
            AssetDatabase.Refresh();
            report(quiet, "Original restored", n + " files restored.", false);
            return 0;
        }

        static void report(bool quiet, string title, string text, bool error)
        {
            if (error)
                Debug.LogError(tag + title + ": " + text);
            else
                Debug.Log(tag + title + ": " + text);
            if (!quiet)
                EditorUtility.DisplayDialog(title, text, "OK");
        }

        [MenuItem(menu + "Apply patch")]
        static void apply_menu()
        {
            if (!EditorUtility.DisplayDialog("Substance Unity Patch",
                "Apply the fixes to the installed Adobe Substance 3D for Unity plugin?\n\nUnity version: " + Application.unityVersion + "\nThe originals are saved first.", "Apply", "Cancel"))
                return;
            apply(false);
        }

        [MenuItem(menu + "Restore original files")]
        static void restore_menu()
        {
            restore(false);
        }

        // Entry points for command line use: -executeMethod BSM.SubstanceUnityPatch.SubstanceUnityPatch.apply_batch
        public static void apply_batch()
        {
            EditorApplication.Exit(apply(true));
        }

        public static void restore_batch()
        {
            EditorApplication.Exit(restore(true));
        }
    }
}

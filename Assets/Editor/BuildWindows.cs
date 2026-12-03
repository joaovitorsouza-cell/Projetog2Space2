using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Entrada de build usada por linha de comando (batchmode).
// Uso:
//   Unity.exe -batchmode -quit -projectPath <projeto> -executeMethod BuildWindows.Build -buildTarget Win64
// A pasta de saida vem da variavel de ambiente SPACE_ESCAPE_BUILD_DIR.
public static class BuildWindows
{
    public static void Build()
    {
        EditorBuildSettingsScene[] configuradas = EditorBuildSettings.scenes;
        string[] cenas = new string[configuradas.Length];
        for (int i = 0; i < configuradas.Length; i++)
        {
            cenas[i] = configuradas[i].path;
        }

        if (cenas.Length == 0)
        {
            Debug.LogError("[BUILD] Nenhuma cena habilitada em EditorBuildSettings.");
            EditorApplication.Exit(1);
            return;
        }

        string destino = Environment.GetEnvironmentVariable("SPACE_ESCAPE_BUILD_DIR");
        if (string.IsNullOrEmpty(destino))
        {
            destino = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Build", "Windows"));
        }
        Directory.CreateDirectory(destino);

        string executavel = Path.Combine(destino, "SpaceEscape.exe");
        Debug.Log("[BUILD] destino=" + destino);
        Debug.Log("[BUILD] cenas=" + string.Join(", ", cenas));

        BuildPlayerOptions opcoes = new BuildPlayerOptions();
        opcoes.scenes = cenas;
        opcoes.locationPathName = executavel;
        opcoes.target = BuildTarget.StandaloneWindows64;
        opcoes.options = BuildOptions.None;

        BuildReport relatorio = BuildPipeline.BuildPlayer(opcoes);
        BuildSummary resumo = relatorio.summary;

        Debug.Log("[BUILD] resultado=" + resumo.result
            + " erros=" + resumo.totalErrors
            + " tamanhoMB=" + Math.Round(resumo.totalSize / 1048576.0, 1)
            + " tempo=" + resumo.totalTime);

        EditorApplication.Exit(resumo.result == BuildResult.Succeeded ? 0 : 1);
    }
}

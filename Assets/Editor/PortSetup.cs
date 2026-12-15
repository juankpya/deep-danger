using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Port web 2026. Menu "Port" del editor y metodos para la linea de comandos:
//   Unity.exe -batchmode -quit -projectPath <ruta> -executeMethod PortSetup.CompilarWeb -logFile build.log
public static class PortSetup
{
    static readonly string[] Escenas =
    {
        "Assets/_Scenes/Start Menu.unity",
        "Assets/_Scenes/Game.unity",
        "Assets/_Scenes/Instrucciones.unity",
        "Assets/_Scenes/Credits.unity",
        "Assets/_Scenes/Victoria.unity",
    };

    const string CarpetaBuild = "Builds/Web";

    [MenuItem("Port/1. Configurar escenas y opciones Web")]
    public static void Configurar()
    {
        var lista = new EditorBuildSettingsScene[Escenas.Length];
        for (int i = 0; i < Escenas.Length; i++)
            lista[i] = new EditorBuildSettingsScene(Escenas[i], true);
        EditorBuildSettings.scenes = lista;

        PlayerSettings.defaultWebScreenWidth = 960;
        PlayerSettings.defaultWebScreenHeight = 540;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        // Permite publicar en cualquier servidor aunque no envie la cabecera Content-Encoding.
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;

        AssetDatabase.SaveAssets();
        Debug.Log("[Port] Escenas y opciones Web configuradas.");
    }

    // Opcional: las escenas y prefabs de la jam estan en formato binario. Esto los reescribe
    // en texto (YAML) para poder ver cambios en git. Genera un commit muy grande.
    [MenuItem("Port/2. Guardar escenas y prefabs como texto")]
    public static void PasarATexto()
    {
        // Por reflexion: si la propiedad cambiara de nombre en esta version de Unity, el script sigue compilando.
        var modo = typeof(EditorSettings).GetProperty("serializationMode");
        if (modo == null) { Debug.LogError("[Port] No se encuentra EditorSettings.serializationMode; cambia Asset Serialization a Force Text en Project Settings > Editor."); return; }
        modo.SetValue(null, System.Enum.Parse(modo.PropertyType, "ForceText"));
        AssetDatabase.ForceReserializeAssets();
        Debug.Log("[Port] Recursos reescritos en texto.");
    }

    [MenuItem("Port/3. Compilar para navegador")]
    public static void CompilarWeb()
    {
        Configurar();
        var opciones = new BuildPlayerOptions
        {
            scenes = Escenas,
            locationPathName = CarpetaBuild,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };
        BuildReport informe = BuildPipeline.BuildPlayer(opciones);
        var resumen = informe.summary;
        Debug.Log("[Port] Resultado: " + resumen.result + ", " + (resumen.totalSize / (1024 * 1024)) + " MB, " +
                  resumen.totalErrors + " errores, " + resumen.totalWarnings + " avisos. Carpeta: " + CarpetaBuild);
        if (Application.isBatchMode)
            EditorApplication.Exit(resumen.result == BuildResult.Succeeded ? 0 : 1);
    }
}

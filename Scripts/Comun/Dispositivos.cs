/// <summary>
/// Ayuda para elegir dispositivo cuando hay varios: da preferencia a los físicos
/// frente a los virtuales (NVIDIA Broadcast, OBS Virtual Camera, VoiceMeeter...), que pueden
/// no dar señal si su aplicación no está abierta.
/// </summary>
public static class Dispositivos
{
    static readonly string[] Virtuales = { "broadcast", "virtual", "obs", "voicemeeter", "cable" };

    public static bool EsVirtual(string nombre)
    {
        string n = nombre.ToLowerInvariant();
        foreach (string v in Virtuales) if (n.Contains(v)) return true;
        return false;
    }

    /// <summary>Índice del primer dispositivo físico; si todos son virtuales, 0.</summary>
    public static int PrimeroFisico(string[] nombres)
    {
        for (int i = 0; i < nombres.Length; i++) if (!EsVirtual(nombres[i])) return i;
        return 0;
    }
}

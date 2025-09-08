namespace TtsYoutube.Core.Models
{
    /// <summary>
    /// Configuración de la aplicación
    /// </summary>
    public class AppConfig
    {
        // Configuración de YouTube
        public string YouTubeApiKey { get; set; } = string.Empty;
        public string LiveStreamUrl { get; set; } = string.Empty;
        public string LiveVideoId { get; set; } = string.Empty;
        public int ChatRefreshInterval { get; set; } = 5000; // milisegundos

        // Configuración de Text-to-Speech
        public int TtsRate { get; set; } = 0; // -10 a 10
        public int TtsVolume { get; set; } = 100; // 0 a 100
        public string TtsVoice { get; set; } = "Microsoft Sabina Desktop"; // Voz por defecto en español
        
        // Filtros de chat
        public bool FilterSpam { get; set; } = true;
        public bool OnlyReadSuperChat { get; set; } = false;
        public bool OnlyReadModerators { get; set; } = false;
        public int MinMessageLength { get; set; } = 3;
        public int MaxMessageLength { get; set; } = 200;
        
        // Configuración de la aplicación
        public bool AutoStartCapture { get; set; } = false;
        public bool ShowNotifications { get; set; } = true;
        public bool KeepAppOnTop { get; set; } = false;
    }
}

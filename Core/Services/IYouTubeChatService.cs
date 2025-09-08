using TtsYoutube.Core.Models;

namespace TtsYoutube.Core.Services
{
    /// <summary>
    /// Interfaz para el servicio de captura de chat de YouTube Live
    /// </summary>
    public interface IYouTubeChatService
    {
        /// <summary>
        /// Evento que se dispara cuando se recibe un nuevo mensaje
        /// </summary>
        event EventHandler<ChatMessage> OnNewMessage;

        /// <summary>
        /// Evento que se dispara cuando ocurre un error
        /// </summary>
        event EventHandler<string> OnError;

        /// <summary>
        /// Inicia la captura del chat
        /// </summary>
        Task StartCaptureAsync(string liveVideoId);

        /// <summary>
        /// Detiene la captura del chat
        /// </summary>
        Task StopCaptureAsync();

        /// <summary>
        /// Verifica si el servicio está capturando
        /// </summary>
        bool IsCapturing { get; }

        /// <summary>
        /// Obtiene el estado de conexión
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Extrae el Video ID de una URL de YouTube
        /// </summary>
        string ExtractVideoId(string youtubeUrl);
    }
}

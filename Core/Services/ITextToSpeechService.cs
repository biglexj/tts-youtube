using TtsYoutube.Core.Models;

namespace TtsYoutube.Core.Services
{
    /// <summary>
    /// Interfaz para el servicio Text-to-Speech
    /// </summary>
    public interface ITextToSpeechService
    {
        /// <summary>
        /// Evento que se dispara cuando inicia la reproducción de texto
        /// </summary>
        event EventHandler<string> OnSpeakStarted;

        /// <summary>
        /// Evento que se dispara cuando termina la reproducción de texto
        /// </summary>
        event EventHandler OnSpeakCompleted;

        /// <summary>
        /// Evento que se dispara cuando ocurre un error en TTS
        /// </summary>
        event EventHandler<string> OnSpeakError;

        /// <summary>
        /// Reproduce el texto usando el narrador de Windows
        /// </summary>
        Task SpeakAsync(string text);

        /// <summary>
        /// Reproduce un mensaje de chat
        /// </summary>
        Task SpeakMessageAsync(ChatMessage message);

        /// <summary>
        /// Detiene la reproducción actual
        /// </summary>
        void Stop();

        /// <summary>
        /// Pausa la reproducción
        /// </summary>
        void Pause();

        /// <summary>
        /// Reanuda la reproducción
        /// </summary>
        void Resume();

        /// <summary>
        /// Obtiene las voces disponibles en el sistema
        /// </summary>
        List<string> GetAvailableVoices();

        /// <summary>
        /// Configura la voz, velocidad y volumen
        /// </summary>
        void ConfigureVoice(string voiceName, int rate, int volume);

        /// <summary>
        /// Verifica si está reproduciendo
        /// </summary>
        bool IsSpeaking { get; }

        /// <summary>
        /// Verifica si está pausado
        /// </summary>
        bool IsPaused { get; }
    }
}

using System.Speech.Synthesis;
using TtsYoutube.Core.Models;

namespace TtsYoutube.Core.Services
{
    /// <summary>
    /// Implementación del servicio Text-to-Speech usando el narrador de Windows
    /// </summary>
    public class WindowsTextToSpeechService : ITextToSpeechService, IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private readonly Queue<string> _speechQueue;
        private bool _isProcessingQueue;
        private bool _disposed;

        public event EventHandler<string>? OnSpeakStarted;
        public event EventHandler? OnSpeakCompleted;
        public event EventHandler<string>? OnSpeakError;

        public bool IsSpeaking => _synthesizer.State == SynthesizerState.Speaking;
        public bool IsPaused => _synthesizer.State == SynthesizerState.Paused;

        public WindowsTextToSpeechService()
        {
            _synthesizer = new SpeechSynthesizer();
            _speechQueue = new Queue<string>();
            _isProcessingQueue = false;

            // Configurar eventos del synthesizer
            _synthesizer.SpeakStarted += OnSynthesizerSpeakStarted;
            _synthesizer.SpeakCompleted += OnSynthesizerSpeakCompleted;
            _synthesizer.SpeakProgress += OnSynthesizerSpeakProgress;

            // Configuración inicial
            _synthesizer.Volume = 100;
            _synthesizer.Rate = 0;
        }

        public async Task SpeakAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            try
            {
                // Limpiar el texto de caracteres especiales
                var cleanText = CleanTextForSpeech(text);
                
                // Agregar a la cola para evitar interrupciones
                _speechQueue.Enqueue(cleanText);
                
                if (!_isProcessingQueue)
                {
                    await ProcessSpeechQueueAsync();
                }
            }
            catch (Exception ex)
            {
                OnSpeakError?.Invoke(this, $"Error al reproducir texto: {ex.Message}");
            }
        }

        public async Task SpeakMessageAsync(ChatMessage message)
        {
            if (message == null || string.IsNullOrWhiteSpace(message.Message))
                return;

            // Formato: "Usuario dice: mensaje"
            var textToSpeak = $"{message.Author} dice: {message.Message}";
            await SpeakAsync(textToSpeak);
        }

        public void Stop()
        {
            try
            {
                _synthesizer.SpeakAsyncCancelAll();
                _speechQueue.Clear();
                _isProcessingQueue = false;
            }
            catch (Exception ex)
            {
                OnSpeakError?.Invoke(this, $"Error al detener reproducción: {ex.Message}");
            }
        }

        public void Pause()
        {
            try
            {
                if (_synthesizer.State == SynthesizerState.Speaking)
                {
                    _synthesizer.Pause();
                }
            }
            catch (Exception ex)
            {
                OnSpeakError?.Invoke(this, $"Error al pausar reproducción: {ex.Message}");
            }
        }

        public void Resume()
        {
            try
            {
                if (_synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.Resume();
                }
            }
            catch (Exception ex)
            {
                OnSpeakError?.Invoke(this, $"Error al reanudar reproducción: {ex.Message}");
            }
        }

        public List<string> GetAvailableVoices()
        {
            try
            {
                return _synthesizer.GetInstalledVoices()
                    .Where(v => v.Enabled)
                    .Select(v => v.VoiceInfo.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                OnSpeakError?.Invoke(this, $"Error al obtener voces: {ex.Message}");
                return new List<string>();
            }
        }

        public void ConfigureVoice(string voiceName, int rate, int volume)
        {
            try
            {
                // Configurar voz
                if (!string.IsNullOrEmpty(voiceName))
                {
                    _synthesizer.SelectVoice(voiceName);
                }

                // Configurar velocidad (-10 a 10)
                _synthesizer.Rate = Math.Clamp(rate, -10, 10);

                // Configurar volumen (0 a 100)
                _synthesizer.Volume = Math.Clamp(volume, 0, 100);
            }
            catch (Exception ex)
            {
                OnSpeakError?.Invoke(this, $"Error al configurar voz: {ex.Message}");
            }
        }

        private async Task ProcessSpeechQueueAsync()
        {
            _isProcessingQueue = true;

            while (_speechQueue.Count > 0)
            {
                var text = _speechQueue.Dequeue();
                
                var tcs = new TaskCompletionSource<bool>();
                
                EventHandler<SpeakCompletedEventArgs>? completedHandler = null;
                completedHandler = (s, e) =>
                {
                    _synthesizer.SpeakCompleted -= completedHandler;
                    tcs.SetResult(!e.Cancelled);
                };
                
                _synthesizer.SpeakCompleted += completedHandler;
                _synthesizer.SpeakAsync(text);
                
                await tcs.Task;
            }

            _isProcessingQueue = false;
        }

        private string CleanTextForSpeech(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            // Remover emojis y caracteres especiales que pueden causar problemas
            var cleanText = text;
            
            // Remover URLs
            cleanText = System.Text.RegularExpressions.Regex.Replace(cleanText, 
                @"http[s]?://(?:[a-zA-Z]|[0-9]|[$-_@.&+]|[!*\\(\\),]|(?:%[0-9a-fA-F][0-9a-fA-F]))+", 
                "enlace");

            // Remover menciones (@usuario)
            cleanText = System.Text.RegularExpressions.Regex.Replace(cleanText, @"@\w+", "");

            // Limitar longitud
            if (cleanText.Length > 200)
            {
                cleanText = cleanText.Substring(0, 197) + "...";
            }

            return cleanText.Trim();
        }

        private void OnSynthesizerSpeakStarted(object? sender, SpeakStartedEventArgs e)
        {
            OnSpeakStarted?.Invoke(this, e.Prompt.Text);
        }

        private void OnSynthesizerSpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            OnSpeakCompleted?.Invoke(this);
        }

        private void OnSynthesizerSpeakProgress(object? sender, SpeakProgressEventArgs e)
        {
            // Opcional: manejar progreso de reproducción
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _synthesizer?.SpeakAsyncCancelAll();
                _synthesizer?.Dispose();
                _disposed = true;
            }
        }
    }
}

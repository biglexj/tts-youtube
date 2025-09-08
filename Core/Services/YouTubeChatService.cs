using System.Text.RegularExpressions;
using TtsYoutube.Core.Models;

namespace TtsYoutube.Core.Services
{
    /// <summary>
    /// Implementación del servicio de captura de chat de YouTube Live
    /// Nota: Esta es una implementación básica. Para uso en producción, 
    /// considera usar YouTube Data API v3 o bibliotecas especializadas.
    /// </summary>
    public class YouTubeChatService : IYouTubeChatService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isCapturing;
        private bool _disposed;

        public event EventHandler<ChatMessage>? OnNewMessage;
        public event EventHandler<string>? OnError;

        public bool IsCapturing => _isCapturing;
        public bool IsConnected => _httpClient != null && !_disposed;

        public YouTubeChatService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", 
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        }

        public async Task StartCaptureAsync(string liveVideoId)
        {
            if (string.IsNullOrWhiteSpace(liveVideoId))
            {
                OnError?.Invoke(this, "Video ID no puede estar vacío");
                return;
            }

            if (_isCapturing)
            {
                OnError?.Invoke(this, "Ya se está capturando el chat");
                return;
            }

            _cancellationTokenSource = new CancellationTokenSource();
            _isCapturing = true;

            try
            {
                await CaptureLoopAsync(liveVideoId, _cancellationTokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                // Captura cancelada normalmente
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"Error durante la captura: {ex.Message}");
            }
            finally
            {
                _isCapturing = false;
            }
        }

        public async Task StopCaptureAsync()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _isCapturing = false;
            }

            await Task.Delay(500); // Dar tiempo para que se detenga
        }

        public string ExtractVideoId(string youtubeUrl)
        {
            if (string.IsNullOrWhiteSpace(youtubeUrl))
                return string.Empty;

            // Patrones para extraer video ID de diferentes formatos de URL de YouTube
            var patterns = new[]
            {
                @"(?:youtube\.com/watch\?v=|youtu\.be/|youtube\.com/embed/)([a-zA-Z0-9_-]{11})",
                @"youtube\.com/live/([a-zA-Z0-9_-]{11})",
                @"^([a-zA-Z0-9_-]{11})$" // Si ya es solo el ID
            };

            foreach (var pattern in patterns)
            {
                var match = Regex.Match(youtubeUrl, pattern);
                if (match.Success)
                {
                    return match.Groups[1].Value;
                }
            }

            return string.Empty;
        }

        private async Task CaptureLoopAsync(string videoId, CancellationToken cancellationToken)
        {
            var lastMessageId = string.Empty;
            var messageCount = 0;

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    // NOTA: Esta es una implementación simulada
                    // En una implementación real, aquí harías:
                    // 1. Llamadas a YouTube Data API v3
                    // 2. Web scraping del chat en vivo
                    // 3. Uso de bibliotecas especializadas como yt-dlp

                    // Simulación de mensajes para prueba
                    await SimulateIncomingMessages(cancellationToken);

                    // Esperar antes del siguiente ciclo
                    await Task.Delay(5000, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    OnError?.Invoke(this, $"Error en el ciclo de captura: {ex.Message}");
                    await Task.Delay(10000, cancellationToken); // Esperar más tiempo si hay error
                }
            }
        }

        private async Task SimulateIncomingMessages(CancellationToken cancellationToken)
        {
            // SIMULACIÓN - Reemplazar con implementación real
            var simulatedMessages = new[]
            {
                new ChatMessage 
                { 
                    Id = Guid.NewGuid().ToString(),
                    Author = "UsuarioEjemplo1", 
                    Message = "¡Hola a todos!", 
                    Timestamp = DateTime.Now 
                },
                new ChatMessage 
                { 
                    Id = Guid.NewGuid().ToString(),
                    Author = "UsuarioEjemplo2", 
                    Message = "Excelente stream", 
                    Timestamp = DateTime.Now,
                    IsSuperChat = false
                },
                new ChatMessage 
                { 
                    Id = Guid.NewGuid().ToString(),
                    Author = "ModeradorEjemplo", 
                    Message = "Recuerden seguir las reglas del chat", 
                    Timestamp = DateTime.Now,
                    IsModerator = true
                }
            };

            foreach (var message in simulatedMessages)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                OnNewMessage?.Invoke(this, message);
                await Task.Delay(2000, cancellationToken);
            }
        }

        // Método para implementar captura real usando YouTube Data API
        private async Task<List<ChatMessage>> FetchRealChatMessages(string videoId)
        {
            // IMPLEMENTAR: Llamada real a YouTube Data API v3
            // Necesitarás:
            // 1. API Key de YouTube
            // 2. Obtener liveChatId del video
            // 3. Llamar a liveChatMessages endpoint
            
            /*
            Ejemplo de implementación con YouTube Data API:
            
            var apiKey = "TU_API_KEY";
            var url = $"https://www.googleapis.com/youtube/v3/videos?part=liveStreamingDetails&id={videoId}&key={apiKey}";
            
            // Obtener liveChatId
            var response = await _httpClient.GetStringAsync(url);
            // Parse JSON response to get liveChatId
            
            // Luego obtener mensajes del chat
            var chatUrl = $"https://www.googleapis.com/youtube/v3/liveChat/messages?liveChatId={liveChatId}&part=snippet,authorDetails&key={apiKey}";
            var chatResponse = await _httpClient.GetStringAsync(chatUrl);
            
            // Parse y convertir a ChatMessage objects
            */

            throw new NotImplementedException("Implementar con YouTube Data API v3");
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _cancellationTokenSource?.Cancel();
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }
}

using Microsoft.Extensions.DependencyInjection;
using TtsYoutube.Core.Models;
using TtsYoutube.Core.Services;
using TtsYoutube.Core.ViewModels;

namespace TtsYoutube.Core
{
    /// <summary>
    /// Interfaz principal de la aplicación para controlar todos los servicios
    /// </summary>
    public interface IMain
    {
        /// <summary>
        /// Inicializa todos los servicios de la aplicación
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Obtiene el ViewModel principal
        /// </summary>
        MainViewModel MainViewModel { get; }

        /// <summary>
        /// Configura los servicios de dependencias
        /// </summary>
        void ConfigureServices(IServiceCollection services);

        /// <summary>
        /// Limpia recursos al cerrar la aplicación
        /// </summary>
        Task ShutdownAsync();
    }

    /// <summary>
    /// Clase principal que coordina toda la aplicación TTS-YouTube
    /// </summary>
    public class Main : IMain, IDisposable
    {
        private readonly IServiceProvider _serviceProvider;
        private MainViewModel? _mainViewModel;
        private bool _isInitialized = false;
        private bool _disposed = false;

        public MainViewModel MainViewModel => _mainViewModel ?? throw new InvalidOperationException("La aplicación no ha sido inicializada");

        public Main(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        /// <summary>
        /// Inicializa todos los servicios y componentes de la aplicación
        /// </summary>
        public async Task InitializeAsync()
        {
            if (_isInitialized)
                return;

            try
            {
                // Obtener servicios del contenedor DI
                var chatService = _serviceProvider.GetRequiredService<IYouTubeChatService>();
                var ttsService = _serviceProvider.GetRequiredService<ITextToSpeechService>();

                // Crear el ViewModel principal
                _mainViewModel = new MainViewModel(chatService, ttsService);

                // Configurar TTS con configuración por defecto
                await ConfigureDefaultTtsSettingsAsync();

                _isInitialized = true;

                // Log de inicialización exitosa
                System.Diagnostics.Debug.WriteLine("[Main] Aplicación TTS-YouTube inicializada correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Main] Error al inicializar aplicación: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Configura los servicios en el contenedor de dependencias
        /// </summary>
        public void ConfigureServices(IServiceCollection services)
        {
            // Registrar servicios como Singleton para mantener estado
            services.AddSingleton<IYouTubeChatService, YouTubeChatService>();
            services.AddSingleton<ITextToSpeechService, WindowsTextToSpeechService>();
            
            // Registrar la clase Main
            services.AddSingleton<IMain, Main>();

            System.Diagnostics.Debug.WriteLine("[Main] Servicios configurados en el contenedor DI");
        }

        /// <summary>
        /// Configura los ajustes por defecto del TTS
        /// </summary>
        private async Task ConfigureDefaultTtsSettingsAsync()
        {
            try
            {
                var ttsService = _serviceProvider.GetRequiredService<ITextToSpeechService>();
                var config = _mainViewModel?.Config;

                if (config != null)
                {
                    // Configurar TTS con valores por defecto
                    ttsService.ConfigureVoice(config.TtsVoice, config.TtsRate, config.TtsVolume);
                    
                    // Realizar prueba inicial (opcional)
                    if (config.AutoStartCapture)
                    {
                        // Aquí podrías iniciar automáticamente si hay una URL configurada
                        System.Diagnostics.Debug.WriteLine("[Main] AutoStart está habilitado");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Main] Error al configurar TTS por defecto: {ex.Message}");
            }
        }

        /// <summary>
        /// Limpia todos los recursos antes de cerrar la aplicación
        /// </summary>
        public async Task ShutdownAsync()
        {
            try
            {
                if (_mainViewModel != null)
                {
                    // Detener captura si está activa
                    if (_mainViewModel.IsCapturing)
                    {
                        await _mainViewModel.StopCaptureCommand.ExecuteAsync(null);
                    }

                    // Detener TTS si está hablando
                    if (_mainViewModel.IsSpeaking)
                    {
                        _mainViewModel.StopTtsCommand.Execute(null);
                    }
                }

                // Limpiar servicios
                var chatService = _serviceProvider.GetService<IYouTubeChatService>();
                if (chatService is IDisposable disposableChatService)
                {
                    disposableChatService.Dispose();
                }

                var ttsService = _serviceProvider.GetService<ITextToSpeechService>();
                if (ttsService is IDisposable disposableTtsService)
                {
                    disposableTtsService.Dispose();
                }

                System.Diagnostics.Debug.WriteLine("[Main] Aplicación cerrada correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Main] Error durante el cierre: {ex.Message}");
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                // Llamar a ShutdownAsync de forma síncrona
                try
                {
                    ShutdownAsync().GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[Main] Error en Dispose: {ex.Message}");
                }

                _disposed = true;
            }
        }
    }
}

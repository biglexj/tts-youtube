using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TtsYoutube.Core.Models;
using TtsYoutube.Core.Services;
using TtsYoutube.Core.Helpers;

namespace TtsYoutube.Core.ViewModels
{
    /// <summary>
    /// ViewModel principal de la aplicación
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IYouTubeChatService _chatService;
        private readonly ITextToSpeechService _ttsService;
        
        private string _youtubeUrl = string.Empty;
        private bool _isCapturing = false;
        private bool _isSpeaking = false;
        private string _statusMessage = "Listo";
        private AppConfig _config;

        public event PropertyChangedEventHandler? PropertyChanged;

        // Propiedades principales
        public string YouTubeUrl
        {
            get => _youtubeUrl;
            set { _youtubeUrl = value; OnPropertyChanged(); }
        }

        public bool IsCapturing
        {
            get => _isCapturing;
            set { _isCapturing = value; OnPropertyChanged(); }
        }

        public bool IsSpeaking
        {
            get => _isSpeaking;
            set { _isSpeaking = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public AppConfig Config
        {
            get => _config;
            set { _config = value; OnPropertyChanged(); }
        }

        // Colecciones observables para la UI
        public ObservableCollection<ChatMessage> ChatMessages { get; }
        public ObservableCollection<string> StatusLog { get; }
        public ObservableCollection<string> AvailableVoices { get; }

        // Comandos para la UI
        public ICommand StartCaptureCommand { get; }
        public ICommand StopCaptureCommand { get; }
        public ICommand PauseTtsCommand { get; }
        public ICommand ResumeTtsCommand { get; }
        public ICommand StopTtsCommand { get; }
        public ICommand ClearChatCommand { get; }
        public ICommand TestTtsCommand { get; }

        public MainViewModel(IYouTubeChatService chatService, ITextToSpeechService ttsService)
        {
            _chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
            _ttsService = ttsService ?? throw new ArgumentNullException(nameof(ttsService));

            // Inicializar configuración por defecto
            _config = new AppConfig();

            // Inicializar colecciones
            ChatMessages = new ObservableCollection<ChatMessage>();
            StatusLog = new ObservableCollection<string>();
            AvailableVoices = new ObservableCollection<string>();

            // Inicializar comandos
            StartCaptureCommand = new RelayCommand(async () => await StartCaptureAsync(), () => !IsCapturing);
            StopCaptureCommand = new RelayCommand(async () => await StopCaptureAsync(), () => IsCapturing);
            PauseTtsCommand = new RelayCommand(() => _ttsService.Pause(), () => IsSpeaking && !_ttsService.IsPaused);
            ResumeTtsCommand = new RelayCommand(() => _ttsService.Resume(), () => _ttsService.IsPaused);
            StopTtsCommand = new RelayCommand(() => _ttsService.Stop(), () => IsSpeaking);
            ClearChatCommand = new RelayCommand(() => ChatMessages.Clear());
            TestTtsCommand = new RelayCommand(async () => await TestTtsAsync());

            // Configurar eventos
            SetupEventHandlers();

            // Cargar voces disponibles
            LoadAvailableVoices();

            AddToLog("Aplicación iniciada correctamente");
        }

        private void SetupEventHandlers()
        {
            // Eventos del servicio de chat
            _chatService.OnNewMessage += OnNewChatMessage;
            _chatService.OnError += OnChatServiceError;

            // Eventos del servicio TTS
            _ttsService.OnSpeakStarted += OnTtsSpeakStarted;
            _ttsService.OnSpeakCompleted += OnTtsSpeakCompleted;
            _ttsService.OnSpeakError += OnTtsError;
        }

        private async Task StartCaptureAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(YouTubeUrl))
                {
                    StatusMessage = "Por favor, ingresa una URL de YouTube Live";
                    return;
                }

                var videoId = _chatService.ExtractVideoId(YouTubeUrl);
                if (string.IsNullOrEmpty(videoId))
                {
                    StatusMessage = "URL de YouTube inválida";
                    return;
                }

                StatusMessage = "Iniciando captura...";
                AddToLog($"Iniciando captura para video ID: {videoId}");

                await _chatService.StartCaptureAsync(videoId);
                
                IsCapturing = true;
                StatusMessage = "Capturando chat en vivo";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al iniciar captura: {ex.Message}";
                AddToLog($"Error: {ex.Message}");
            }
        }

        private async Task StopCaptureAsync()
        {
            try
            {
                StatusMessage = "Deteniendo captura...";
                await _chatService.StopCaptureAsync();
                
                IsCapturing = false;
                StatusMessage = "Captura detenida";
                AddToLog("Captura detenida por el usuario");
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al detener captura: {ex.Message}";
                AddToLog($"Error: {ex.Message}");
            }
        }

        private async Task TestTtsAsync()
        {
            var testMessage = new ChatMessage
            {
                Author = "Sistema",
                Message = "Esta es una prueba del sistema de texto a voz. Si puedes escuchar este mensaje, el sistema funciona correctamente."
            };

            await ProcessChatMessage(testMessage);
        }

        private void LoadAvailableVoices()
        {
            try
            {
                var voices = _ttsService.GetAvailableVoices();
                AvailableVoices.Clear();
                
                foreach (var voice in voices)
                {
                    AvailableVoices.Add(voice);
                }

                if (AvailableVoices.Count > 0 && string.IsNullOrEmpty(Config.TtsVoice))
                {
                    // Seleccionar primera voz en español si está disponible
                    var spanishVoice = AvailableVoices.FirstOrDefault(v => v.Contains("Spanish") || v.Contains("Sabina"));
                    Config.TtsVoice = spanishVoice ?? AvailableVoices.First();
                }

                UpdateTtsConfiguration();
            }
            catch (Exception ex)
            {
                AddToLog($"Error al cargar voces: {ex.Message}");
            }
        }

        private void UpdateTtsConfiguration()
        {
            try
            {
                _ttsService.ConfigureVoice(Config.TtsVoice, Config.TtsRate, Config.TtsVolume);
            }
            catch (Exception ex)
            {
                AddToLog($"Error al configurar TTS: {ex.Message}");
            }
        }

        private async void OnNewChatMessage(object? sender, ChatMessage message)
        {
            // Ejecutar en el hilo principal
            await Microsoft.Maui.Controls.Application.Current.Dispatcher.DispatchAsync(() =>
            {
                ChatMessages.Add(message);
                
                // Mantener solo los últimos 100 mensajes para rendimiento
                while (ChatMessages.Count > 100)
                {
                    ChatMessages.RemoveAt(0);
                }
            });

            // Procesar mensaje para TTS
            await ProcessChatMessage(message);
        }

        private async Task ProcessChatMessage(ChatMessage message)
        {
            try
            {
                // Verificar si el mensaje debe procesarse
                if (!MessageFilterHelper.ShouldProcessMessage(message, Config))
                    return;

                // Formatear mensaje para TTS
                var formattedMessage = MessageFilterHelper.FormatMessageForTts(message, true);
                
                AddToLog($"Reproduciendo: {message.Author}: {message.Message}");
                
                // Reproducir con TTS
                await _ttsService.SpeakAsync(formattedMessage);
            }
            catch (Exception ex)
            {
                AddToLog($"Error al procesar mensaje: {ex.Message}");
            }
        }

        private void OnChatServiceError(object? sender, string error)
        {
            Microsoft.Maui.Controls.Application.Current.Dispatcher.Dispatch(() =>
            {
                StatusMessage = $"Error de chat: {error}";
                AddToLog($"Error de chat: {error}");
            });
        }

        private void OnTtsSpeakStarted(object? sender, string text)
        {
            Microsoft.Maui.Controls.Application.Current.Dispatcher.Dispatch(() =>
            {
                IsSpeaking = true;
            });
        }

        private void OnTtsSpeakCompleted(object? sender)
        {
            Microsoft.Maui.Controls.Application.Current.Dispatcher.Dispatch(() =>
            {
                IsSpeaking = false;
            });
        }

        private void OnTtsError(object? sender, string error)
        {
            Microsoft.Maui.Controls.Application.Current.Dispatcher.Dispatch(() =>
            {
                AddToLog($"Error de TTS: {error}");
                IsSpeaking = false;
            });
        }

        private void AddToLog(string message)
        {
            var timestampedMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
            StatusLog.Add(timestampedMessage);

            // Mantener solo los últimos 50 logs
            while (StatusLog.Count > 50)
            {
                StatusLog.RemoveAt(0);
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Implementación básica de ICommand para los comandos del ViewModel
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public event EventHandler? CanExecuteChanged;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter) => _execute();

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

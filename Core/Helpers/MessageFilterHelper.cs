using System.Text.RegularExpressions;
using TtsYoutube.Core.Models;

namespace TtsYoutube.Core.Helpers
{
    /// <summary>
    /// Helper para filtrar y validar mensajes del chat
    /// </summary>
    public static class MessageFilterHelper
    {
        /// <summary>
        /// Lista de palabras consideradas spam
        /// </summary>
        private static readonly HashSet<string> SpamWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "subscribe", "suscribete", "like", "follow", "sígueme", "spam", "bot"
        };

        /// <summary>
        /// Valida si un mensaje debe ser procesado según la configuración
        /// </summary>
        public static bool ShouldProcessMessage(ChatMessage message, AppConfig config)
        {
            if (message == null || string.IsNullOrWhiteSpace(message.Message))
                return false;

            // Filtrar por longitud
            if (message.Message.Length < config.MinMessageLength || 
                message.Message.Length > config.MaxMessageLength)
                return false;

            // Solo SuperChat
            if (config.OnlyReadSuperChat && !message.IsSuperChat)
                return false;

            // Solo moderadores
            if (config.OnlyReadModerators && !message.IsModerator && !message.IsOwner)
                return false;

            // Filtrar spam
            if (config.FilterSpam && IsSpamMessage(message))
                return false;

            return true;
        }

        /// <summary>
        /// Determina si un mensaje es spam
        /// </summary>
        public static bool IsSpamMessage(ChatMessage message)
        {
            if (message?.Message == null)
                return true;

            var text = message.Message.ToLower();

            // Verificar palabras spam
            foreach (var spamWord in SpamWords)
            {
                if (text.Contains(spamWord))
                    return true;
            }

            // Verificar patrones spam
            if (HasExcessiveRepetition(text) || 
                HasExcessiveCapitals(text) || 
                HasExcessiveEmojis(text) ||
                IsOnlySymbols(text))
                return true;

            return false;
        }

        /// <summary>
        /// Verifica si el mensaje tiene repetición excesiva de caracteres
        /// </summary>
        private static bool HasExcessiveRepetition(string text)
        {
            return Regex.IsMatch(text, @"(.)\1{4,}"); // 5 o más caracteres repetidos
        }

        /// <summary>
        /// Verifica si el mensaje tiene muchas mayúsculas (posible grito/spam)
        /// </summary>
        private static bool HasExcessiveCapitals(string text)
        {
            if (text.Length < 10) return false; // No aplicar a mensajes cortos

            var capitals = text.Count(char.IsUpper);
            var letters = text.Count(char.IsLetter);
            
            if (letters == 0) return false;
            
            return (double)capitals / letters > 0.7; // Más del 70% en mayúsculas
        }

        /// <summary>
        /// Verifica si el mensaje tiene demasiados emojis
        /// </summary>
        private static bool HasExcessiveEmojis(string text)
        {
            // Contar caracteres que podrían ser emojis (básico)
            var emojiCount = 0;
            foreach (char c in text)
            {
                if (char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.OtherSymbol)
                {
                    emojiCount++;
                }
            }

            return emojiCount > text.Length * 0.5; // Más del 50% emojis
        }

        /// <summary>
        /// Verifica si el mensaje es solo símbolos/caracteres especiales
        /// </summary>
        private static bool IsOnlySymbols(string text)
        {
            return text.All(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
        }

        /// <summary>
        /// Limpia el mensaje para que sea más legible al reproducir
        /// </summary>
        public static string CleanMessageForSpeech(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return string.Empty;

            var cleaned = message;

            // Remover URLs
            cleaned = Regex.Replace(cleaned, 
                @"http[s]?://(?:[a-zA-Z]|[0-9]|[$-_@.&+]|[!*\\(\\),]|(?:%[0-9a-fA-F][0-9a-fA-F]))+", 
                "enlace");

            // Remover menciones (@usuario)
            cleaned = Regex.Replace(cleaned, @"@\w+", "arroba");

            // Remover hashtags excesivos
            cleaned = Regex.Replace(cleaned, @"#\w+", "hashtag");

            // Remover caracteres repetitivos
            cleaned = Regex.Replace(cleaned, @"(.)\1{3,}", "$1$1$1");

            // Limitar emojis consecutivos
            cleaned = Regex.Replace(cleaned, @"([\u2600-\u27BF\uD83C-\uD83E])\1{2,}", "$1$1");

            return cleaned.Trim();
        }

        /// <summary>
        /// Obtiene una versión resumida del mensaje si es muy largo
        /// </summary>
        public static string TruncateMessage(string message, int maxLength = 150)
        {
            if (string.IsNullOrEmpty(message) || message.Length <= maxLength)
                return message;

            return message.Substring(0, maxLength - 3) + "...";
        }

        /// <summary>
        /// Formatea el mensaje para ser leído por TTS
        /// </summary>
        public static string FormatMessageForTts(ChatMessage message, bool includeAuthor = true)
        {
            if (message?.Message == null)
                return string.Empty;

            var cleanMessage = CleanMessageForSpeech(message.Message);
            cleanMessage = TruncateMessage(cleanMessage);

            if (!includeAuthor)
                return cleanMessage;

            var prefix = "";
            if (message.IsSuperChat)
                prefix = "Súper chat de ";
            else if (message.IsOwner)
                prefix = "El propietario ";
            else if (message.IsModerator)
                prefix = "El moderador ";

            return $"{prefix}{message.Author} dice: {cleanMessage}";
        }
    }
}

using System;

namespace TtsYoutube.Core.Models
{
    /// <summary>
    /// Representa un mensaje del chat de YouTube Live
    /// </summary>
    public class ChatMessage
    {
        public string Id { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsSuperChat { get; set; } = false;
        public string AuthorChannelId { get; set; } = string.Empty;
        public bool IsVerified { get; set; } = false;
        public bool IsModerator { get; set; } = false;
        public bool IsOwner { get; set; } = false;

        public override string ToString()
        {
            return $"{Author}: {Message}";
        }
    }
}

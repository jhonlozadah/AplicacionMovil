using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MindCare.Models
{
    public class ChatMessage
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Username { get; set; }
        public string Message { get; set; }
        public bool IsUser { get; set; }
        public DateTime Timestamp { get; set; }
        public DateTime LastChatReset { get; set; } = DateTime.Now;
    }
}

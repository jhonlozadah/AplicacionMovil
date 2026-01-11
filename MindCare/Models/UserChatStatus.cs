using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MindCare.Models
{
    public class UserChatStatus
    {
        [PrimaryKey]
        public string Username { get; set; }

        public int UsedAttempts { get; set; }

        public DateTime LastReset { get; set; }
    }
}

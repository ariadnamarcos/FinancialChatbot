using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialChatBot.Models
{
    public class Message
    {
        public required string role { get; set; }
        public required string content { get; set; }
    }
}

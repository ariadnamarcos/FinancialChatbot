using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialChatBot.Utils
{
    public class MemoryStore
    {
        public List<(string chunk, float[] embedding)> Chunks { get; set; } = new();

        public void Add(string chunk, float[] embedding)
        {
            Chunks.Add((chunk, embedding));
        }
    }
}

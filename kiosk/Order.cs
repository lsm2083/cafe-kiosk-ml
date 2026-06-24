using System;
using System.Collections.Generic;
using System.Linq;

namespace kiosk
{
    public class Order
    {
        public Guid OrderId { get; } = Guid.NewGuid();
        public DateTime CreatedAt { get; } = DateTime.Now;

       
        public Dictionary<string, int> Items { get; }

        // 바리스타 모드
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public bool IsStarted => StartedAt.HasValue && !CompletedAt.HasValue;
        public bool IsCompleted => CompletedAt.HasValue;

        public Order(Dictionary<string, int> items)
        {
            Items = items ?? new Dictionary<string, int>();
        }

        public int TotalCups()
            => Items.Values.Sum();

        public int TotalPrice()
        {
            int sum = 0;
            foreach (var kv in Items)
                sum += MenuCatalog.GetPrice(kv.Key) * kv.Value;
            return sum;
        }

        public string MenuSummary()
        {
            // 예시) 아메리카노x2, 카푸치노x1
            return string.Join(", ", Items.Select(kv => $"{kv.Key}x{kv.Value}"));
        }

        public string StatusText()
        {
            if (IsCompleted) return "완료";
            if (IsStarted) return "제조중";
            return "대기";
        }
    }
}

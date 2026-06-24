using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace kiosk
{
    public static class AppState
    {
        public static Dictionary<string, int> CartItems { get; private set; } = new();
        public static List<Order> OrderQueue { get; private set; } = new();
        public static int BaristaCount { get; private set; } = 1;
        public static Dictionary<string, double> LearnedPrepSec { get; private set; } = new();

        public static event Action? Changed;
        public static void NotifyChanged() => Changed?.Invoke();

        private static readonly string LearningFilePath =
            Path.Combine(Application.StartupPath, "learning_data.json");

        private class LearningSnapshot
        {
            public DateTime SavedAt { get; set; } = DateTime.Now;
            public int BaristaCount { get; set; } = 1;
            public Dictionary<string, double> LearnedPrepSec { get; set; } = new();
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static void LoadLearning()
        {
            try
            {
                if (!File.Exists(LearningFilePath))
                    return;

                string json = File.ReadAllText(LearningFilePath);
                var snap = JsonSerializer.Deserialize<LearningSnapshot>(json, JsonOptions);
                if (snap == null) return;

                BaristaCount = Math.Max(1, snap.BaristaCount);
                LearnedPrepSec = snap.LearnedPrepSec ?? new Dictionary<string, double>();

                NotifyChanged();
            }
            catch
            {
            }
        }

        public static void SaveLearning()
        {
            try
            {
                var snap = new LearningSnapshot
                {
                    SavedAt = DateTime.Now,
                    BaristaCount = BaristaCount,
                    LearnedPrepSec = LearnedPrepSec
                };

                string json = JsonSerializer.Serialize(snap, JsonOptions);
                File.WriteAllText(LearningFilePath, json);
            }
            catch
            {
            }
        }

        private static readonly string MLLogPath =
            Path.Combine(Application.StartupPath, "ml_training_data.jsonl");

        private class MLLogRecord
        {
            public DateTime Timestamp { get; set; }
            public int BaristaCount { get; set; }
            public int QueueLenBefore { get; set; }
            public int CupsInOrder { get; set; }
            public Dictionary<string, int> Items { get; set; } = new();
            public double PredOrderWorkSec { get; set; }
            public double PredQueueWaitSec { get; set; }
            public double ActualOrderSec { get; set; }
        }

        private static void AppendMLLog(MLLogRecord rec)
        {
            try
            {
                string line = JsonSerializer.Serialize(rec, JsonOptions);
                File.AppendAllText(MLLogPath, line + Environment.NewLine);
            }
            catch
            {
            }
        }

        public static void AddToCart(string menu, int qty = 1)
        {
            if (qty <= 0) return;
            if (!CartItems.ContainsKey(menu)) CartItems[menu] = 0;
            CartItems[menu] += qty;
            NotifyChanged();
        }

        public static void ClearCart()
        {
            CartItems.Clear();
            NotifyChanged();
        }

        public static int CartTotalPrice()
        {
            int sum = 0;
            foreach (var kv in CartItems)
                sum += MenuCatalog.GetPrice(kv.Key) * kv.Value;
            return sum;
        }

        public static bool PayCartAndEnqueueOrder()
        {
            if (CartItems.Count == 0) return false;

            var snapshot = CartItems.ToDictionary(k => k.Key, v => v.Value);
            var order = new Order(snapshot);

            OrderQueue.Add(order);
            CartItems.Clear();

            NotifyChanged();
            return true;
        }

        public static void RemoveOrder(Order order)
        {
            if (order == null) return;
            OrderQueue.Remove(order);
            NotifyChanged();
        }

        public static void SetBaristaCount(int count)
        {
            if (count < 1) count = 1;
            BaristaCount = count;

            SaveLearning();
            NotifyChanged();
        }

        public static void UpdateLearnedPrep(string menu, double actualSec, double alpha = 0.2)
        {
            if (actualSec <= 0) return;

            double prev = LearnedPrepSec.TryGetValue(menu, out double v) ? v : MenuCatalog.GetBasePrepSec(menu);
            double next = (1 - alpha) * prev + alpha * actualSec;
            LearnedPrepSec[menu] = next;

            SaveLearning();
        }

        public static double EstimateOrderWorkSec(Order order)
        {
            if (order == null || order.Items == null || order.Items.Count == 0)
                return 0;

            double sum = 0;
            foreach (var kv in order.Items)
            {
                string menu = kv.Key;
                int qty = kv.Value;

                double perCup = LearnedPrepSec.TryGetValue(menu, out var learned)
                    ? learned
                    : MenuCatalog.GetBasePrepSec(menu);

                sum += perCup * qty;
            }

            sum += 5.0;
            return Math.Max(0, sum);
        }

        private static double EstimateOrderWorkSecWithWorkers(Order order, int baristaCount, int pendingOrders)
        {
            if (order == null || order.Items == null || order.Items.Count == 0)
                return 0;

            double work = 0;
            foreach (var kv in order.Items)
            {
                string menu = kv.Key;
                int qty = kv.Value;

                double perCup = LearnedPrepSec.TryGetValue(menu, out var learned)
                    ? learned
                    : MenuCatalog.GetBasePrepSec(menu);

                work += perCup * qty;
            }

            double overhead = 5.0;

            int cups = 0;
            try { cups = order.TotalCups(); } catch { cups = 1; }
            cups = Math.Max(1, cups);

            int bc = Math.Max(1, baristaCount);
            int po = Math.Max(1, pendingOrders);

            double effectiveWorkers = (double)bc / po;
            if (effectiveWorkers < 1.0) effectiveWorkers = 1.0;
            if (effectiveWorkers > bc) effectiveWorkers = bc;

            double p = Math.Min(effectiveWorkers, cups);

            double denom = 1.0 + 0.5 * (p - 1.0);
            if (denom < 1.0) denom = 1.0;

            double adjusted = overhead + (work / denom);
            return Math.Max(0, adjusted);
        }

        private static double EstimateQueueMakespanSec(int baristaCount, Func<Order, double> orderWorkSec)
        {
            int bc = Math.Max(1, baristaCount);

            var pending = OrderQueue.Where(o => o != null && !o.IsCompleted).ToList();
            if (pending.Count == 0) return 0;

            double[] loads = new double[bc];

            foreach (var order in pending)
            {
                double w = Math.Max(0, orderWorkSec(order));

                int bestIdx = 0;
                double bestLoad = loads[0];
                for (int i = 1; i < loads.Length; i++)
                {
                    if (loads[i] < bestLoad)
                    {
                        bestLoad = loads[i];
                        bestIdx = i;
                    }
                }

                loads[bestIdx] += w;
            }

            double max = loads[0];
            for (int i = 1; i < loads.Length; i++)
                if (loads[i] > max) max = loads[i];

            return Math.Max(0, max);
        }

        public static double EstimateQueueWaitSecRuleBased()
        {
            var pending = OrderQueue.Where(o => o != null && !o.IsCompleted).ToList();
            int pendingCount = Math.Max(1, pending.Count);

            return EstimateQueueMakespanSec(
                BaristaCount,
                order => EstimateOrderWorkSecWithWorkers(order, BaristaCount, pendingCount)
            );
        }

        public static double EstimateQueueWaitSecWithMLFallback()
        {
            try
            {
                if (MLModelService.TryLoadModel())
                {
                    return MLModelService.PredictQueueWaitSec(
                        OrderQueue,
                        BaristaCount,
                        order => EstimateOrderWorkSec(order)
                    );
                }
            }
            catch
            {
            }

            return EstimateQueueWaitSecRuleBased();
        }

        public static void LearnFromCompletedOrder(Order order, double actualTotalSec, double alpha = 0.2)
        {
            if (order == null) return;
            if (actualTotalSec <= 0) return;
            if (order.Items.Count == 0) return;

            int queueLenBefore = OrderQueue.Count;
            int cupsInOrder = order.TotalCups();

            double predOrderWorkSec = 0;
            foreach (var kv in order.Items)
            {
                string menu = kv.Key;
                int qty = kv.Value;

                double perCup = LearnedPrepSec.TryGetValue(menu, out var learned)
                    ? learned
                    : MenuCatalog.GetBasePrepSec(menu);

                predOrderWorkSec += perCup * qty;
            }
            predOrderWorkSec += 5.0;

            double predQueueWaitSec = 0;
            foreach (var q in OrderQueue)
            {
                if (q.IsCompleted) continue;

                foreach (var kv in q.Items)
                {
                    double perCup = LearnedPrepSec.TryGetValue(kv.Key, out var learned)
                        ? learned
                        : MenuCatalog.GetBasePrepSec(kv.Key);

                    predQueueWaitSec += perCup * kv.Value;
                }
                predQueueWaitSec += 5.0;
            }
            predQueueWaitSec /= Math.Max(1, BaristaCount);

            double totalWeight = 0;
            foreach (var kv in order.Items)
            {
                string menu = kv.Key;
                int qty = kv.Value;

                double w = (LearnedPrepSec.TryGetValue(menu, out var learned) ? learned : MenuCatalog.GetBasePrepSec(menu));
                totalWeight += w * qty;
            }
            if (totalWeight <= 0) return;

            foreach (var kv in order.Items)
            {
                string menu = kv.Key;
                int qty = kv.Value;

                double w = (LearnedPrepSec.TryGetValue(menu, out var learned) ? learned : MenuCatalog.GetBasePrepSec(menu));
                double share = (w * qty) / totalWeight;

                double menuTotal = actualTotalSec * share;
                double perCup = menuTotal / Math.Max(1, qty);

                UpdateLearnedPrep(menu, perCup, alpha);
            }

            SaveLearning();

            var rec = new MLLogRecord
            {
                Timestamp = DateTime.Now,
                BaristaCount = BaristaCount,
                QueueLenBefore = queueLenBefore,
                CupsInOrder = cupsInOrder,
                Items = order.Items.ToDictionary(k => k.Key, v => v.Value),
                PredOrderWorkSec = predOrderWorkSec,
                PredQueueWaitSec = predQueueWaitSec,
                ActualOrderSec = actualTotalSec
            };
            AppendMLLog(rec);

            NotifyChanged();
        }
    }
}
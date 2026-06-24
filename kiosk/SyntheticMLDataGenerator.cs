using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace kiosk
{
    public static class SyntheticMLDataGenerator
    {
        private static readonly Random rng = new Random();

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = false,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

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
            public bool IsSynthetic { get; set; } = true;
        }

        public static void Generate(int n, bool overwrite = true, string fileName = "ml_training_data_synth.jsonl")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

            if (overwrite && File.Exists(path))
                File.Delete(path);

            var menus = MenuCatalog.AllMenus().ToList();
            if (menus.Count == 0)
                throw new Exception("MenuCatalog에 메뉴가 없습니다.");

            var sb = new System.Text.StringBuilder(capacity: n * 220);

            for (int i = 0; i < n; i++)
            {
                var rec = MakeOneRecord(menus);
                sb.AppendLine(JsonSerializer.Serialize(rec, JsonOptions));
            }

            File.WriteAllText(path, sb.ToString());
        }

        private static MLLogRecord MakeOneRecord(List<string> menus)
        {
            int barista = WeightedChoice(new[] { 1, 2, 3, 4, 6, 8, 10 }, new[] { 0.22, 0.22, 0.20, 0.16, 0.10, 0.06, 0.04 });

            int queueLen = WeightedChoice(
                new[] { 1, 2, 3, 4, 5, 6, 8, 10, 12 },
                new[] { 0.16, 0.18, 0.16, 0.14, 0.10, 0.08, 0.08, 0.06, 0.04 }
            );

            int cups = WeightedChoice(
                Enumerable.Range(1, 120).ToArray(),
                MakeCupsWeights(120)
            );

            var items = MakeItems(menus, cups);

            double predOrder = items.Sum(kv => MenuCatalog.GetBasePrepSec(kv.Key) * kv.Value);
            predOrder += 5.0;

            double predQueue = MakeQueueWaitSec(menus, queueLen, barista);

            double actual = MakeActualSec(items, barista, queueLen);

            return new MLLogRecord
            {
                Timestamp = RandomTimeInLastDays(10),
                BaristaCount = barista,
                QueueLenBefore = queueLen,
                CupsInOrder = cups,
                Items = items,
                PredOrderWorkSec = Round1(predOrder),
                PredQueueWaitSec = Round1(predQueue),
                ActualOrderSec = Round1(actual),
                IsSynthetic = true
            };
        }

        private static double[] MakeCupsWeights(int maxCups)
        {
            double[] w = new double[maxCups];

            for (int i = 1; i <= maxCups; i++)
            {
                if (i <= 3) w[i - 1] = 0.090;
                else if (i <= 7) w[i - 1] = 0.055;
                else if (i <= 12) w[i - 1] = 0.035;
                else if (i <= 20) w[i - 1] = 0.020;
                else if (i <= 40) w[i - 1] = 0.012;
                else if (i <= 80) w[i - 1] = 0.006;
                else w[i - 1] = 0.003;
            }

            double sum = w.Sum();
            for (int i = 0; i < w.Length; i++) w[i] /= sum;
            return w;
        }

        private static Dictionary<string, int> MakeItems(List<string> menus, int cups)
        {
            int kinds = WeightedChoice(new[] { 1, 2, 3, 4 }, new[] { 0.60, 0.24, 0.12, 0.04 });

            var chosen = menus.OrderBy(_ => rng.Next()).Take(kinds).ToList();

            var items = chosen.ToDictionary(m => m, _ => 0);
            for (int i = 0; i < cups; i++)
            {
                string pick = chosen[rng.Next(chosen.Count)];
                items[pick]++;
            }

            return items.Where(kv => kv.Value > 0).ToDictionary(k => k.Key, v => v.Value);
        }

        private static double MakeQueueWaitSec(List<string> menus, int queueLenBefore, int barista)
        {
            if (queueLenBefore <= 1 && rng.NextDouble() < 0.80)
                return 0;

            int frontOrders = Math.Max(0, queueLenBefore - 1);
            double sumFront = 0;

            for (int i = 0; i < frontOrders; i++)
            {
                int cups = WeightedChoice(
                    Enumerable.Range(1, 40).ToArray(),
                    MakeCupsWeights(40)
                );

                var items = MakeItems(menus, cups);
                double work = items.Sum(kv => MenuCatalog.GetBasePrepSec(kv.Key) * kv.Value);
                work += 5.0;

                sumFront += work;
            }

            return Math.Max(0, sumFront / Math.Max(1, barista));
        }

        private static double MakeActualSec(Dictionary<string, int> items, int barista, int queueLenBefore)
        {
            double overhead = 5.0;

            double work = items.Sum(kv => MenuCatalog.GetBasePrepSec(kv.Key) * kv.Value);

            int cups = items.Values.Sum();
            int kinds = items.Count;

            double batchFactor = 1.00 - 0.06 * Math.Log(Math.Max(1, cups));
            batchFactor = Clamp(batchFactor, 0.70, 1.00);

            double mixPenalty = 1.0 + 0.03 * (kinds - 1);

            double workEff = work * batchFactor * mixPenalty;

            double noise = 0.90 + rng.NextDouble() * 0.20;
            workEff *= noise;

            int bc = Math.Max(1, barista);
            int qlen = Math.Max(1, queueLenBefore);

            double effectiveWorkers = (double)bc / qlen;
            if (effectiveWorkers < 1.0) effectiveWorkers = 1.0;
            if (effectiveWorkers > bc) effectiveWorkers = bc;

            double p = Math.Min(effectiveWorkers, Math.Max(1, cups));

            double denom = 1.0 + 0.5 * (p - 1.0);
            if (denom < 1.0) denom = 1.0;

            double total = overhead + (workEff / denom);

            return Math.Max(10, total);
        }

        private static int WeightedChoice(int[] values, double[] weights)
        {
            double r = rng.NextDouble();
            double acc = 0;
            for (int i = 0; i < values.Length; i++)
            {
                acc += weights[i];
                if (r <= acc) return values[i];
            }
            return values[^1];
        }

        private static double Clamp(double x, double lo, double hi) => Math.Min(hi, Math.Max(lo, x));
        private static double Round1(double x) => Math.Round(x, 3);

        private static DateTime RandomTimeInLastDays(int days)
        {
            int minutes = rng.Next(0, days * 24 * 60);
            return DateTime.Now.AddMinutes(-minutes);
        }
    }
}
using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace kiosk
{
    public static class MLModelService
    {
        private static readonly MLContext ml = new MLContext(seed: 42);

        private static ITransformer? model;
        private static PredictionEngine<MLTrainingRow, MLPrediction>? engine;

        public static string ModelPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ml_model.zip");

        public static string RealDataPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ml_training_data.jsonl");

        public static string SynthDataPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ml_training_data_synth.jsonl");

        private static string MetaPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ml_model_meta.json");

        private class ModelMeta
        {
            public DateTime TrainedAt { get; set; } = DateTime.Now;
            public float MaxCupsInTraining { get; set; }
            public float MaxPredOrderWorkSec { get; set; }
        }

        private static ModelMeta? meta;

        public static bool TryLoadModel()
        {
            try
            {
                if (!File.Exists(ModelPath))
                    return false;

                DataViewSchema schema;
                model = ml.Model.Load(ModelPath, out schema);
                engine = ml.Model.CreatePredictionEngine<MLTrainingRow, MLPrediction>(model);

                meta = null;
                try
                {
                    if (File.Exists(MetaPath))
                    {
                        string m = File.ReadAllText(MetaPath);
                        meta = JsonSerializer.Deserialize<ModelMeta>(m);
                    }
                }
                catch
                {
                    meta = null;
                }

                return true;
            }
            catch
            {
                model = null;
                engine = null;
                meta = null;
                return false;
            }
        }

        public static List<MLTrainingRow> LoadRowsFromJsonl(bool includeSynth = true, bool includeReal = true)
        {
            var rows = new List<MLTrainingRow>();

            if (includeReal && File.Exists(RealDataPath))
                rows.AddRange(ReadJsonl(RealDataPath));

            if (includeSynth && File.Exists(SynthDataPath))
                rows.AddRange(ReadJsonl(SynthDataPath));

            rows = rows.Where(r => r.ActualOrderSec > 0 && r.CupsInOrder >= 1).ToList();
            return rows;
        }

        private static IEnumerable<MLTrainingRow> ReadJsonl(string path)
        {
            foreach (var line in File.ReadLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                MLTrainingRow? row = null;
                try
                {
                    row = ParseOneLine(line);
                }
                catch
                {
                }

                if (row != null)
                    yield return row;
            }
        }

        private static double NormalizeToOneBaristaEquivalent(double actualSec, int baristaCount, int queueLenBefore, int cupsInOrder)
        {
            double overhead = 5.0;

            int bc = Math.Max(1, baristaCount);
            int qlen = Math.Max(1, queueLenBefore);
            int cups = Math.Max(1, cupsInOrder);

            double effectiveWorkers = (double)bc / qlen;
            if (effectiveWorkers < 1.0) effectiveWorkers = 1.0;
            if (effectiveWorkers > bc) effectiveWorkers = bc;

            double p = Math.Min(effectiveWorkers, cups);

            double denom = 1.0 + 0.5 * (p - 1.0);
            if (denom < 1.0) denom = 1.0;

            double workPart = Math.Max(0.0, actualSec - overhead);
            double oneBarista = overhead + (workPart * denom);

            return Math.Max(1.0, oneBarista);
        }

        private static double ApplyWorkersToOneBarista(double oneBaristaSec, int baristaCount, int pendingOrders, int cupsInOrder)
        {
            double overhead = 5.0;

            int bc = Math.Max(1, baristaCount);
            int po = Math.Max(1, pendingOrders);
            int cups = Math.Max(1, cupsInOrder);

            double effectiveWorkers = (double)bc / po;
            if (effectiveWorkers < 1.0) effectiveWorkers = 1.0;
            if (effectiveWorkers > bc) effectiveWorkers = bc;

            double p = Math.Min(effectiveWorkers, cups);

            double denom = 1.0 + 0.5 * (p - 1.0);
            if (denom < 1.0) denom = 1.0;

            double workPart = Math.Max(0.0, oneBaristaSec - overhead);
            double adjusted = overhead + (workPart / denom);

            return Math.Max(1.0, adjusted);
        }

        private static MLTrainingRow ParseOneLine(string jsonLine)
        {
            using var doc = JsonDocument.Parse(jsonLine);
            var root = doc.RootElement;

            float barista = root.GetProperty("BaristaCount").GetSingle();
            float qlen = root.GetProperty("QueueLenBefore").GetSingle();
            float cups = root.GetProperty("CupsInOrder").GetSingle();
            float predOrder = root.GetProperty("PredOrderWorkSec").GetSingle();
            float predWait = root.GetProperty("PredQueueWaitSec").GetSingle();
            float actual = root.GetProperty("ActualOrderSec").GetSingle();

            int bc = Math.Max(1, (int)Math.Round(barista));
            int ql = Math.Max(1, (int)Math.Round(qlen));
            int cp = Math.Max(1, (int)Math.Round(cups));

            double actualOne = NormalizeToOneBaristaEquivalent(actual, bc, ql, cp);

            var row = new MLTrainingRow
            {
                BaristaCount = 1,
                QueueLenBefore = qlen,
                CupsInOrder = cups,
                PredOrderWorkSec = predOrder,
                PredQueueWaitSec = predWait,
                ActualOrderSec = (float)actualOne
            };

            if (root.TryGetProperty("Items", out var itemsElem) && itemsElem.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in itemsElem.EnumerateObject())
                {
                    string menu = prop.Name;
                    int qty = prop.Value.GetInt32();
                    ApplyMenuQty(row, menu, qty);
                }
            }

            return row;
        }

        private static void ApplyMenuQty(MLTrainingRow row, string menu, int qty)
        {
            switch (menu)
            {
                case "아메리카노": row.Qty_Americano += qty; break;
                case "카푸치노": row.Qty_Cappuccino += qty; break;
                case "프라푸치노": row.Qty_Frappe += qty; break;
                case "카라멜 마끼야또": row.Qty_CaramelMacchiato += qty; break;
                case "에스프레소": row.Qty_Espresso += qty; break;
                case "바닐라 라떼": row.Qty_VanillaLatte += qty; break;
                case "밀크티": row.Qty_MilkTea += qty; break;
                case "녹차": row.Qty_GreenTea += qty; break;
                case "스트로베리티": row.Qty_StrawberryTea += qty; break;
                case "자스민차": row.Qty_JasmineTea += qty; break;
                case "페퍼민트티": row.Qty_PeppermintTea += qty; break;
                case "유자차": row.Qty_CitronTea += qty; break;
                case "레몬티": row.Qty_LemonTea += qty; break;
                case "레몬 아이스티": row.Qty_LemonIceTea += qty; break;
                case "미숫가루": row.Qty_Garu += qty; break;
                case "밀크티 라떼": row.Qty_MilkTeaLatte += qty; break;
                case "말차라떼": row.Qty_MalchaLatte += qty; break;
                case "초코라떼": row.Qty_ChocoLatte += qty; break;
                case "딸기라떼": row.Qty_StrawLatte += qty; break;
                default:
                    break;
            }
        }

        public static string TrainAndSaveModel(bool includeSynth = true, bool includeReal = true)
        {
            var rows = LoadRowsFromJsonl(includeSynth, includeReal);

            if (rows.Count < 30)
                return $"학습 데이터가 너무 적습니다. 현재 {rows.Count}개";

            var data = ml.Data.LoadFromEnumerable(rows);

            var split = ml.Data.TrainTestSplit(data, testFraction: 0.2);

            string[] featureCols = new[]
            {
                nameof(MLTrainingRow.CupsInOrder),
                nameof(MLTrainingRow.PredOrderWorkSec),

                nameof(MLTrainingRow.Qty_Americano),
                nameof(MLTrainingRow.Qty_Cappuccino),
                nameof(MLTrainingRow.Qty_Frappe),
                nameof(MLTrainingRow.Qty_CaramelMacchiato),
                nameof(MLTrainingRow.Qty_Espresso),
                nameof(MLTrainingRow.Qty_VanillaLatte),
                nameof(MLTrainingRow.Qty_MilkTea),
                nameof(MLTrainingRow.Qty_GreenTea),
                nameof(MLTrainingRow.Qty_StrawberryTea),
                nameof(MLTrainingRow.Qty_JasmineTea),
                nameof(MLTrainingRow.Qty_PeppermintTea),
                nameof(MLTrainingRow.Qty_CitronTea),
                nameof(MLTrainingRow.Qty_LemonTea),
                nameof(MLTrainingRow.Qty_LemonIceTea),
                nameof(MLTrainingRow.Qty_Garu),
                nameof(MLTrainingRow.Qty_MilkTeaLatte),
                nameof(MLTrainingRow.Qty_MalchaLatte),
                nameof(MLTrainingRow.Qty_ChocoLatte),
                nameof(MLTrainingRow.Qty_StrawLatte),
            };

            var pipeline =
                ml.Transforms.Concatenate("Features", featureCols)
                .Append(ml.Transforms.NormalizeMinMax("Features"))
                .Append(ml.Regression.Trainers.FastTree(
                    labelColumnName: nameof(MLTrainingRow.ActualOrderSec),
                    featureColumnName: "Features",
                    numberOfTrees: 450,
                    learningRate: 0.07,
                    minimumExampleCountPerLeaf: 5
                ));

            model = pipeline.Fit(split.TrainSet);

            var pred = model.Transform(split.TestSet);
            var metrics = ml.Regression.Evaluate(pred, labelColumnName: nameof(MLTrainingRow.ActualOrderSec));

            ml.Model.Save(model, data.Schema, ModelPath);

            engine = ml.Model.CreatePredictionEngine<MLTrainingRow, MLPrediction>(model);

            meta = new ModelMeta
            {
                TrainedAt = DateTime.Now,
                MaxCupsInTraining = rows.Max(r => r.CupsInOrder),
                MaxPredOrderWorkSec = rows.Max(r => r.PredOrderWorkSec)
            };
            try
            {
                File.WriteAllText(MetaPath, JsonSerializer.Serialize(meta, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
            }

            return $"학습 완료! 데이터={rows.Count}개 | R2={metrics.RSquared:0.###} | RMSE={metrics.RootMeanSquaredError:0.###}초 | MAE={metrics.MeanAbsoluteError:0.###}초\n저장: {ModelPath}";
        }

        private static bool IsOutOfTrainingRange(MLTrainingRow row)
        {
            if (meta == null) return false;

            float maxCups = Math.Max(1, meta.MaxCupsInTraining);
            float maxPred = Math.Max(1, meta.MaxPredOrderWorkSec);

            if (row.CupsInOrder > maxCups * 1.25f) return true;
            if (row.PredOrderWorkSec > maxPred * 1.25f) return true;

            return false;
        }

        public static double PredictOrderSec(MLTrainingRow row)
        {
            if (engine == null)
            {
                if (!TryLoadModel())
                    throw new Exception("ML 모델이 없습니다. 먼저 학습하세요.");
            }

            if (IsOutOfTrainingRange(row))
                throw new Exception("입력(잔 수/작업량)이 학습 범위를 크게 초과했습니다.");

            var p = engine!.Predict(row);
            return Math.Max(1.0, p.Score);
        }

        public static double PredictQueueWaitSec(List<Order> queue, int baristaCount, Func<Order, double> ewmaPredOrderWorkSec)
        {
            if (queue == null || queue.Count == 0) return 0;

            int bc = Math.Max(1, baristaCount);

            var pending = queue.Where(o => o != null && !o.IsCompleted).ToList();
            if (pending.Count == 0) return 0;

            int pendingOrders = Math.Max(1, pending.Count);

            double[] loads = new double[bc];

            foreach (var order in pending)
            {
                var row = BuildRowFromOrder(order, baristaCount, queueLenBefore: queue.Count, ewmaPredOrderWorkSec(order));
                double oneBarista = PredictOrderSec(row);

                int cups = 1;
                try { cups = order.TotalCups(); } catch { cups = 1; }
                cups = Math.Max(1, cups);

                double adjusted = ApplyWorkersToOneBarista(oneBarista, bc, pendingOrders, cups);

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

                loads[bestIdx] += Math.Max(0, adjusted);
            }

            double max = loads[0];
            for (int i = 1; i < loads.Length; i++)
                if (loads[i] > max) max = loads[i];

            return Math.Max(0, max);
        }

        public static MLTrainingRow BuildRowFromOrder(Order order, int baristaCount, int queueLenBefore, double predOrderWorkSec)
        {
            var row = new MLTrainingRow
            {
                BaristaCount = 1,
                QueueLenBefore = queueLenBefore,
                CupsInOrder = order.TotalCups(),
                PredOrderWorkSec = (float)predOrderWorkSec,
                PredQueueWaitSec = 0,
                ActualOrderSec = 0
            };

            foreach (var kv in order.Items)
            {
                ApplyMenuQty(row, kv.Key, kv.Value);
            }
            return row;
        }
    }
}
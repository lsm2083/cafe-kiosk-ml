using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace kiosk
{
    public static class MenuCatalog
    {
        private static bool _loaded;
        private static readonly object _lock = new object();

        private static string FilePath
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "kiosk"
                );
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "menu.json");
            }
        }

        public static Dictionary<string, int> Price { get; private set; } = new Dictionary<string, int>();
        public static Dictionary<string, double> BasePrepSec { get; private set; } = new Dictionary<string, double>();

        public static event Action? PricesChanged;

        static MenuCatalog()
        {
            LoadDefaults();
        }

        public static void EnsureLoaded()
        {
            lock (_lock)
            {
                if (_loaded) return;

                LoadDefaults();

                if (File.Exists(FilePath))
                {
                    try
                    {
                        string json = File.ReadAllText(FilePath);
                        var data = JsonSerializer.Deserialize<MenuData>(json);

                        if (data != null)
                        {
                            foreach (var kv in data.Price)
                            {
                                if (string.IsNullOrWhiteSpace(kv.Key)) continue;
                                if (kv.Value <= 0) continue;
                                Price[kv.Key] = kv.Value;
                            }

                            foreach (var kv in data.BasePrepSec)
                            {
                                if (string.IsNullOrWhiteSpace(kv.Key)) continue;
                                if (kv.Value <= 0) continue;
                                BasePrepSec[kv.Key] = kv.Value;
                            }
                        }
                    }
                    catch
                    {
                        LoadDefaults();
                        TryWriteFile();
                    }
                }
                else
                {
                    TryWriteFile();
                }

                _loaded = true;
            }
        }

        public static int GetPrice(string menu)
        {
            EnsureLoaded();
            return Price.TryGetValue(menu, out int p) ? p : 0;
        }

        public static double GetBasePrepSec(string menu)
        {
            EnsureLoaded();
            return BasePrepSec.TryGetValue(menu, out double t) ? t : 90;
        }

        public static IEnumerable<string> AllMenus()
        {
            EnsureLoaded();
            return BasePrepSec.Keys;
        }

        public static void SetPrices(Dictionary<string, int> newPrices)
        {
            EnsureLoaded();

            foreach (var kv in newPrices)
            {
                if (string.IsNullOrWhiteSpace(kv.Key)) continue;
                if (kv.Value <= 0) continue;
                Price[kv.Key] = kv.Value;
            }

            Save();
            PricesChanged?.Invoke();
        }

        public static void Save()
        {
            lock (_lock)
            {
                if (!_loaded)
                {
                    LoadDefaults();
                    _loaded = true;
                }

                TryWriteFile();
            }
        }

        private static void TryWriteFile()
        {
            try
            {
                var data = new MenuData
                {
                    Price = new Dictionary<string, int>(Price),
                    BasePrepSec = new Dictionary<string, double>(BasePrepSec)
                };

                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch
            {
            }
        }

        private static void LoadDefaults()
        {
            Price = new Dictionary<string, int>
            {
                { "아메리카노", 3000 },
                { "카푸치노", 3000 },
                { "프라푸치노", 3000 },
                { "카라멜 마끼야또", 3000 },
                { "에스프레소", 3000 },
                { "바닐라 라떼", 3000 },
                { "밀크티", 3000 },
                { "녹차", 3000 },
                { "스트로베리티", 3000 },
                { "자스민차", 3000 },
                { "페퍼민트티", 3000 },
                { "유자차", 3000 },
                { "레몬티", 3000 },
                { "레몬 아이스티", 4500 },
                { "미숫가루", 4500 },
                { "밀크티 라떼", 4500 },
                { "말차라떼", 5000 },
                { "초코라떼", 5000 },
                { "딸기라떼", 5500 },
            };

            BasePrepSec = new Dictionary<string, double>
            {
                { "아메리카노", 50 },
                { "카푸치노", 50 },
                { "프라푸치노", 55 },
                { "카라멜 마끼야또", 50 },
                { "에스프레소", 50 },
                { "바닐라 라떼", 60 },
                { "밀크티", 60 },
                { "녹차", 50 },
                { "스트로베리티", 50 },
                { "자스민차", 55 },
                { "페퍼민트티", 55 },
                { "유자차", 60 },
                { "레몬티", 55 },
                { "레몬 아이스티", 50 },
                { "미숫가루", 50 },
                { "밀크티 라떼", 50 },
                { "말차라떼", 50 },
                { "초코라떼", 55 },
                { "딸기라떼", 50 },
            };
        }

        private class MenuData
        {
            public Dictionary<string, int> Price { get; set; } = new();
            public Dictionary<string, double> BasePrepSec { get; set; } = new();
        }
    }
}
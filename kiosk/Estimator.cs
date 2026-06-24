using System;

namespace kiosk
{
    public static class Estimator
    {
        public static double GetMenuPrepSec(string menu)
        {
            if (AppState.LearnedPrepSec.TryGetValue(menu, out double learned))
                return learned;

            return MenuCatalog.GetBasePrepSec(menu);
        }

        public static double GetTotalQueueWorkSec()
        {
            double sum = 0;

            foreach (var order in AppState.OrderQueue)
            {
                // 완료 주문은 제외

                if (order.IsCompleted) continue;

                foreach (var kv in order.Items)
                {
                    sum += GetMenuPrepSec(kv.Key) * kv.Value;
                }

                sum += 5.0; 
            }

            return sum;
        }

        public static double GetEstimatedWaitMinutes()
        {
            int b = Math.Max(1, AppState.BaristaCount);
            double sec = GetTotalQueueWorkSec() / b;
            return sec / 60.0;
        }

        public static string GetWaitTextRange()
        {
            double m = GetEstimatedWaitMinutes();

            int low = (int)Math.Max(0, Math.Round(m * 0.9));
            int high = (int)Math.Max(low, Math.Round(m * 1.1) + 1);

            return $"약 {low}~{high}분";
        }

        public static string GetCongestionText()
        {
            double m = GetEstimatedWaitMinutes();

            if (m < 3) return "한가";
            if (m < 6) return "보통";
            if (m < 10) return "혼잡";
            return "매우 혼잡";
        }
    }
}

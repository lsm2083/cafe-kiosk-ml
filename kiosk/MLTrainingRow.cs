using System;

namespace kiosk
{
    // ML.NET 학습용 고정 스키마(컬럼) - JSONL의 Items(Dictionary)를 메뉴별 수량 컬럼으로 펼침
    public class MLTrainingRow
    {
        // ----- 기본 입력 피처 -----
        public float BaristaCount { get; set; }
        public float QueueLenBefore { get; set; }
        public float CupsInOrder { get; set; }
        public float PredOrderWorkSec { get; set; }
        public float PredQueueWaitSec { get; set; }

        // ----- 메뉴별 수량(13개) -----
        public float Qty_Americano { get; set; }      // 아메리카노
        public float Qty_Cappuccino { get; set; }     // 카푸치노
        public float Qty_Frappe { get; set; }         // 프라푸치노
        public float Qty_CaramelMacchiato { get; set; } // 카라멜 마끼야또
        public float Qty_Espresso { get; set; }       // 에스프레소
        public float Qty_VanillaLatte { get; set; }   // 바닐라 라떼
        public float Qty_MilkTea { get; set; }        // 밀크티
        public float Qty_GreenTea { get; set; }       // 녹차
        public float Qty_StrawberryTea { get; set; }  // 스트로베리티
        public float Qty_JasmineTea { get; set; }     // 자스민차
        public float Qty_PeppermintTea { get; set; }  // 페퍼민트티
        public float Qty_CitronTea { get; set; }      // 유자차
        public float Qty_LemonTea { get; set; }       // 레몬티
        public float Qty_LemonIceTea { get; set; }       // 레몬아이스티
        public float Qty_Garu { get; set; } //미숫가루
        public float Qty_MilkTeaLatte { get; set; } //밀크티 라떼
        public float Qty_MalchaLatte { get; set; } //말차 라떼
        public float Qty_ChocoLatte { get; set; } //초코라떼
        public float Qty_StrawLatte { get; set; } //딸기라떼




     
        public float ActualOrderSec { get; set; }     // y값 학습데이터
    }

    // 예측 결과 클래스
    public class MLPrediction
    {
        public float Score { get; set; } // 회귀 예측 결과
    }
}

using System;
using System.Data;
using System.Windows.Forms;
namespace kiosk
{
    public partial class KioskMainForm : Form
    {
        public KioskMainForm()
        {
            InitializeComponent();
            AppState.LoadLearning();

            // 상태 변경 이벤트 
            AppState.Changed += OnAppStateChanged;

   
            UpdateCongestionUI();
        }

        private void OnAppStateChanged()
        {
            if (IsDisposed) return;

            // 다른 스레드에서 호출될 가능성 대비
            if (InvokeRequired)
            {
                BeginInvoke(new Action(UpdateCongestionUI));
                return;
            }

            UpdateCongestionUI();
        }

        private void UpdateCongestionUI()
        {

            lblCongestion.Text = $"현재 복잡도: {Estimator.GetCongestionText()}";
            lblWait.Text = $"예상 대기시간: {Estimator.GetWaitTextRange()}";
        }

        // 주문하기
        private void btnOrderStart_Click(object sender, EventArgs e)
        {
            var f = new OrderForm();
            f.Owner = this;  
            f.Show();
            this.Hide();
        }



        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            AppState.Changed -= OnAppStateChanged;
            base.OnFormClosed(e);
        }

        private void btnBarista_Click_1(object sender, EventArgs e)
        {
            using (var f = new BaristaForm())
            {
                f.ShowDialog(this);
            }
        }



        private void KioskMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            AppState.SaveLearning();
        }

        private void btnSample_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void KioskMainForm_Load(object sender, EventArgs e)
        {
            AppState.LoadLearning(); // 앱 시작 시 학습 파라미터 로드
            AppState.Changed += UpdateAIStatus;

            UpdateAIStatus();
        }

        private void UpdateAIStatus()
        {
            // UI 스레드 안전 처리(Changed가 다른 스레드에서 올 수 있어서)
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(UpdateAIStatus));
                return;
            }

            double waitSec = AppState.EstimateQueueWaitSecWithMLFallback();
            int min = (int)Math.Ceiling(waitSec / 60.0);

            lblWait.Text = $"예상 대기시간: 약 {min}분";

            //복잡도 기준
            string level;
            if (min <= 2) level = "여유";
            else if (min <= 6) level = "보통";
            else if (min <= 10) level = "혼잡";
            else level = "매우 혼잡";

            lblCongestion.Text = $"현재 복잡도: {level}";
        }

        private void btn_Admin_Click(object sender, EventArgs e)
        {
            using (var f = new Admin())
            {
                f.ShowDialog(this);
            }
        }
    }
}

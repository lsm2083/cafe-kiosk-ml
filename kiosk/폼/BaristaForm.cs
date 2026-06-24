using System;
using System.Windows.Forms;

namespace kiosk
{
    public partial class BaristaForm : Form
    {
        public BaristaForm()
        {
            InitializeComponent();

            SetupListView();

            
            nudBarista.Minimum = 1;
            nudBarista.Maximum = 10;
            nudBarista.Value = Math.Max(1, AppState.BaristaCount);

            // AppState 변경 감지 하면 화면 자동 갱신
            AppState.Changed += OnAppChanged;

            RefreshQueueView();
        }

        private void SetupListView()
        {
            lvQueue.View = View.Details;
            lvQueue.FullRowSelect = true;
            lvQueue.GridLines = true;

            lvQueue.Columns.Clear();
            lvQueue.Columns.Add("주문ID", 120);
            lvQueue.Columns.Add("메뉴", 320);
            lvQueue.Columns.Add("잔수", 60);
            lvQueue.Columns.Add("주문시간", 120);
            lvQueue.Columns.Add("상태", 320);
        }

        private void OnAppChanged()
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(RefreshQueueView));
                return;
            }

            RefreshQueueView();
        }

        private void RefreshQueueView()
        {
            lvQueue.Items.Clear();

            foreach (var order in AppState.OrderQueue)
            {
                // 주문ID는 짧게 표시
                string idShort = order.OrderId.ToString("N").Substring(0, 8);
                string menuSummary = order.MenuSummary();
                string cups = order.TotalCups().ToString();
                string created = order.CreatedAt.ToString("HH:mm:ss");
                string status = order.StatusText();

                var row = new ListViewItem(idShort);
                row.SubItems.Add(menuSummary);
                row.SubItems.Add(cups);
                row.SubItems.Add(created);
                row.SubItems.Add(status);

                // 선택된 행에서 실제 Order 객체 접근할 수 있게 Tag에 저장
                row.Tag = order;

                lvQueue.Items.Add(row);
            }

            lblBarista.Text = $"바리스타 수: {AppState.BaristaCount}명";
        }

        private Order GetSelectedOrder()
        {
            if (lvQueue.SelectedItems.Count == 0) return null;
            return lvQueue.SelectedItems[0].Tag as Order;
        }

        // 제조 시작
        private void btnStart_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("먼저 주문을 선택하세요.");
                return;
            }

            if (order.IsCompleted)
            {
                MessageBox.Show("이미 완료된 주문입니다.");
                return;
            }

            if (order.StartedAt.HasValue)
            {
                MessageBox.Show("이미 제조 시작된 주문입니다.");
                return;
            }

            order.StartedAt = DateTime.Now;
            AppState.NotifyChanged();
        }

        // 제조 완료 + AI 학습 + 대기열 제거
        // 추후에 머신러닝도 적용해서 비교예정
        private void btnComplete_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("먼저 주문을 선택하세요.");
                return;
            }

            if (order.IsCompleted)
            {
                MessageBox.Show("이미 완료된 주문입니다.");
                return;
            }

            if (!order.StartedAt.HasValue)
            {
                MessageBox.Show("먼저 '제조 시작'을 눌러주세요.");
                return;
            }

            order.CompletedAt = DateTime.Now;
            double actualSec = (order.CompletedAt.Value - order.StartedAt.Value).TotalSeconds;

            //메뉴별 평균 제조시간 학습(규칙기반AI, 비율 배분)
            AppState.LearnFromCompletedOrder(order, actualSec, alpha: 0.2);

            //완료된 주문은 대기열에서 제거
            AppState.RemoveOrder(order);

            MessageBox.Show($"제조 완료! (실제 소요: {actualSec:0}초)\nAI가 제조시간을 학습했습니다.");
        }

        // 주문 제거
        private void btnRemove_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("먼저 주문을 선택하세요.");
                return;
            }

            var result = MessageBox.Show("선택한 주문을 대기열에서 제거할까요?", "확인",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                AppState.RemoveOrder(order);
        }

        // 닫기
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // 바리스타 수 변경시 예측 대기시간 즉시 반영
        private void nudBarista_ValueChanged(object sender, EventArgs e)
        {
            AppState.SetBaristaCount((int)nudBarista.Value);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            AppState.Changed -= OnAppChanged;
            base.OnFormClosed(e);
        }

        private void BaristaForm_Load(object sender, EventArgs e)
        {
            lvQueue.View = View.Details;
            lvQueue.FullRowSelect = true;
            lvQueue.GridLines = true;

            lvQueue.Columns.Clear();
            lvQueue.Columns.Add("주문ID", 80);
            lvQueue.Columns.Add("메뉴", 120);
            lvQueue.Columns.Add("잔수", 60);
            lvQueue.Columns.Add("주문시간", 120);
            lvQueue.Columns.Add("상태", 120);
        }

        private void lvQueue_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

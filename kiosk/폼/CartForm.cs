using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace kiosk
{
    public partial class CartForm : Form
    {

        private Dictionary<string, (int qty, int price)> cart;

        public CartForm()
        {
            InitializeComponent();

            
            cart = new Dictionary<string, (int qty, int price)>();

            SetupCartListView();
            RefreshCartView();
        }

        public CartForm(Dictionary<string, (int qty, int price)> cart)
        {
            InitializeComponent();

            this.cart = cart ?? new Dictionary<string, (int qty, int price)>();

            SetupCartListView();
            RefreshCartView();
        }

        private void SetupCartListView()
        {
            lvCart.View = View.Details;
            lvCart.FullRowSelect = true;
            lvCart.GridLines = true;

            if (lvCart.Columns.Count == 0)
            {
                lvCart.Columns.Add("메뉴", 260);
                lvCart.Columns.Add("수량", 80);
                lvCart.Columns.Add("금액", 160);
            }
        }

        /// 현재 cart딕셔너리를 AppState.CartItems로 동기화
        /// Form1이 AI 예측시간과 복잡도를 계산할 수 있게 연결해주는 역할
        private void SyncCartToAppState()
        {
          
            AppState.ClearCart();

            foreach (var kv in cart)
            {
                string menu = kv.Key;
                int qty = kv.Value.qty;
                if (qty > 0)
                    AppState.AddToCart(menu, qty);
            }
        }

        private void RefreshCartView()
        {
            lvCart.Items.Clear();

            int sum = 0;

            foreach (var kv in cart)
            {
                string name = kv.Key;
                int qty = kv.Value.qty;
                int price = kv.Value.price;

                int total = qty * price;
                sum += total;

                var row = new ListViewItem(name);
                row.SubItems.Add(qty.ToString());
                row.SubItems.Add(total.ToString("N0") + "원");
                lvCart.Items.Add(row);
            }

            // CartForm 총금액 라벨
            lblTotal.Text = "총금액: " + sum.ToString("N0") + "원";

            // 버튼 활성/비활성 음료 선택안하면 활성화 안됨
            btnPay.Enabled = cart.Count > 0;
            btnClear.Enabled = cart.Count > 0;
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("장바구니가 비어있습니다.", "안내",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //  결제 직전: AppState에 장바구니 동기화
            SyncCartToAppState();

            //  결제 -> 주문대기열에 추가 (Form1의 AI 복잡도랑 대기시간이 증가)
            bool ok = AppState.PayCartAndEnqueueOrder();
            if (ok)
            {
                MessageBox.Show("결제가 완료되었습니다!", "완료",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                //주문폼이랑 장바구니폼 동기화
                cart.Clear();
                RefreshCartView();
            }
            else
            {
                MessageBox.Show("결제 실패(장바구니 비어있음).", "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            cart.Clear(); //장바구니 비우기

            //  AppState도 비우기 Form1 화면이 바로 갱신됨
            AppState.ClearCart();

            RefreshCartView();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
                this.Owner.Show();

            this.Close();
        }

        
    }
}

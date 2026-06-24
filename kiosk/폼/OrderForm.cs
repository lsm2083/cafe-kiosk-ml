using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace kiosk
{
    public partial class OrderForm : Form
    {
        private readonly Dictionary<string, (int qty, int price)> cart
            = new Dictionary<string, (int qty, int price)>();

        public OrderForm()
        {
            InitializeComponent();

            MenuCatalog.EnsureLoaded();
            ApplyPricesToLabels();

            MenuCatalog.PricesChanged += OnPricesChanged;

            cart.Clear();
            RefreshOrderCartView();
            AppState.ClearCart();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            MenuCatalog.PricesChanged -= OnPricesChanged;
            base.OnFormClosed(e);
        }

        private void OnPricesChanged()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(OnPricesChanged));
                return;
            }

            ApplyPricesToLabels();

            var keys = new List<string>(cart.Keys);
            foreach (var k in keys)
            {
                var item = cart[k];
                cart[k] = (item.qty, MenuCatalog.GetPrice(k));
            }

            SyncCartToAppState();
            RefreshOrderCartView();
        }

        private void ApplyPricesToLabels()
        {
            lb_America.Text = MenuCatalog.GetPrice("아메리카노").ToString();
            lb_Espreso.Text = MenuCatalog.GetPrice("에스프레소").ToString();
            lb_Capu.Text = MenuCatalog.GetPrice("카푸치노").ToString();
            lb_Maki.Text = MenuCatalog.GetPrice("카라멜 마끼야또").ToString();
            lb_Prapu.Text = MenuCatalog.GetPrice("프라푸치노").ToString();
            lb_Banila.Text = MenuCatalog.GetPrice("바닐라 라떼").ToString();

            lb_MilkTea.Text = MenuCatalog.GetPrice("밀크티").ToString();
            lb_milkLatte.Text = MenuCatalog.GetPrice("밀크티 라떼").ToString();

            lb_GreenTea.Text = MenuCatalog.GetPrice("녹차").ToString();
            lb_StrawBeTea.Text = MenuCatalog.GetPrice("스트로베리티").ToString();
            lb_jasmin.Text = MenuCatalog.GetPrice("자스민차").ToString();
            lb_pMint.Text = MenuCatalog.GetPrice("페퍼민트티").ToString();
            lb_Uza.Text = MenuCatalog.GetPrice("유자차").ToString();
            lb_lemon.Text = MenuCatalog.GetPrice("레몬티").ToString();

            lb_IceTea.Text = MenuCatalog.GetPrice("레몬 아이스티").ToString();
            lb_Garu.Text = MenuCatalog.GetPrice("미숫가루").ToString();
            lb_Malcha.Text = MenuCatalog.GetPrice("말차라떼").ToString();
            lb_Choco.Text = MenuCatalog.GetPrice("초코라떼").ToString();
            lb_StrawLatte.Text = MenuCatalog.GetPrice("딸기라떼").ToString();
        }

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

        private void AddtoCart(string name)
        {
            int price = MenuCatalog.GetPrice(name);

            if (cart.ContainsKey(name))
            {
                var item = cart[name];
                cart[name] = (item.qty + 1, price);
            }
            else
            {
                cart[name] = (1, price);
            }

            SyncCartToAppState();
            RefreshOrderCartView();
        }

        private void RefreshOrderCartView()
        {
            int sum = 0;
            foreach (var kv in cart)
                sum += kv.Value.qty * kv.Value.price;

            lblTotalPrice.Text = "총금액: " + sum.ToString("N0") + "원";
            btnPay.Enabled = cart.Count > 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
                this.Owner.Show();

            this.Close();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("장바구니가 비어있습니다.", "안내", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int sum = 0;
            foreach (var kv in cart)
                sum += kv.Value.qty * kv.Value.price;

            var result = MessageBox.Show(
                $"총금액: {sum:N0}원\n결제하시겠습니까?",
                "결제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            SyncCartToAppState();

            bool ok = AppState.PayCartAndEnqueueOrder();

            if (ok)
            {
                MessageBox.Show("결제가 완료되었습니다!", "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cart.Clear();
                RefreshOrderCartView();
            }
            else
            {
                MessageBox.Show("결제 실패(장바구니 비어있음).", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            SyncCartToAppState();

            var f = new CartForm(cart);
            f.FormClosed += (s, args) =>
            {
                this.Show();
                SyncCartToAppState();
                RefreshOrderCartView();
            };

            f.Show(this);
            this.Hide();
        }

        private void btnAmericano_Click(object sender, EventArgs e)
        {
            AddtoCart("아메리카노");
        }

        private void btnLatte_Click_1(object sender, EventArgs e)
        {
            AddtoCart("카푸치노");
        }

        private void btnFrappe_Click_1(object sender, EventArgs e)
        {
            AddtoCart("프라푸치노");
        }

        private void btnMel_Click_1(object sender, EventArgs e)
        {
            AddtoCart("카라멜 마끼야또");
        }

        private void espreso_Click(object sender, EventArgs e)
        {
            AddtoCart("에스프레소");
        }

        private void banila_Click(object sender, EventArgs e)
        {
            AddtoCart("바닐라 라떼");
        }

        private void MilkTea_Click(object sender, EventArgs e)
        {
            AddtoCart("밀크티");
        }

        private void GreenTea_Click(object sender, EventArgs e)
        {
            AddtoCart("녹차");
        }

        private void StrawBerryTea_Click(object sender, EventArgs e)
        {
            AddtoCart("스트로베리티");
        }

        private void Jasmin_Click(object sender, EventArgs e)
        {
            AddtoCart("자스민차");
        }

        private void Pmint_Click(object sender, EventArgs e)
        {
            AddtoCart("페퍼민트티");
        }

        private void CitronTea_Click(object sender, EventArgs e)
        {
            AddtoCart("유자차");
        }

        private void LemonTea_Click(object sender, EventArgs e)
        {
            AddtoCart("레몬티");
        }

        private void LemonIceTea_Click(object sender, EventArgs e)
        {
            AddtoCart("레몬 아이스티");
        }

        private void Garu_Click(object sender, EventArgs e)
        {
            AddtoCart("미숫가루");
        }

        private void MilkTeaLatte_Click(object sender, EventArgs e)
        {
            AddtoCart("밀크티 라떼");
        }

        private void MalchaLatte_Click(object sender, EventArgs e)
        {
            AddtoCart("말차라떼");
        }

        private void ChocoLatte_Click(object sender, EventArgs e)
        {
            AddtoCart("초코라떼");
        }

        private void StrawLatte_Click(object sender, EventArgs e)
        {
            AddtoCart("딸기라떼");
        }

        
    }
}
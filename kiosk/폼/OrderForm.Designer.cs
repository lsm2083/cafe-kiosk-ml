using kiosk.UI;

namespace kiosk
{
    partial class OrderForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private static readonly Color CardBorderColor = Color.FromArgb(228, 219, 203);
        private static readonly Color NavyText = Color.FromArgb(30, 3, 66);
        private static readonly Color PriceGold = Color.FromArgb(196, 138, 18);

        /// <summary>
        /// Wraps a menu picture/name/price trio into a rounded white "product card".
        /// Pure presentation helper — does not change any field names or click wiring.
        /// </summary>
        private CardPanel BuildMenuCard(PictureBox picture, Label name, Label price, int x, int y)
        {
            var card = new CardPanel
            {
                Location = new Point(x, y),
                Size = new Size(300, 260),
                BackColor = Color.White,
                BorderColor = CardBorderColor,
                BorderThickness = 1,
                CornerRadius = 20
            };

            picture.Location = new Point(35, 14);
            picture.Size = new Size(230, 130);

            name.Location = new Point(10, 150);
            name.Size = new Size(280, 30);
            name.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            name.ForeColor = NavyText;
            name.TextAlign = ContentAlignment.MiddleCenter;
            name.AutoEllipsis = true;

            price.Location = new Point(10, 184);
            price.Size = new Size(280, 34);
            price.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            price.ForeColor = PriceGold;
            price.TextAlign = ContentAlignment.MiddleCenter;

            card.Controls.Add(picture);
            card.Controls.Add(name);
            card.Controls.Add(price);
            return card;
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBack = new RoundedButton();
            lblTotalPrice = new Label();
            pCenter = new Panel();
            btnCart = new RoundedButton();
            btnPay = new RoundedButton();
            tabControl1 = new TabControl();
            menuCategiri = new TabPage();
            lb_Banila = new Label();
            label13 = new Label();
            lb_Prapu = new Label();
            lb_Maki = new Label();
            label11 = new Label();
            label9 = new Label();
            lb_Capu = new Label();
            lb_Espreso = new Label();
            label7 = new Label();
            lb_America = new Label();
            label5 = new Label();
            label2 = new Label();
            banila = new PictureBox();
            btnFrappe = new PictureBox();
            btnLatte = new PictureBox();
            btnMel = new PictureBox();
            espreso = new PictureBox();
            btnAmericano = new PictureBox();
            tabPage2 = new TabPage();
            lb_lemon = new Label();
            label27 = new Label();
            lb_Uza = new Label();
            label25 = new Label();
            lb_pMint = new Label();
            label23 = new Label();
            lb_jasmin = new Label();
            label21 = new Label();
            lb_StrawBeTea = new Label();
            label19 = new Label();
            lb_GreenTea = new Label();
            label17 = new Label();
            lb_MilkTea = new Label();
            label15 = new Label();
            LemonTea = new PictureBox();
            CitronTea = new PictureBox();
            Pmint = new PictureBox();
            Jasmin = new PictureBox();
            StrawBerryTea = new PictureBox();
            GreenTea = new PictureBox();
            MilkTea = new PictureBox();
            tabPage3 = new TabPage();
            lb_StrawLatte = new Label();
            label39 = new Label();
            lb_Choco = new Label();
            label37 = new Label();
            lb_Malcha = new Label();
            label35 = new Label();
            lb_milkLatte = new Label();
            label33 = new Label();
            lb_Garu = new Label();
            label31 = new Label();
            lb_IceTea = new Label();
            label29 = new Label();
            StrawLatte = new PictureBox();
            ChocoLatte = new PictureBox();
            MalchaLatte = new PictureBox();
            MilkTeaLatte = new PictureBox();
            Garu = new PictureBox();
            LemonIceTea = new PictureBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new GradientPanel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)banila).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnFrappe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnLatte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnMel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)espreso).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnAmericano).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LemonTea).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CitronTea).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Pmint).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Jasmin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)StrawBerryTea).BeginInit();
            ((System.ComponentModel.ISupportInitialize)GreenTea).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MilkTea).BeginInit();
            ((System.ComponentModel.ISupportInitialize)StrawLatte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ChocoLatte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MalchaLatte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MilkTeaLatte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Garu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LemonIceTea).BeginInit();
            pCenter.SuspendLayout();
            tabControl1.SuspendLayout();
            menuCategiri.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            //
            // btnBack
            //
            btnBack.BackColor = Color.FromArgb(30, 3, 66);
            btnBack.BorderColor = Color.FromArgb(245, 197, 24);
            btnBack.BorderThickness = 1;
            btnBack.CornerRadius = 18;
            btnBack.HoverColor = Color.FromArgb(50, 23, 86);
            btnBack.Cursor = Cursors.Hand;
            btnBack.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(245, 197, 24);
            btnBack.Location = new Point(20, 19);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(160, 60);
            btnBack.TabIndex = 0;
            btnBack.Text = "뒤로가기";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            //
            // lblTotalPrice
            //
            lblTotalPrice.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
            lblTotalPrice.ForeColor = NavyText;
            lblTotalPrice.Location = new Point(40, 10);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(515, 40);
            lblTotalPrice.TabIndex = 5;
            lblTotalPrice.Text = "총금액: 0원";
            lblTotalPrice.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pCenter
            //
            pCenter.BackColor = Color.FromArgb(250, 245, 235);
            pCenter.Controls.Add(btnCart);
            pCenter.Controls.Add(btnPay);
            pCenter.Controls.Add(lblTotalPrice);
            pCenter.Location = new Point(0, 738);
            pCenter.Name = "pCenter";
            pCenter.Size = new Size(1414, 140);
            pCenter.TabIndex = 6;
            //
            // btnCart
            //
            btnCart.BackColor = Color.FromArgb(58, 21, 94);
            btnCart.Cursor = Cursors.Hand;
            btnCart.CornerRadius = 28;
            btnCart.HoverColor = Color.FromArgb(78, 41, 114);
            btnCart.Font = new Font("맑은 고딕", 18F, FontStyle.Bold);
            btnCart.ForeColor = Color.FromArgb(245, 197, 24);
            btnCart.Location = new Point(818, 50);
            btnCart.Name = "btnCart";
            btnCart.Size = new Size(400, 78);
            btnCart.TabIndex = 7;
            btnCart.Text = "장바구니";
            btnCart.UseVisualStyleBackColor = false;
            btnCart.Click += btnCart_Click;
            //
            // btnPay
            //
            btnPay.BackColor = Color.FromArgb(235, 178, 60);
            btnPay.Cursor = Cursors.Hand;
            btnPay.CornerRadius = 28;
            btnPay.HoverColor = Color.FromArgb(245, 195, 90);
            btnPay.Font = new Font("맑은 고딕", 18F, FontStyle.Bold);
            btnPay.ForeColor = NavyText;
            btnPay.Location = new Point(205, 50);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(400, 78);
            btnPay.TabIndex = 6;
            btnPay.Text = "결제하기";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            //
            // tabControl1
            //
            tabControl1.Anchor = AnchorStyles.Top;
            tabControl1.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            tabControl1.Controls.Add(menuCategiri);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(37, 10);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1340, 620);
            tabControl1.TabIndex = 8;
            //
            // menuCategiri
            //
            menuCategiri.AutoScroll = true;
            menuCategiri.BackColor = Color.FromArgb(250, 245, 235);
            menuCategiri.Padding = new Padding(20);
            menuCategiri.Location = new Point(4, 38);
            menuCategiri.Name = "menuCategiri";
            menuCategiri.Size = new Size(1332, 576);
            menuCategiri.TabIndex = 0;
            menuCategiri.Text = "커피";
            menuCategiri.Controls.Add(BuildMenuCard(btnAmericano, label2, lb_America, 20, 20));
            menuCategiri.Controls.Add(BuildMenuCard(espreso, label5, lb_Espreso, 340, 20));
            menuCategiri.Controls.Add(BuildMenuCard(btnLatte, label7, lb_Capu, 660, 20));
            menuCategiri.Controls.Add(BuildMenuCard(btnMel, label9, lb_Maki, 980, 20));
            menuCategiri.Controls.Add(BuildMenuCard(btnFrappe, label11, lb_Prapu, 20, 296));
            menuCategiri.Controls.Add(BuildMenuCard(banila, label13, lb_Banila, 340, 296));
            //
            // label2 / lb_America (아메리카노)
            //
            label2.Name = "label2";
            label2.Text = "아메리카노";
            lb_America.Name = "lb_America";
            lb_America.Text = "4000원";
            //
            // label5 / lb_Espreso (에스프레소)
            //
            label5.Name = "label5";
            label5.Text = "에스프레소";
            lb_Espreso.Name = "lb_Espreso";
            lb_Espreso.Text = "5500원";
            //
            // label7 / lb_Capu (카푸치노)
            //
            label7.Name = "label7";
            label7.Text = "카푸치노";
            lb_Capu.Name = "lb_Capu";
            lb_Capu.Text = "4500원";
            //
            // label9 / lb_Maki (카라멜마끼야또)
            //
            label9.Name = "label9";
            label9.Text = "카라멜마끼야또";
            lb_Maki.Name = "lb_Maki";
            lb_Maki.Text = "5500원";
            //
            // label11 / lb_Prapu (프라푸치노)
            //
            label11.Name = "label11";
            label11.Text = "프라푸치노";
            lb_Prapu.Name = "lb_Prapu";
            lb_Prapu.Text = "5500원";
            //
            // label13 / lb_Banila (바닐라 라떼)
            //
            label13.Name = "label13";
            label13.Text = "바닐라 라떼";
            lb_Banila.Name = "lb_Banila";
            lb_Banila.Text = "5000원";
            //
            // banila
            //
            banila.Image = Properties.Resources.바닐라라떼;
            banila.Name = "banila";
            banila.SizeMode = PictureBoxSizeMode.Zoom;
            banila.TabIndex = 9;
            banila.TabStop = false;
            banila.Click += banila_Click;
            //
            // btnFrappe
            //
            btnFrappe.Image = Properties.Resources.fra;
            btnFrappe.Name = "btnFrappe";
            btnFrappe.SizeMode = PictureBoxSizeMode.Zoom;
            btnFrappe.TabIndex = 7;
            btnFrappe.TabStop = false;
            btnFrappe.Click += btnFrappe_Click_1;
            //
            // btnLatte
            //
            btnLatte.Image = Properties.Resources.cappuc;
            btnLatte.Name = "btnLatte";
            btnLatte.SizeMode = PictureBoxSizeMode.Zoom;
            btnLatte.TabIndex = 6;
            btnLatte.TabStop = false;
            btnLatte.Click += btnLatte_Click_1;
            //
            // btnMel
            //
            btnMel.Image = Properties.Resources.mel1;
            btnMel.Name = "btnMel";
            btnMel.SizeMode = PictureBoxSizeMode.Zoom;
            btnMel.TabIndex = 8;
            btnMel.TabStop = false;
            btnMel.Click += btnMel_Click_1;
            //
            // espreso
            //
            espreso.Image = Properties.Resources.에스프레소;
            espreso.Name = "espreso";
            espreso.SizeMode = PictureBoxSizeMode.Zoom;
            espreso.TabIndex = 6;
            espreso.TabStop = false;
            espreso.Click += espreso_Click;
            //
            // btnAmericano
            //
            btnAmericano.Image = Properties.Resources.america;
            btnAmericano.Name = "btnAmericano";
            btnAmericano.SizeMode = PictureBoxSizeMode.Zoom;
            btnAmericano.TabIndex = 5;
            btnAmericano.TabStop = false;
            btnAmericano.Click += btnAmericano_Click;
            //
            // tabPage2 (Tea)
            //
            tabPage2.AutoScroll = true;
            tabPage2.BackColor = Color.FromArgb(250, 245, 235);
            tabPage2.Padding = new Padding(20);
            tabPage2.Location = new Point(4, 38);
            tabPage2.Name = "tabPage2";
            tabPage2.Size = new Size(1332, 576);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Tea";
            tabPage2.Controls.Add(BuildMenuCard(MilkTea, label15, lb_MilkTea, 20, 20));
            tabPage2.Controls.Add(BuildMenuCard(GreenTea, label17, lb_GreenTea, 340, 20));
            tabPage2.Controls.Add(BuildMenuCard(StrawBerryTea, label19, lb_StrawBeTea, 660, 20));
            tabPage2.Controls.Add(BuildMenuCard(Jasmin, label21, lb_jasmin, 980, 20));
            tabPage2.Controls.Add(BuildMenuCard(Pmint, label23, lb_pMint, 20, 296));
            tabPage2.Controls.Add(BuildMenuCard(CitronTea, label25, lb_Uza, 340, 296));
            tabPage2.Controls.Add(BuildMenuCard(LemonTea, label27, lb_lemon, 660, 296));
            //
            // tea name/price text
            //
            label15.Name = "label15"; label15.Text = "밀크티"; lb_MilkTea.Name = "lb_MilkTea"; lb_MilkTea.Text = "4000원";
            label17.Name = "label17"; label17.Text = "녹차"; lb_GreenTea.Name = "lb_GreenTea"; lb_GreenTea.Text = "4500원";
            label19.Name = "label19"; label19.Text = "스트로베리티"; lb_StrawBeTea.Name = "lb_StrawBeTea"; lb_StrawBeTea.Text = "4500원";
            label21.Name = "label21"; label21.Text = "자스민"; lb_jasmin.Name = "lb_jasmin"; lb_jasmin.Text = "5000원";
            label23.Name = "label23"; label23.Text = "페퍼민트"; lb_pMint.Name = "lb_pMint"; lb_pMint.Text = "5000원";
            label25.Name = "label25"; label25.Text = "유자차"; lb_Uza.Name = "lb_Uza"; lb_Uza.Text = "5500원";
            label27.Name = "label27"; label27.Text = "레몬티"; lb_lemon.Name = "lb_lemon"; lb_lemon.Text = "5500원";
            //
            // LemonTea
            //
            LemonTea.Image = Properties.Resources.레몬티;
            LemonTea.Name = "LemonTea";
            LemonTea.SizeMode = PictureBoxSizeMode.Zoom;
            LemonTea.TabIndex = 16;
            LemonTea.TabStop = false;
            LemonTea.Click += LemonTea_Click;
            //
            // CitronTea
            //
            CitronTea.Image = Properties.Resources.유자차;
            CitronTea.Name = "CitronTea";
            CitronTea.SizeMode = PictureBoxSizeMode.Zoom;
            CitronTea.TabIndex = 15;
            CitronTea.TabStop = false;
            CitronTea.Click += CitronTea_Click;
            //
            // Pmint
            //
            Pmint.Image = Properties.Resources.페퍼민트;
            Pmint.Name = "Pmint";
            Pmint.SizeMode = PictureBoxSizeMode.Zoom;
            Pmint.TabIndex = 14;
            Pmint.TabStop = false;
            Pmint.Click += Pmint_Click;
            //
            // Jasmin
            //
            Jasmin.Image = Properties.Resources.자스민;
            Jasmin.Name = "Jasmin";
            Jasmin.SizeMode = PictureBoxSizeMode.Zoom;
            Jasmin.TabIndex = 13;
            Jasmin.TabStop = false;
            Jasmin.Click += Jasmin_Click;
            //
            // StrawBerryTea
            //
            StrawBerryTea.Image = Properties.Resources.스트로베리티;
            StrawBerryTea.Name = "StrawBerryTea";
            StrawBerryTea.SizeMode = PictureBoxSizeMode.Zoom;
            StrawBerryTea.TabIndex = 12;
            StrawBerryTea.TabStop = false;
            StrawBerryTea.Click += StrawBerryTea_Click;
            //
            // GreenTea
            //
            GreenTea.Image = Properties.Resources.녹차;
            GreenTea.Name = "GreenTea";
            GreenTea.SizeMode = PictureBoxSizeMode.Zoom;
            GreenTea.TabIndex = 11;
            GreenTea.TabStop = false;
            GreenTea.Click += GreenTea_Click;
            //
            // MilkTea
            //
            MilkTea.Image = Properties.Resources.밀크티;
            MilkTea.Name = "MilkTea";
            MilkTea.SizeMode = PictureBoxSizeMode.Zoom;
            MilkTea.TabIndex = 10;
            MilkTea.TabStop = false;
            MilkTea.Click += MilkTea_Click;
            //
            // tabPage3 (디카페인)
            //
            tabPage3.AutoScroll = true;
            tabPage3.BackColor = Color.FromArgb(250, 245, 235);
            tabPage3.Padding = new Padding(20);
            tabPage3.Location = new Point(4, 38);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1332, 576);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "디카페인";
            tabPage3.Controls.Add(BuildMenuCard(LemonIceTea, label29, lb_IceTea, 20, 20));
            tabPage3.Controls.Add(BuildMenuCard(Garu, label31, lb_Garu, 340, 20));
            tabPage3.Controls.Add(BuildMenuCard(MilkTeaLatte, label33, lb_milkLatte, 660, 20));
            tabPage3.Controls.Add(BuildMenuCard(MalchaLatte, label35, lb_Malcha, 980, 20));
            tabPage3.Controls.Add(BuildMenuCard(ChocoLatte, label37, lb_Choco, 20, 296));
            tabPage3.Controls.Add(BuildMenuCard(StrawLatte, label39, lb_StrawLatte, 340, 296));
            //
            // decaf name/price text
            //
            label29.Name = "label29"; label29.Text = "레몬 아이스티"; lb_IceTea.Name = "lb_IceTea"; lb_IceTea.Text = "4000원";
            label31.Name = "label31"; label31.Text = "미숫가루"; lb_Garu.Name = "lb_Garu"; lb_Garu.Text = "4500원";
            label33.Name = "label33"; label33.Text = "밀크티 라떼"; lb_milkLatte.Name = "lb_milkLatte"; lb_milkLatte.Text = "4500원";
            label35.Name = "label35"; label35.Text = "말차 라떼"; lb_Malcha.Name = "lb_Malcha"; lb_Malcha.Text = "5000원";
            label37.Name = "label37"; label37.Text = "초코라떼"; lb_Choco.Name = "lb_Choco"; lb_Choco.Text = "5000원";
            label39.Name = "label39"; label39.Text = "딸기라떼"; lb_StrawLatte.Name = "lb_StrawLatte"; lb_StrawLatte.Text = "5500원";
            //
            // StrawLatte
            //
            StrawLatte.Image = Properties.Resources.딸기라떼;
            StrawLatte.Name = "StrawLatte";
            StrawLatte.SizeMode = PictureBoxSizeMode.Zoom;
            StrawLatte.TabIndex = 5;
            StrawLatte.TabStop = false;
            StrawLatte.Click += StrawLatte_Click;
            //
            // ChocoLatte
            //
            ChocoLatte.Image = Properties.Resources.초코라;
            ChocoLatte.Name = "ChocoLatte";
            ChocoLatte.SizeMode = PictureBoxSizeMode.Zoom;
            ChocoLatte.TabIndex = 4;
            ChocoLatte.TabStop = false;
            ChocoLatte.Click += ChocoLatte_Click;
            //
            // MalchaLatte
            //
            MalchaLatte.Image = Properties.Resources.말차라떼;
            MalchaLatte.Name = "MalchaLatte";
            MalchaLatte.SizeMode = PictureBoxSizeMode.Zoom;
            MalchaLatte.TabIndex = 3;
            MalchaLatte.TabStop = false;
            MalchaLatte.Click += MalchaLatte_Click;
            //
            // MilkTeaLatte
            //
            MilkTeaLatte.Image = Properties.Resources.밀크티라떼;
            MilkTeaLatte.Name = "MilkTeaLatte";
            MilkTeaLatte.SizeMode = PictureBoxSizeMode.Zoom;
            MilkTeaLatte.TabIndex = 2;
            MilkTeaLatte.TabStop = false;
            MilkTeaLatte.Click += MilkTeaLatte_Click;
            //
            // Garu
            //
            Garu.Image = Properties.Resources.미숫가루;
            Garu.Name = "Garu";
            Garu.SizeMode = PictureBoxSizeMode.Zoom;
            Garu.TabIndex = 1;
            Garu.TabStop = false;
            Garu.Click += Garu_Click;
            //
            // LemonIceTea
            //
            LemonIceTea.Image = Properties.Resources.레몬아이스티;
            LemonIceTea.Name = "LemonIceTea";
            LemonIceTea.SizeMode = PictureBoxSizeMode.Zoom;
            LemonIceTea.TabIndex = 0;
            LemonIceTea.TabStop = false;
            LemonIceTea.Click += LemonIceTea_Click;
            //
            // panel1 (menu area)
            //
            panel1.BackColor = Color.FromArgb(58, 21, 94);
            panel1.Controls.Add(tabControl1);
            panel1.Location = new Point(0, 98);
            panel1.Name = "panel1";
            panel1.Size = new Size(1414, 640);
            panel1.TabIndex = 9;
            //
            // pictureBox1
            //
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.moon;
            pictureBox1.Location = new Point(506, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(70, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            //
            // panel2 (header)
            //
            panel2.ColorTop = Color.FromArgb(46, 12, 92);
            panel2.ColorBottom = Color.FromArgb(20, 2, 48);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(btnBack);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1414, 98);
            panel2.TabIndex = 11;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 18F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(245, 197, 24);
            label1.Location = new Point(588, 25);
            label1.Name = "label1";
            label1.Size = new Size(111, 59);
            label1.TabIndex = 0;
            label1.Text = "메뉴";
            //
            // OrderForm
            //
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 245, 235);
            ClientSize = new Size(1414, 880);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pCenter);
            Name = "OrderForm";
            StartPosition = FormStartPosition.Manual;
            Text = "주문";
            pCenter.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            menuCategiri.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)banila).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnFrappe).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnLatte).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnMel).EndInit();
            ((System.ComponentModel.ISupportInitialize)espreso).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnAmericano).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)LemonTea).EndInit();
            ((System.ComponentModel.ISupportInitialize)CitronTea).EndInit();
            ((System.ComponentModel.ISupportInitialize)Pmint).EndInit();
            ((System.ComponentModel.ISupportInitialize)Jasmin).EndInit();
            ((System.ComponentModel.ISupportInitialize)StrawBerryTea).EndInit();
            ((System.ComponentModel.ISupportInitialize)GreenTea).EndInit();
            ((System.ComponentModel.ISupportInitialize)MilkTea).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)StrawLatte).EndInit();
            ((System.ComponentModel.ISupportInitialize)ChocoLatte).EndInit();
            ((System.ComponentModel.ISupportInitialize)MalchaLatte).EndInit();
            ((System.ComponentModel.ISupportInitialize)MilkTeaLatte).EndInit();
            ((System.ComponentModel.ISupportInitialize)Garu).EndInit();
            ((System.ComponentModel.ISupportInitialize)LemonIceTea).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RoundedButton btnBack;
        private Label lblTotalPrice;
        private Panel pCenter;
        private RoundedButton btnPay;
        private RoundedButton btnCart;
        private PictureBox btnAmericano;
        private PictureBox btnLatte;
        private PictureBox btnFrappe;
        private PictureBox btnMel;
        private TabControl tabControl1;
        private TabPage menuCategiri;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private PictureBox espreso;
        private PictureBox banila;
        private PictureBox MilkTea;
        private PictureBox Pmint;
        private PictureBox Jasmin;
        private PictureBox StrawBerryTea;
        private PictureBox GreenTea;
        private PictureBox LemonTea;
        private PictureBox CitronTea;
        private PictureBox LemonIceTea;
        private PictureBox MilkTeaLatte;
        private PictureBox Garu;
        private PictureBox StrawLatte;
        private PictureBox ChocoLatte;
        private PictureBox MalchaLatte;
        private Label label2;
        private Label lb_America;
        private Label label5;
        private Label lb_Espreso;
        private Label lb_Banila;
        private Label label13;
        private Label lb_Prapu;
        private Label lb_Maki;
        private Label label11;
        private Label label9;
        private Label lb_Capu;
        private Label label7;
        private Label lb_lemon;
        private Label label27;
        private Label lb_Uza;
        private Label label25;
        private Label lb_pMint;
        private Label label23;
        private Label lb_jasmin;
        private Label label21;
        private Label lb_StrawBeTea;
        private Label label19;
        private Label lb_GreenTea;
        private Label label17;
        private Label lb_MilkTea;
        private Label label15;
        private Label lb_StrawLatte;
        private Label label39;
        private Label lb_Choco;
        private Label label37;
        private Label lb_Malcha;
        private Label label35;
        private Label lb_milkLatte;
        private Label label33;
        private Label lb_Garu;
        private Label label31;
        private Label lb_IceTea;
        private Label label29;
        private Panel panel1;
        private PictureBox pictureBox1;
        private GradientPanel panel2;
        private Label label1;
    }
}

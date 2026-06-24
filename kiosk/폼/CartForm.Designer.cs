using kiosk.UI;

namespace kiosk
{
    partial class CartForm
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lvCart = new ListView();
            메뉴 = new ColumnHeader();
            수량 = new ColumnHeader();
            금액 = new ColumnHeader();
            listCard = new CardPanel();
            btnClear = new RoundedButton();
            btnBack = new RoundedButton();
            btnPay = new RoundedButton();
            lblTotal = new Label();
            panel2 = new GradientPanel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            listCard.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            //
            // lvCart
            //
            lvCart.BorderStyle = BorderStyle.None;
            lvCart.Columns.AddRange(new ColumnHeader[] { 메뉴, 수량, 금액 });
            lvCart.FullRowSelect = true;
            lvCart.GridLines = false;
            lvCart.BackColor = Color.White;
            lvCart.Font = new Font("맑은 고딕", 12F);
            lvCart.Location = new Point(24, 24);
            lvCart.Name = "lvCart";
            lvCart.Size = new Size(1056, 332);
            lvCart.TabIndex = 6;
            lvCart.UseCompatibleStateImageBehavior = false;
            lvCart.View = View.Details;
            //
            // 메뉴
            //
            메뉴.Text = "메뉴";
            메뉴.Width = 500;
            //
            // 수량
            //
            수량.Text = "수량";
            수량.Width = 200;
            //
            // 금액
            //
            금액.Text = "금액";
            금액.Width = 240;
            //
            // listCard
            //
            listCard.BackColor = Color.White;
            listCard.BorderColor = Color.FromArgb(228, 219, 203);
            listCard.BorderThickness = 1;
            listCard.CornerRadius = 24;
            listCard.Controls.Add(lvCart);
            listCard.Location = new Point(24, 118);
            listCard.Name = "listCard";
            listCard.Size = new Size(1104, 380);
            listCard.TabIndex = 9;
            //
            // btnClear
            //
            btnClear.Anchor = AnchorStyles.None;
            btnClear.BackColor = Color.FromArgb(250, 245, 235);
            btnClear.BorderColor = NavyBorder;
            btnClear.BorderThickness = 1;
            btnClear.CornerRadius = 26;
            btnClear.Cursor = Cursors.Hand;
            btnClear.HoverColor = Color.FromArgb(240, 232, 215);
            btnClear.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            btnClear.ForeColor = NavyBorder;
            btnClear.Location = new Point(401, 70);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(350, 80);
            btnClear.TabIndex = 8;
            btnClear.Text = "장바구니 비우기";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            //
            // btnBack
            //
            btnBack.Anchor = AnchorStyles.None;
            btnBack.BackColor = Color.FromArgb(58, 21, 94);
            btnBack.CornerRadius = 26;
            btnBack.Cursor = Cursors.Hand;
            btnBack.HoverColor = Color.FromArgb(78, 41, 114);
            btnBack.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(245, 197, 24);
            btnBack.Location = new Point(776, 70);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(350, 80);
            btnBack.TabIndex = 7;
            btnBack.Text = "뒤로가기";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            //
            // btnPay
            //
            btnPay.Anchor = AnchorStyles.None;
            btnPay.BackColor = Color.FromArgb(235, 178, 60);
            btnPay.CornerRadius = 26;
            btnPay.Cursor = Cursors.Hand;
            btnPay.HoverColor = Color.FromArgb(245, 195, 90);
            btnPay.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            btnPay.ForeColor = NavyBorder;
            btnPay.Location = new Point(26, 70);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(350, 80);
            btnPay.TabIndex = 6;
            btnPay.Text = "결제하기";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            //
            // lblTotal
            //
            lblTotal.Anchor = AnchorStyles.None;
            lblTotal.Font = new Font("맑은 고딕", 19F, FontStyle.Bold);
            lblTotal.ForeColor = NavyBorder;
            lblTotal.Location = new Point(72, 6);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(1008, 50);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "총금액: 0원";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panel2
            //
            panel2.ColorTop = Color.FromArgb(46, 12, 92);
            panel2.ColorBottom = Color.FromArgb(20, 2, 48);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1152, 98);
            panel2.TabIndex = 12;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 18F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(245, 197, 24);
            label1.Location = new Point(478, 19);
            label1.Name = "label1";
            label1.Size = new Size(197, 59);
            label1.TabIndex = 0;
            label1.Text = "장바구니";
            //
            // pictureBox1
            //
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.moon;
            pictureBox1.Location = new Point(365, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(70, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            //
            // panel1
            //
            panel1.BackColor = Color.FromArgb(250, 245, 235);
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnPay);
            panel1.Location = new Point(0, 518);
            panel1.Name = "panel1";
            panel1.Size = new Size(1152, 170);
            panel1.TabIndex = 13;
            //
            // CartForm
            //
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(250, 245, 235);
            ClientSize = new Size(1152, 700);
            Controls.Add(panel1);
            Controls.Add(listCard);
            Controls.Add(panel2);
            Name = "CartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "장바구니";
            listCard.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private static readonly Color NavyBorder = Color.FromArgb(30, 3, 66);

        private ListView lvCart;
        private ColumnHeader 메뉴;
        private ColumnHeader 수량;
        private ColumnHeader 금액;
        private CardPanel listCard;
        private RoundedButton btnPay;
        private Label lblTotal;
        private RoundedButton btnBack;
        private RoundedButton btnClear;
        private GradientPanel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel1;
    }
}

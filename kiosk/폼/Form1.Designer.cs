using kiosk.UI;

namespace kiosk
{
    partial class KioskMainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnOrderStart = new RoundedButton();
            lblCongestion = new Label();
            lblWait = new Label();
            btnBarista = new RoundedButton();
            btn_Admin = new RoundedButton();
            label1 = new Label();
            lblHint = new Label();
            lblFooter = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new GradientPanel();
            statusCard = new CardPanel();
            accentBar = new Panel();
            panel3 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            statusCard.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            //
            // btnOrderStart
            //
            btnOrderStart.Anchor = AnchorStyles.None;
            btnOrderStart.BackColor = Color.FromArgb(235, 178, 60);
            btnOrderStart.CornerRadius = 48;
            btnOrderStart.HoverColor = Color.FromArgb(245, 195, 90);
            btnOrderStart.PressedColor = Color.FromArgb(206, 150, 40);
            btnOrderStart.Cursor = Cursors.Hand;
            btnOrderStart.Font = new Font("맑은 고딕", 24F, FontStyle.Bold);
            btnOrderStart.ForeColor = Color.FromArgb(30, 3, 66);
            btnOrderStart.Location = new Point(487, 170);
            btnOrderStart.Name = "btnOrderStart";
            btnOrderStart.Size = new Size(440, 140);
            btnOrderStart.TabIndex = 3;
            btnOrderStart.Text = "주문하기";
            btnOrderStart.UseVisualStyleBackColor = false;
            btnOrderStart.Click += btnOrderStart_Click;
            //
            // lblCongestion
            //
            lblCongestion.Anchor = AnchorStyles.None;
            lblCongestion.Font = new Font("맑은 고딕", 19F, FontStyle.Bold);
            lblCongestion.ForeColor = Color.FromArgb(30, 3, 66);
            lblCongestion.Location = new Point(50, 26);
            lblCongestion.Name = "lblCongestion";
            lblCongestion.Size = new Size(1150, 55);
            lblCongestion.TabIndex = 2;
            lblCongestion.Text = "현재 복잡도: 보통";
            lblCongestion.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblWait
            //
            lblWait.Anchor = AnchorStyles.None;
            lblWait.Font = new Font("맑은 고딕", 14F);
            lblWait.ForeColor = Color.FromArgb(110, 100, 120);
            lblWait.Location = new Point(50, 88);
            lblWait.Name = "lblWait";
            lblWait.Size = new Size(1150, 55);
            lblWait.TabIndex = 2;
            lblWait.Text = "예상 대기시간: 약 6~8분";
            lblWait.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnBarista
            //
            btnBarista.Anchor = AnchorStyles.None;
            btnBarista.BackColor = Color.FromArgb(30, 3, 66);
            btnBarista.BorderColor = Color.FromArgb(245, 197, 24);
            btnBarista.BorderThickness = 1;
            btnBarista.CornerRadius = 22;
            btnBarista.HoverColor = Color.FromArgb(50, 23, 86);
            btnBarista.Cursor = Cursors.Hand;
            btnBarista.Font = new Font("맑은 고딕", 10F);
            btnBarista.ForeColor = Color.FromArgb(245, 197, 24);
            btnBarista.Location = new Point(1194, 28);
            btnBarista.Name = "btnBarista";
            btnBarista.Size = new Size(190, 50);
            btnBarista.TabIndex = 2;
            btnBarista.Text = "바리스타 모드";
            btnBarista.UseVisualStyleBackColor = false;
            btnBarista.Click += btnBarista_Click_1;
            //
            // btn_Admin
            //
            btn_Admin.Anchor = AnchorStyles.None;
            btn_Admin.BackColor = Color.FromArgb(30, 3, 66);
            btn_Admin.BorderColor = Color.FromArgb(245, 197, 24);
            btn_Admin.BorderThickness = 1;
            btn_Admin.CornerRadius = 22;
            btn_Admin.HoverColor = Color.FromArgb(50, 23, 86);
            btn_Admin.Cursor = Cursors.Hand;
            btn_Admin.Font = new Font("맑은 고딕", 10F);
            btn_Admin.ForeColor = Color.FromArgb(245, 197, 24);
            btn_Admin.Location = new Point(30, 28);
            btn_Admin.Name = "btn_Admin";
            btn_Admin.Size = new Size(190, 50);
            btn_Admin.TabIndex = 4;
            btn_Admin.Text = "관리자 페이지";
            btn_Admin.UseVisualStyleBackColor = false;
            btn_Admin.Click += btn_Admin_Click;
            //
            // label1
            //
            label1.Anchor = AnchorStyles.None;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 28F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(245, 197, 24);
            label1.Location = new Point(627, 118);
            label1.Name = "label1";
            label1.Size = new Size(260, 80);
            label1.TabIndex = 5;
            label1.Text = "달빛한잔";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblHint
            //
            lblHint.Anchor = AnchorStyles.None;
            lblHint.Font = new Font("맑은 고딕", 13F);
            lblHint.ForeColor = Color.FromArgb(140, 120, 95);
            lblHint.Location = new Point(357, 80);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(700, 40);
            lblHint.TabIndex = 11;
            lblHint.Text = "화면을 터치해서 빠르게 주문해 보세요";
            lblHint.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblFooter
            //
            lblFooter.Anchor = AnchorStyles.None;
            lblFooter.Font = new Font("맑은 고딕", 10F);
            lblFooter.ForeColor = Color.FromArgb(170, 155, 130);
            lblFooter.Location = new Point(357, 400);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(700, 40);
            lblFooter.TabIndex = 12;
            lblFooter.Text = "AI 기반 실시간 대기시간 · 혼잡도 예측";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pictureBox1
            //
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.moon;
            pictureBox1.Location = new Point(527, 110);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(90, 90);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            //
            // panel1
            //
            panel1.ColorTop = Color.FromArgb(46, 12, 92);
            panel1.ColorBottom = Color.FromArgb(20, 2, 48);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnBarista);
            panel1.Controls.Add(btn_Admin);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1414, 300);
            panel1.TabIndex = 7;
            //
            // accentBar
            //
            accentBar.BackColor = Color.FromArgb(235, 178, 60);
            accentBar.Location = new Point(18, 18);
            accentBar.Name = "accentBar";
            accentBar.Size = new Size(10, 134);
            accentBar.TabIndex = 13;
            //
            // statusCard
            //
            statusCard.BackColor = Color.White;
            statusCard.BorderColor = Color.FromArgb(232, 222, 205);
            statusCard.BorderThickness = 1;
            statusCard.CornerRadius = 26;
            statusCard.Controls.Add(accentBar);
            statusCard.Controls.Add(lblCongestion);
            statusCard.Controls.Add(lblWait);
            statusCard.Location = new Point(80, 260);
            statusCard.Name = "statusCard";
            statusCard.Size = new Size(1254, 170);
            statusCard.TabIndex = 9;
            //
            // panel3
            //
            panel3.BackColor = Color.FromArgb(250, 245, 235);
            panel3.Controls.Add(lblHint);
            panel3.Controls.Add(btnOrderStart);
            panel3.Controls.Add(lblFooter);
            panel3.Location = new Point(0, 430);
            panel3.Name = "panel3";
            panel3.Size = new Size(1414, 470);
            panel3.TabIndex = 10;
            //
            // KioskMainForm
            //
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(250, 245, 235);
            ClientSize = new Size(1414, 900);
            Controls.Add(panel3);
            Controls.Add(statusCard);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "KioskMainForm";
            Text = "Cafe Kiosk";
            FormClosing += KioskMainForm_FormClosing;
            Load += KioskMainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            statusCard.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private RoundedButton btnOrderStart;
        private Label lblCongestion;
        private Label lblWait;
        private RoundedButton btnBarista;
        private RoundedButton btn_Admin;
        private Label label1;
        private Label lblHint;
        private Label lblFooter;
        private PictureBox pictureBox1;
        private GradientPanel panel1;
        private CardPanel statusCard;
        private Panel accentBar;
        private Panel panel3;
    }
}

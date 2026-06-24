using kiosk.UI;

namespace kiosk
{
    partial class BaristaForm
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

        private static readonly Color Navy = Color.FromArgb(30, 3, 66);
        private static readonly Color Gold = Color.FromArgb(245, 197, 24);
        private static readonly Color Cream = Color.FromArgb(250, 245, 235);
        private static readonly Color CardBorder = Color.FromArgb(228, 219, 203);

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lvQueue = new ListView();
            btnStart = new RoundedButton();
            btnComplete = new RoundedButton();
            btnRemove = new RoundedButton();
            btnClose = new RoundedButton();
            nudBarista = new NumericUpDown();
            lblTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            lblBarista = new Label();
            ctrlCard = new CardPanel();
            queueCard = new CardPanel();
            header = new GradientPanel();
            picLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)nudBarista).BeginInit();
            ctrlCard.SuspendLayout();
            queueCard.SuspendLayout();
            header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            //
            // header
            //
            header.ColorTop = Color.FromArgb(46, 12, 92);
            header.ColorBottom = Color.FromArgb(20, 2, 48);
            header.Controls.Add(picLogo);
            header.Controls.Add(lblTitle);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Size = new Size(1200, 98);
            header.TabIndex = 20;
            //
            // picLogo
            //
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.moon;
            picLogo.Location = new Point(430, 19);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(70, 60);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("맑은 고딕", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Gold;
            lblTitle.Location = new Point(510, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(263, 51);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "바리스타 모드";
            //
            // label2 (제조 제어 section)
            //
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            label2.ForeColor = Navy;
            label2.Location = new Point(40, 30);
            label2.Name = "label2";
            label2.Size = new Size(110, 32);
            label2.TabIndex = 8;
            label2.Text = "제조 제어";
            //
            // btnStart
            //
            btnStart.BackColor = Color.FromArgb(235, 178, 60);
            btnStart.CornerRadius = 20;
            btnStart.HoverColor = Color.FromArgb(245, 195, 90);
            btnStart.Cursor = Cursors.Hand;
            btnStart.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btnStart.ForeColor = Navy;
            btnStart.Location = new Point(40, 80);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(220, 64);
            btnStart.TabIndex = 1;
            btnStart.Text = "제조 시작";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            //
            // btnComplete
            //
            btnComplete.BackColor = Color.FromArgb(58, 21, 94);
            btnComplete.CornerRadius = 20;
            btnComplete.HoverColor = Color.FromArgb(78, 41, 114);
            btnComplete.Cursor = Cursors.Hand;
            btnComplete.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btnComplete.ForeColor = Gold;
            btnComplete.Location = new Point(40, 160);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(220, 64);
            btnComplete.TabIndex = 2;
            btnComplete.Text = "제조 완료";
            btnComplete.UseVisualStyleBackColor = false;
            //
            // btnRemove
            //
            btnRemove.BackColor = Cream;
            btnRemove.BorderColor = Navy;
            btnRemove.BorderThickness = 1;
            btnRemove.CornerRadius = 20;
            btnRemove.HoverColor = Color.FromArgb(240, 232, 215);
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btnRemove.ForeColor = Navy;
            btnRemove.Location = new Point(40, 240);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(220, 64);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "주문 제거";
            btnRemove.UseVisualStyleBackColor = false;
            //
            // lblBarista
            //
            lblBarista.AutoSize = true;
            lblBarista.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblBarista.ForeColor = Navy;
            lblBarista.Location = new Point(40, 350);
            lblBarista.Name = "lblBarista";
            lblBarista.Size = new Size(166, 32);
            lblBarista.TabIndex = 9;
            lblBarista.Text = "바리스타 수: 1명";
            //
            // nudBarista
            //
            nudBarista.BackColor = Color.White;
            nudBarista.BorderStyle = BorderStyle.FixedSingle;
            nudBarista.Font = new Font("맑은 고딕", 13F);
            nudBarista.Location = new Point(40, 392);
            nudBarista.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudBarista.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudBarista.Name = "nudBarista";
            nudBarista.Size = new Size(220, 39);
            nudBarista.TabIndex = 5;
            nudBarista.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnClose
            //
            btnClose.BackColor = Color.White;
            btnClose.BorderColor = Color.FromArgb(180, 170, 155);
            btnClose.BorderThickness = 1;
            btnClose.CornerRadius = 20;
            btnClose.HoverColor = Color.FromArgb(238, 232, 222);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(110, 100, 120);
            btnClose.Location = new Point(40, 470);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(220, 60);
            btnClose.TabIndex = 4;
            btnClose.Text = "닫기";
            btnClose.UseVisualStyleBackColor = false;
            //
            // ctrlCard
            //
            ctrlCard.BackColor = Color.White;
            ctrlCard.BorderColor = CardBorder;
            ctrlCard.BorderThickness = 1;
            ctrlCard.CornerRadius = 24;
            ctrlCard.Controls.Add(label2);
            ctrlCard.Controls.Add(btnStart);
            ctrlCard.Controls.Add(btnComplete);
            ctrlCard.Controls.Add(btnRemove);
            ctrlCard.Controls.Add(lblBarista);
            ctrlCard.Controls.Add(nudBarista);
            ctrlCard.Controls.Add(btnClose);
            ctrlCard.Location = new Point(30, 130);
            ctrlCard.Name = "ctrlCard";
            ctrlCard.Size = new Size(300, 580);
            ctrlCard.TabIndex = 21;
            //
            // label1 (대기 주문 목록)
            //
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            label1.ForeColor = Navy;
            label1.Location = new Point(360, 138);
            label1.Name = "label1";
            label1.Size = new Size(188, 32);
            label1.TabIndex = 7;
            label1.Text = "대기 주문 목록";
            //
            // lvQueue
            //
            lvQueue.BackColor = Color.White;
            lvQueue.BorderStyle = BorderStyle.None;
            lvQueue.Font = new Font("맑은 고딕", 11F);
            lvQueue.FullRowSelect = true;
            lvQueue.GridLines = false;
            lvQueue.Location = new Point(24, 24);
            lvQueue.Name = "lvQueue";
            lvQueue.Size = new Size(782, 532);
            lvQueue.TabIndex = 0;
            lvQueue.UseCompatibleStateImageBehavior = false;
            lvQueue.SelectedIndexChanged += lvQueue_SelectedIndexChanged;
            //
            // queueCard
            //
            queueCard.BackColor = Color.White;
            queueCard.BorderColor = CardBorder;
            queueCard.BorderThickness = 1;
            queueCard.CornerRadius = 24;
            queueCard.Controls.Add(lvQueue);
            queueCard.Location = new Point(360, 180);
            queueCard.Name = "queueCard";
            queueCard.Size = new Size(830, 580);
            queueCard.TabIndex = 22;
            //
            // BaristaForm
            //
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Cream;
            ClientSize = new Size(1230, 790);
            Controls.Add(queueCard);
            Controls.Add(label1);
            Controls.Add(ctrlCard);
            Controls.Add(header);
            Name = "BaristaForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "바리스타 모드";
            Load += BaristaForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudBarista).EndInit();
            ctrlCard.ResumeLayout(false);
            ctrlCard.PerformLayout();
            queueCard.ResumeLayout(false);
            header.ResumeLayout(false);
            header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();

            btnComplete.Click += btnComplete_Click;
            btnRemove.Click += btnRemove_Click;
            btnClose.Click += btnClose_Click;
            nudBarista.ValueChanged += nudBarista_ValueChanged;
        }

        #endregion

        private ListView lvQueue;
        private RoundedButton btnStart;
        private RoundedButton btnComplete;
        private RoundedButton btnRemove;
        private RoundedButton btnClose;
        private NumericUpDown nudBarista;
        private Label lblTitle;
        private Label label1;
        private Label label2;
        private Label lblBarista;
        private CardPanel ctrlCard;
        private CardPanel queueCard;
        private GradientPanel header;
        private PictureBox picLogo;
    }
}

using kiosk.UI;

namespace kiosk
{
    partial class Admin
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
            btn_learning = new RoundedButton();
            btn_Sample = new RoundedButton();
            btnChange = new RoundedButton();
            dgvMenuPrice = new DataGridView();
            MenuName = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            lblML = new Label();
            lblMenu = new Label();
            lblGrid = new Label();
            ctrlCard = new CardPanel();
            gridCard = new CardPanel();
            header = new GradientPanel();
            picLogo = new PictureBox();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMenuPrice).BeginInit();
            ctrlCard.SuspendLayout();
            gridCard.SuspendLayout();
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
            header.Size = new Size(1010, 98);
            header.TabIndex = 10;
            //
            // picLogo
            //
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.moon;
            picLogo.Location = new Point(360, 19);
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
            lblTitle.Location = new Point(440, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(263, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "관리자 페이지";
            //
            // lblML
            //
            lblML.AutoSize = true;
            lblML.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            lblML.ForeColor = Navy;
            lblML.Location = new Point(40, 30);
            lblML.Name = "lblML";
            lblML.Size = new Size(140, 32);
            lblML.TabIndex = 5;
            lblML.Text = "머신러닝";
            //
            // btn_learning
            //
            btn_learning.BackColor = Color.FromArgb(235, 178, 60);
            btn_learning.CornerRadius = 20;
            btn_learning.HoverColor = Color.FromArgb(245, 195, 90);
            btn_learning.Cursor = Cursors.Hand;
            btn_learning.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btn_learning.ForeColor = Navy;
            btn_learning.Location = new Point(40, 80);
            btn_learning.Name = "btn_learning";
            btn_learning.Size = new Size(260, 64);
            btn_learning.TabIndex = 0;
            btn_learning.Text = "데이터 학습";
            btn_learning.UseVisualStyleBackColor = false;
            btn_learning.Click += btn_learning_Click;
            //
            // btn_Sample
            //
            btn_Sample.BackColor = Color.FromArgb(58, 21, 94);
            btn_Sample.CornerRadius = 20;
            btn_Sample.HoverColor = Color.FromArgb(78, 41, 114);
            btn_Sample.Cursor = Cursors.Hand;
            btn_Sample.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btn_Sample.ForeColor = Gold;
            btn_Sample.Location = new Point(40, 160);
            btn_Sample.Name = "btn_Sample";
            btn_Sample.Size = new Size(260, 64);
            btn_Sample.TabIndex = 1;
            btn_Sample.Text = "샘플 데이터 생성";
            btn_Sample.UseVisualStyleBackColor = false;
            btn_Sample.Click += btn_Sample_Click;
            //
            // lblMenu
            //
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            lblMenu.ForeColor = Navy;
            lblMenu.Location = new Point(40, 280);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(140, 32);
            lblMenu.TabIndex = 6;
            lblMenu.Text = "메뉴 가격";
            //
            // btnChange
            //
            btnChange.BackColor = Cream;
            btnChange.BorderColor = Navy;
            btnChange.BorderThickness = 1;
            btnChange.CornerRadius = 20;
            btnChange.HoverColor = Color.FromArgb(240, 232, 215);
            btnChange.Cursor = Cursors.Hand;
            btnChange.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btnChange.ForeColor = Navy;
            btnChange.Location = new Point(40, 330);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(260, 64);
            btnChange.TabIndex = 2;
            btnChange.Text = "가격 변경 적용";
            btnChange.UseVisualStyleBackColor = false;
            btnChange.Click += btnChange_Click;
            //
            // ctrlCard
            //
            ctrlCard.BackColor = Color.White;
            ctrlCard.BorderColor = CardBorder;
            ctrlCard.BorderThickness = 1;
            ctrlCard.CornerRadius = 24;
            ctrlCard.Controls.Add(lblML);
            ctrlCard.Controls.Add(btn_learning);
            ctrlCard.Controls.Add(btn_Sample);
            ctrlCard.Controls.Add(lblMenu);
            ctrlCard.Controls.Add(btnChange);
            ctrlCard.Location = new Point(30, 130);
            ctrlCard.Name = "ctrlCard";
            ctrlCard.Size = new Size(340, 560);
            ctrlCard.TabIndex = 11;
            //
            // lblGrid
            //
            lblGrid.AutoSize = true;
            lblGrid.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            lblGrid.ForeColor = Navy;
            lblGrid.Location = new Point(400, 138);
            lblGrid.Name = "lblGrid";
            lblGrid.Size = new Size(220, 32);
            lblGrid.TabIndex = 7;
            lblGrid.Text = "메뉴 가격 관리";
            //
            // dgvMenuPrice
            //
            dgvMenuPrice.BackgroundColor = Color.White;
            dgvMenuPrice.BorderStyle = BorderStyle.None;
            dgvMenuPrice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenuPrice.Columns.AddRange(new DataGridViewColumn[] { MenuName, Price });
            dgvMenuPrice.EnableHeadersVisualStyles = false;
            dgvMenuPrice.GridColor = Color.FromArgb(232, 224, 210);
            dgvMenuPrice.Location = new Point(24, 24);
            dgvMenuPrice.Name = "dgvMenuPrice";
            dgvMenuPrice.RowHeadersVisible = false;
            dgvMenuPrice.Size = new Size(552, 472);
            dgvMenuPrice.TabIndex = 3;
            //
            // column header / cell styling
            //
            dgvMenuPrice.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            dgvMenuPrice.ColumnHeadersDefaultCellStyle.ForeColor = Gold;
            dgvMenuPrice.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            dgvMenuPrice.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMenuPrice.ColumnHeadersHeight = 44;
            dgvMenuPrice.DefaultCellStyle.Font = new Font("맑은 고딕", 11F);
            dgvMenuPrice.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 222, 245);
            dgvMenuPrice.DefaultCellStyle.SelectionForeColor = Navy;
            dgvMenuPrice.AlternatingRowsDefaultCellStyle.BackColor = Cream;
            dgvMenuPrice.RowTemplate.Height = 36;
            //
            // MenuName
            //
            MenuName.HeaderText = "메뉴명";
            MenuName.MinimumWidth = 10;
            MenuName.Name = "MenuName";
            MenuName.Width = 300;
            //
            // Price
            //
            Price.HeaderText = "가격";
            Price.MinimumWidth = 10;
            Price.Name = "Price";
            Price.Width = 240;
            //
            // gridCard
            //
            gridCard.BackColor = Color.White;
            gridCard.BorderColor = CardBorder;
            gridCard.BorderThickness = 1;
            gridCard.CornerRadius = 24;
            gridCard.Controls.Add(dgvMenuPrice);
            gridCard.Location = new Point(400, 180);
            gridCard.Name = "gridCard";
            gridCard.Size = new Size(600, 510);
            gridCard.TabIndex = 12;
            //
            // Admin
            //
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Cream;
            ClientSize = new Size(1010, 720);
            Controls.Add(gridCard);
            Controls.Add(lblGrid);
            Controls.Add(ctrlCard);
            Controls.Add(header);
            Name = "Admin";
            StartPosition = FormStartPosition.CenterParent;
            Text = "관리자 페이지";
            ((System.ComponentModel.ISupportInitialize)dgvMenuPrice).EndInit();
            ctrlCard.ResumeLayout(false);
            ctrlCard.PerformLayout();
            gridCard.ResumeLayout(false);
            header.ResumeLayout(false);
            header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private RoundedButton btn_learning;
        private RoundedButton btn_Sample;
        private RoundedButton btnChange;
        private DataGridView dgvMenuPrice;
        private DataGridViewTextBoxColumn MenuName;
        private DataGridViewTextBoxColumn Price;
        private Label lblML;
        private Label lblMenu;
        private Label lblGrid;
        private CardPanel ctrlCard;
        private CardPanel gridCard;
        private GradientPanel header;
        private PictureBox picLogo;
        private Label lblTitle;
    }
}

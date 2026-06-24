using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace kiosk
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();

            Load += Admin_Load;
            btnChange.Click += btnChange_Click;
        }

        private void Admin_Load(object? sender, EventArgs e)
        {
            try
            {
                MenuCatalog.EnsureLoaded();

                dgvMenuPrice.AllowUserToAddRows = false;
                dgvMenuPrice.AllowUserToDeleteRows = false;
                dgvMenuPrice.ReadOnly = false;
                dgvMenuPrice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMenuPrice.MultiSelect = false;

                if (dgvMenuPrice.Columns.Count < 2)
                {
                    dgvMenuPrice.Columns.Clear();
                    dgvMenuPrice.Columns.Add("colMenu", "메뉴명");
                    dgvMenuPrice.Columns.Add("colPrice", "가격");
                }

                dgvMenuPrice.Columns[0].ReadOnly = true;
                dgvMenuPrice.Columns[1].ReadOnly = false;

                dgvMenuPrice.Rows.Clear();

                foreach (var menu in MenuCatalog.Price.Keys.OrderBy(x => x))
                {
                    dgvMenuPrice.Rows.Add(menu, MenuCatalog.GetPrice(menu));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Admin_Load 에러", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void btnChange_Click(object? sender, EventArgs e)
        {
            try
            {
                dgvMenuPrice.EndEdit();

                if (dgvMenuPrice.Columns.Count < 2)
                {
                    MessageBox.Show("그리드 컬럼이 부족합니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var newPrices = new Dictionary<string, int>();

                foreach (DataGridViewRow row in dgvMenuPrice.Rows)
                {
                    if (row.IsNewRow) continue;

                    string menu = row.Cells[0].Value?.ToString() ?? "";
                    string priceStr = row.Cells[1].Value?.ToString() ?? "";

                    if (string.IsNullOrWhiteSpace(menu))
                        continue;

                    if (!int.TryParse(priceStr, out int price) || price <= 0)
                    {
                        MessageBox.Show($"가격이 올바르지 않습니다: {menu}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    newPrices[menu] = price;
                }

                MenuCatalog.SetPrices(newPrices);

                MessageBox.Show("가격 변경이 적용되었습니다.", "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "변경 버튼 에러", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_learning_Click(object sender, EventArgs e)
        {
            try
            {


                // 머신러닝 학습(실측 + 합성 같이)
                string result = MLModelService.TrainAndSaveModel(includeSynth: true, includeReal: true);
                MessageBox.Show(result, "ML 학습 결과");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "오류");
            }
        }

        private void btn_Sample_Click(object sender, EventArgs e)
        {
            try
            {
                SyntheticMLDataGenerator.Generate(10000, overwrite: true);
                MessageBox.Show("합성 데이터 10,000개 생성 완료!\n파일: ml_training_data_synth.jsonl\n(실행 폴더/bin쪽에 생성됩니다)");
            }
            catch (Exception ex)
            {
                MessageBox.Show("생성 실패: " + ex.Message);
            }
        }
    }
}
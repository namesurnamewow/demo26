using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace demo26
{
    public partial class FormProducts : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private string role, userName;

        public FormProducts(string role, string name)
        {
            InitializeComponent();
            this.role = role;
            this.userName = name;
            lblUserInfo.Text = $"Пользователь: {userName}";

            bool isGuestOrClient = role == "guest" || role == "client";
            txtSearch.Visible = btnSearch.Visible = !isGuestOrClient;
            btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = role == "admin";

            LoadProducts();
        }

        private void LoadProducts() => LoadData(GetBaseQuery());

        private string GetBaseQuery() => @"
            SELECT 
                c.kategory_pk as kategory_name,
                nt.name_tovar_pk as product_name,
                t.opisanie,
                pr.proizvoditel_pk as manufacturer_name,
                p.postavshik_pk as supplier_name,
                t.price,
                ei.edin_izmer_pk as unit_name,
                t.quantity_sklad,
                t.skidka
            FROM tovar t
            LEFT JOIN name_tovar nt ON t.name_tovar_pk = nt.id_name_tovar
            LEFT JOIN kategory c ON t.kategory_pk = c.id_kategory
            LEFT JOIN proizvoditel pr ON t.proizvoditel_pk = pr.id_proizvoditel
            LEFT JOIN postavshik p ON t.postavshik_pk = p.id_postavshik
            LEFT JOIN edin_izmer ei ON t.edin_izmer_pk = ei.id_ed_izmer";

        private void LoadData(string query)
        {
            flowLayoutPanelProducts.Controls.Clear();
            try
            {
                ShowProducts(db.ExecuteQuery(query));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void ShowProducts(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                var product = new ProductControl();
                product.SetData(
                    row["kategory_name"].ToString(),
                    row["product_name"].ToString(),
                    row["opisanie"].ToString(),
                    row["manufacturer_name"].ToString(),
                    row["supplier_name"].ToString(),
                    Convert.ToDecimal(row["price"]),
                    row["unit_name"].ToString(),
                    Convert.ToInt32(row["quantity_sklad"]),
                    Convert.ToDecimal(row["skidka"])
                );
                product.Size = new Size(650, 180);
                product.Margin = new Padding(5);
                flowLayoutPanelProducts.Controls.Add(product);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                LoadProducts();
                return;
            }

            string whereClause = $@"
                WHERE 
                    nt.name_tovar_pk ILIKE '%{text.Replace("'", "''")}%' 
                    OR c.kategory_pk ILIKE '%{text.Replace("'", "''")}%' 
                    OR t.opisanie ILIKE '%{text.Replace("'", "''")}%' 
                    OR pr.proizvoditel_pk ILIKE '%{text.Replace("'", "''")}%' 
                    OR p.postavshik_pk ILIKE '%{text.Replace("'", "''")}%'";

            LoadData(GetBaseQuery() + whereClause);
        }

        private void btnAdd_Click(object sender, EventArgs e) => MessageBox.Show("Добавить товар");
        private void btnEdit_Click(object sender, EventArgs e) => MessageBox.Show("Редактировать товар");

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                MessageBox.Show("Товар удален");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Close();
        }
    }
}
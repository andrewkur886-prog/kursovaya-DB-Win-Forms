using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kursovaya2._0
{
    public partial class Task3_sql : Form
    {
        public Task3_sql()
        {
            InitializeComponent();
        }





        private void buttonTask3_sqlExe_Click(object sender, EventArgs e)
        {
            string connString = Properties.Settings.Default.DbConnectionString;

            string sql = @" SELECT 
	                            St.storehouse_id
                            FROM Storehouses AS St
                            WHERE NOT EXISTS(
	                            SELECT 1
	                            FROM Customers AS C
	                            WHERE address = 'Kazan' AND NOT EXISTS(
                                    SELECT 1
					                FROM Shipment AS Sh
                                    WHERE Sh.customer_id = C.customer_id AND St.storehouse_id = Sh.storehouse_id 
                                        AND Sh.quantity >100))";

            try
            {
                using (Npgsql.NpgsqlConnection conn = new Npgsql.NpgsqlConnection(connString))
                {
                    conn.Open();

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridViewTask3_sql.DataSource = dt;

                        SetRussianHeaders(dataGridViewTask3_sql);

                        dataGridViewTask3_sql.AutoGenerateColumns = true;
                        dataGridViewTask3_sql.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка\n" + ex.Message);
            }
        }



        private void SetRussianHeaders(DataGridView dataGridView)
        {
            var headers = new Dictionary<string, string>
            {
                { "customer_id", "Код покупателя" },
                { "customer_name", "Наименование покупателя" },
                { "address", "Адрес покупателя" },
                { "storehouse_id", "Код склада" },
                { "manager", "Фамилия материально ответственного лица" },
                { "shipment_code", "№ документа об отгрузке" },
                { "product_id", "Код товара" },
                { "measure", "Ед. изм." },
                { "quantity", "Количество" },
                { "shipment_date", "Дата отгрузки" }
            };


            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                if (headers.ContainsKey(col.Name))
                    col.HeaderText = headers[col.Name];

            }
        }


    }
}

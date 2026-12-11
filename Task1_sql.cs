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
    public partial class Task1_sql : Form
    {
        public Task1_sql()
        {
            InitializeComponent();
        }

        private void Task1_sql_Load(object sender, EventArgs e)
        {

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

        private void buttonTask1_sqlExe_Click_1(object sender, EventArgs e)
        {

            string connString = Properties.Settings.Default.DbConnectionString;

            string sql = @" SELECT 
                                Sh.storehouse_id,
                                C.customer_name,
                                C.address,
                                Sh.product_id
                            FROM Shipment AS sh
                            JOIN Customers AS C ON Sh.customer_id = C.customer_id
                            WHERE Sh.shipment_date > @date";




            try
            {
                DateTime date = dateTimePickerTask1_sql.Value; //достаем дату
                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    using (NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);

                        using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))//здесь тоже не делаем адаптер полем
                        {
                            DataTable dt = new DataTable();//создаем временную таблицу, в которую подтянем результаты 
                            adapter.Fill(dt);


                            dataGridViewTask1_sql.DataSource = dt;


                            SetRussianHeaders(dataGridViewTask1_sql);

                            dataGridViewTask1_sql.AutoGenerateColumns = true;
                            dataGridViewTask1_sql.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка\n" + ex.Message);
            }
        }
    }
}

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
    public partial class Task2 : Form
    {
        public Task2()
        {
            InitializeComponent();
        }

        private void Task2_Load(object sender, EventArgs e)
        {
            string connString = Properties.Settings.Default.DbConnectionString;


            //решил не прописывать джоины, а воспользоваться созданным VIEW
            string sql = @" SELECT
	                            storehouse_id,
	                            manager,
	                            customer_name,
	                            ROW_NUMBER() OVER(PARTITION BY customer_id ORDER BY shipment_date, shipment_code) AS number_shipment,
	                            COUNT(customer_id) OVER(PARTITION BY customer_id) AS count_shipment
                            FROM all_Info";


            try
            {
                using (Npgsql.NpgsqlConnection conn = new Npgsql.NpgsqlConnection(connString))
                {
                    conn.Open();



                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, conn))//все по аналогии с заданием 1
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);


                        dataGridViewTask2.DataSource = dt;
                        SetRussianHeaders(dataGridViewTask2);
                        dataGridViewTask2.AutoGenerateColumns = true;
                        dataGridViewTask2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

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
                { "storehouse_ID", "Код склада" },
                { "manager", "Фамилия материально ответственного лица" },
                { "customer_name", "Наименование покупателя" },
                { "number_shipment", "Номер отгрузки для покупателя" },
                { "count_shipment", "Количество отгрузок для покупателя" }
            };


            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                if (headers.ContainsKey(col.Name))
                    col.HeaderText = headers[col.Name];

            }
        }


    }
}

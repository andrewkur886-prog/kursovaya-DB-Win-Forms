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
    public partial class ViewForm : Form
    {
        public ViewForm()
        {
            InitializeComponent();
        }


        private void ViewForm_Load(object sender, EventArgs e)
        {
            string connString = Properties.Settings.Default.DbConnectionString;

            //используем VIEW
            string sql = @" SELECT 
                                storehouse_id,
		                        manager,
		                        shipment_code,
		                        customer_id,
		                        customer_name,
		                        address,
		                        product_id,
		                        measure,
		                        quantity,
		                        shipment_date 
                            FROM all_Info;";

            
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, conn))//не делаем адапер полем класса и не создаем dataSet
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);


                        dataGridViewAllInfo.DataSource = dt;


                        dataGridViewAllInfo.AutoGenerateColumns = true;
                        dataGridViewAllInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        SetRussianHeaders(dataGridViewAllInfo);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка" + ex.Message);
            }
        }



        //метод переименования столбцов 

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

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
    public partial class AltForm : Form
    {
        private DataSet MyDataSet;
        private NpgsqlDataAdapter adapterCustomersAlt;
        private NpgsqlDataAdapter adapterStorehousesAlt;
        private NpgsqlDataAdapter adapterShipmentAlt;



        // Конструктор формы. Инициализирует компоненты и создает пустые объекты DataSet и BindingSource.
        public AltForm()
        {
            InitializeComponent();
            MyDataSet = new DataSet();
            adapterCustomersAlt = new NpgsqlDataAdapter();
            adapterStorehousesAlt = new NpgsqlDataAdapter();
            adapterShipmentAlt = new NpgsqlDataAdapter();
        }

        // Обработчик загрузки формы. Выполняет основную инициализацию: настройку адаптеров, 
        // загрузку данных в DataSet, настройку связей и визуального отображения.
        private void AltForm_Load(object sender, EventArgs e)
        {
            try
            {
                string connString = Properties.Settings.Default.DbConnectionString;

                string sql_cust = @"    SELECT 
                                            customer_id,
                                            customer_name,
                                            address
                                        FROM Customers";
                adapterCustomersAlt = new NpgsqlDataAdapter(sql_cust, connString);
                new NpgsqlCommandBuilder(adapterCustomersAlt);


                string sql_strhst = @"  SELECT 
                                            storehouse_id,
                                            manager
                                        FROM Storehouses";
                adapterStorehousesAlt = new NpgsqlDataAdapter(sql_strhst, connString);
                new NpgsqlCommandBuilder(adapterStorehousesAlt);



                string sql_ship = @"    SELECT 
                                            storehouse_id,
                                            shipment_code,
                                            customer_id,
                                            product_id,
                                            measure,
                                            quantity,
                                            shipment_date
                                        FROM Shipment";
                adapterShipmentAlt = new NpgsqlDataAdapter(sql_ship, connString);
                new NpgsqlCommandBuilder(adapterShipmentAlt);


                fillDataSet();

                dataGridViewAltForm.AutoGenerateColumns = true;
                dataGridViewAltForm.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных из БД:\n" + ex.Message);
            }
        }




        //метод запонения таблиц в DataSet
        private void fillDataSet()
        {
            adapterStorehousesAlt.Fill(MyDataSet, "Storehouses");
            adapterCustomersAlt.Fill(MyDataSet, "Customers");
            adapterShipmentAlt.Fill(MyDataSet, "Shipment");
        }


        //метод перевода столбцов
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




        private void buttonAltSrths_Click(object sender, EventArgs e)
        {
            dataGridViewAltForm.DataSource = MyDataSet.Tables["Storehouses"];
            labelTableName.Text = "Склады";
            SetRussianHeaders(dataGridViewAltForm);

        }

        private void buttonAltCust_Click(object sender, EventArgs e)
        {
            dataGridViewAltForm.DataSource = MyDataSet.Tables["Customers"];
            labelTableName.Text = "Покупатели";
            SetRussianHeaders(dataGridViewAltForm);
        }

        private void buttonAltShip_Click(object sender, EventArgs e)
        {
            dataGridViewAltForm.DataSource = MyDataSet.Tables["Shipment"];
            labelTableName.Text = "Отгрузки";
            SetRussianHeaders(dataGridViewAltForm);
        }

        private void buttonAltSave_Click(object sender, EventArgs e)
        {
            try
            {


                adapterCustomersAlt.Update(MyDataSet, "Customers");
                adapterStorehousesAlt.Update(MyDataSet, "Storehouses");
                adapterShipmentAlt.Update(MyDataSet, "Shipment");

                MessageBox.Show("Изменения сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка\n" + ex.Message);
            }

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

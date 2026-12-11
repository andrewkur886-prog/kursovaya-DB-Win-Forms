using Npgsql;
using System.Collections.Specialized;
using System.Data;
using System.Threading.Tasks;

namespace kursovaya2._0
{
    public partial class Form1 : Form
    {
        private DataSet MyDataSet;
        private NpgsqlDataAdapter adapterCustomers;
        private NpgsqlDataAdapter adapterStorehouses;
        private NpgsqlDataAdapter adapterShipment;

        private BindingSource bsCustomers;
        private BindingSource bsStorehouses;
        private BindingSource bsShipment;






        // Конструктор формы. Инициализирует компоненты и создает пустые объекты DataSet и BindingSource.
        public Form1()
        {
            InitializeComponent();

            MyDataSet = new DataSet();
            bsCustomers = new BindingSource();
            bsStorehouses = new BindingSource();
            bsShipment = new BindingSource();
        }







        // Обработчик загрузки формы. Выполняет основную инициализацию: настройку адаптеров, 
        // загрузку данных в DataSet, настройку связей и визуального отображения.
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string connString = Properties.Settings.Default.DbConnectionString;


                string sql_cust = @"    SELECT 
                                            customer_id,
                                            customer_name,
                                            address
                                        FROM Customers";
                adapterCustomers = new NpgsqlDataAdapter(sql_cust, connString);
                new NpgsqlCommandBuilder(adapterCustomers);


                string sql_strhst = @"  SELECT 
                                            storehouse_id,
                                            manager
                                        FROM Storehouses";
                adapterStorehouses = new NpgsqlDataAdapter(sql_strhst, connString);
                new NpgsqlCommandBuilder(adapterStorehouses);



                string sql_ship = @"    SELECT 
                                            storehouse_id,
                                            shipment_code,
                                            customer_id,
                                            product_id,
                                            measure,
                                            quantity,
                                            shipment_date
                                        FROM Shipment";
                adapterShipment = new NpgsqlDataAdapter(sql_ship, connString);
                new NpgsqlCommandBuilder(adapterShipment);


                fillDataSet();

                bsCustomers.DataSource = MyDataSet.Tables["Customers"];
                bsStorehouses.DataSource = MyDataSet.Tables["Storehouses"];
                bsShipment.DataSource = MyDataSet.Tables["Shipment"];


                DataColumn parentColCust = MyDataSet.Tables["Customers"].Columns["customer_id"];
                DataColumn childColShip = MyDataSet.Tables["Shipment"].Columns["customer_id"];
                DataRelation relationCustShip = new DataRelation("CustShipment", parentColCust, childColShip, false);
                MyDataSet.Relations.Add(relationCustShip);


                DataColumn parentColStrhs = MyDataSet.Tables["Storehouses"].Columns["storehouse_id"];
                DataColumn childColShip2 = MyDataSet.Tables["Shipment"].Columns["storehouse_id"];
                DataRelation relationStrhsShip = new DataRelation("StrhsShipment", parentColStrhs, childColShip2, false);
                MyDataSet.Relations.Add(relationStrhsShip);



                dataGridViewForm1Cust.DataSource = bsCustomers;
                dataGridViewForm1Storehouses.DataSource = bsStorehouses;
                dataGridViewForm1Ship.DataSource = bsShipment;



                //создаем для Customers в MyDataSet вычисляемую колонку
                if (!MyDataSet.Tables["Customers"].Columns.Contains("DisplayName"))
                {
                    MyDataSet.Tables["Customers"].Columns.Add("DisplayName",
                        typeof(string), "ISNULL(customer_name, 'Без имени') + ' (' + customer_id + ')'");
                }
                //ISNULL - аналог COALESCE для выражений dataTable

                /* зачем это? Я считаю что, если мы будем показывать вместо customer_id customer_name, то это будет 
                приводить к путаннице
                я понимаю, что, возможно, customer_name предполагалось считать названиями компаний
                в моем же исполнении это физ лица
                здесь могут быть однофамильцы
                Так же поле customer_name может быть NULL(допустим заказчик пожелал остаться анонимом)
                поэтому для клиентской части было бы полезно видеть не только name но и id чтобы не было путанницы*/



                //создаем для Storehouses в MyDataSet вычисляемую колонку
                if (!MyDataSet.Tables["Storehouses"].Columns.Contains("DisplayManager"))
                {
                    MyDataSet.Tables["Storehouses"].Columns.Add("DisplayManager",
                        typeof(string), "storehouse_id + ' (' + manager + ')'");
                }


                RestoreLookupColumn();
                SetRussianHeaders();


                //чтобы столбцы делили поровну пространство на dataGrid
                dataGridViewForm1Cust.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewForm1Storehouses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewForm1Ship.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных из БД:\n" + ex.Message);
            }
        }







        // Создает и настраивает Lookup-колонки (ComboBox) для таблицы Отгрузок.
        private void RestoreLookupColumn()
        {
            // Если колонка уже есть, ничего не делаем
            if (dataGridViewForm1Ship.Columns.Contains("CustomerLookup") && dataGridViewForm1Ship.Columns.Contains("StrhsLookup")) return;

            /* Создадим Lookup поле для Shipment вместо customer_id*/
            if (dataGridViewForm1Ship.Columns["customer_id"] != null)
            {
                dataGridViewForm1Ship.Columns["customer_id"].Visible = false;
            }

            int indexCust = dataGridViewForm1Ship.Columns["customer_id"].Index;

            dataGridViewForm1Cust.Columns["DisplayName"].Visible = false;



            //cоздаем выпадающий список
            DataGridViewComboBoxColumn comboColCust = new DataGridViewComboBoxColumn();
            comboColCust.Name = "CustomerLookup"; 
            comboColCust.HeaderText = "Покупатель";
            comboColCust.DataSource = bsCustomers;
            comboColCust.DisplayMember = "DisplayName"; //вычисляемая колонка, которая уже должна лежать в дата сэт
            comboColCust.ValueMember = "customer_id";
            comboColCust.DataPropertyName = "customer_id";//какое поле в таблице Shipment заполнять

            //добавляем колонку в таблицу на нужное место
            dataGridViewForm1Ship.Columns.Insert(indexCust, comboColCust);



            /* Создадим Lookup поле для Shipment. Будем отобрать не просто номер склада, добавим еще и ответственного*/
            if (dataGridViewForm1Ship.Columns["storehouse_id"] != null)
            {
                dataGridViewForm1Ship.Columns["storehouse_id"].Visible = false;
            }

            int indexStrhs = dataGridViewForm1Ship.Columns["storehouse_id"].Index;


            dataGridViewForm1Storehouses.Columns["DisplayManager"].Visible = false;


            //cоздаем выпадающий список
            DataGridViewComboBoxColumn comboColStrhs = new DataGridViewComboBoxColumn();
            comboColStrhs.Name = "StrhsLookup";
            comboColStrhs.HeaderText = "Склад";
            comboColStrhs.DataSource = bsStorehouses;
            comboColStrhs.DisplayMember = "DisplayManager"; //вычисляемая колонка, которая уже должна лежать в дата сэт
            comboColStrhs.ValueMember = "storehouse_id";
            comboColStrhs.DataPropertyName = "storehouse_id";//какое поле в таблице Shipment заполнять

            //добавляем колонку в таблицу
            dataGridViewForm1Ship.Columns.Insert(indexStrhs, comboColStrhs);


        }







        private void dataGridViewForm1Cust_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                //Если кликнули по заголовку, выходим
                if (e.RowIndex < 0) return;

                //cоздаем фильтрующий BindingSource
                BindingSource bsDetail = new BindingSource();
                bsDetail.DataSource = bsCustomers;

                //фильтрует по связи DataRelation relationCustShip "CustShipment"
                bsDetail.DataMember = "CustShipment";

                //Подключаем отфильтрованный источник
                dataGridViewForm1Ship.DataSource = bsDetail;

                //Восстанавливаем Lookup-колонки, потому что обычно при замене источноки у dataGrid они слетают
                RestoreLookupColumn();
                SetRussianHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка!\n" + ex.Message);
            }


        }

        private void dataGridViewForm1Storehouses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //Если кликнули по заголовку, выходим
                if (e.RowIndex < 0) return;

                //cоздаем фильтрующий BindingSource
                BindingSource bsDetail = new BindingSource();
                bsDetail.DataSource = bsStorehouses;

                //фильтрует по связи DataRelation relationCustShip "StrhsShipment"
                bsDetail.DataMember = "StrhsShipment";

                //Подключаем отфильтрованный источник
                dataGridViewForm1Ship.DataSource = bsDetail;

                //Восстанавливаем Lookup-колонки, потому что обычно при замене источноки у dataGrid они слетают
                RestoreLookupColumn();
                SetRussianHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка!\n" + ex.Message);
            }

        }



        //Метод переименования колонок на русский
        private void SetRussianHeaders()
        {
            //так скажем словать для перевода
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

            // Для каждой таблицы перебираем колонки и меняем заголовки
            foreach(DataGridViewColumn col in dataGridViewForm1Cust.Columns)
            {
                if (headers.ContainsKey(col.Name))
                    col.HeaderText = headers[col.Name];
            }

            foreach(DataGridViewColumn col in dataGridViewForm1Ship.Columns)
            {
                if (headers.ContainsKey(col.Name))
                    col.HeaderText = headers[col.Name];
            }

            foreach(DataGridViewColumn col in dataGridViewForm1Storehouses.Columns)
            {
                if (headers.ContainsKey(col.Name))
                    col.HeaderText = headers[col.Name];
            }
        }

        private void dataGridViewForm1Ship_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dataGridViewForm1Ship.CurrentCell != null)
            {
                //если существует выбранная ячейка
                int nRow = dataGridViewForm1Ship.CurrentCell.RowIndex;
                //первая строка
                if (nRow == 0)
                {
                    buttonPrev.Enabled = false;
                    buttonFirst.Enabled = false;
                }
                else
                {
                    buttonPrev.Enabled = true;
                    buttonFirst.Enabled = true;
                }
                //последняя строка
                if (nRow == dataGridViewForm1Ship.RowCount - 1)
                {
                    buttonNext.Enabled = false;
                    buttonLast.Enabled = false;
                }
                else
                {
                    buttonNext.Enabled = true;
                    buttonLast.Enabled = true;
                }
            }
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {

            var nRow = dataGridViewForm1Ship.CurrentCell.RowIndex;
            var nCol = dataGridViewForm1Ship.CurrentCell.ColumnIndex;

            if (nRow < dataGridViewForm1Ship.RowCount - 1)
                dataGridViewForm1Ship.CurrentCell = dataGridViewForm1Ship[nCol, ++nRow];
        }

        private void buttonPrev_Click(object sender, EventArgs e)
        {
            var nRow = dataGridViewForm1Ship.CurrentCell.RowIndex;
            var nCol = dataGridViewForm1Ship.CurrentCell.ColumnIndex;

            if (nRow > 0)
                dataGridViewForm1Ship.CurrentCell = dataGridViewForm1Ship[nCol, --nRow];
        }

        private void buttonFirst_Click(object sender, EventArgs e)
        {
            var nCol = dataGridViewForm1Ship.CurrentCell.ColumnIndex;
            dataGridViewForm1Ship.CurrentCell = dataGridViewForm1Ship[nCol, 0];
        }

        private void buttonLast_Click(object sender, EventArgs e)
        {
            var nCol = dataGridViewForm1Ship.CurrentCell.ColumnIndex;
            dataGridViewForm1Ship.CurrentCell = dataGridViewForm1Ship[nCol, dataGridViewForm1Ship.RowCount - 1];
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

            try
            {
                //если не нажали enter после изменения
                bsCustomers.EndEdit();
                bsStorehouses.EndEdit();
                bsShipment.EndEdit();


                adapterCustomers.Update(MyDataSet, "Customers");
                adapterStorehouses.Update(MyDataSet, "Storehouses");
                adapterShipment.Update(MyDataSet, "Shipment");

                MessageBox.Show("Изменения сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка\n" + ex.Message);
            }

        }




        //Метод заполнения таблиц в DataSet
        private void fillDataSet()
        {
            adapterStorehouses.Fill(MyDataSet, "Storehouses");
            adapterCustomers.Fill(MyDataSet, "Customers");
            adapterShipment.Fill(MyDataSet, "Shipment");
        }



        
        private void buttonRefresh_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Вы уверены, что хотите обновить данные таблиц? Все несохраненные изменения будут потеряны", "Подтверждение", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dataSetRefresh();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка\n" + ex.Message);
                }
            }
        }


        //метод перезаполенения таблиц в DataSet
        private void dataSetRefresh()
        {
            //Отменяем все изменения которые висят в памяти
            MyDataSet.Tables["Shipment"].RejectChanges();
            MyDataSet.Tables["Customers"].RejectChanges();
            MyDataSet.Tables["Storehouses"].RejectChanges();


            MyDataSet.Tables["Shipment"].Clear();
            MyDataSet.Tables["Customers"].Clear();
            MyDataSet.Tables["Storehouses"].Clear();


            fillDataSet();
        }


        private void buttonResetMasterDetail_Click(object sender, EventArgs e)
        {
            dataGridViewForm1Ship.DataSource = bsShipment;
            RestoreLookupColumn();
            SetRussianHeaders();
        }


        private void dataGridViewForm1Ship_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewForm1Ship.CurrentRow.Index < 0)
                return;

            textBoxProdId.Text = dataGridViewForm1Ship.CurrentRow.Cells["product_id"].Value.ToString();
        }


        private void buttonProcExe_Click(object sender, EventArgs e)
        {
            try
            {
                string connString = Properties.Settings.Default.DbConnectionString;

                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();


                    using (NpgsqlCommand cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.StoredProcedure;//тип - хранимая процедура
                        cmd.CommandText = "product_analytics";
                        int prod_id = Convert.ToInt32(textBoxProdId.Text);//входным параметорм будет значение из textBox

                        cmd.Parameters.AddWithValue("pr_product_id", prod_id);

                        //добавим выходные параметры
                        NpgsqlParameter count_shipped = new NpgsqlParameter("pr_count_shipped", NpgsqlTypes.NpgsqlDbType.Integer);
                        count_shipped.Direction = ParameterDirection.Output;

                        NpgsqlParameter sum_quantity = new NpgsqlParameter("pr_sum_quantity", NpgsqlTypes.NpgsqlDbType.Integer);
                        sum_quantity.Direction = ParameterDirection.Output;

                        NpgsqlParameter measure = new NpgsqlParameter("pr_measure", NpgsqlTypes.NpgsqlDbType.Varchar);
                        measure.Direction = ParameterDirection.Output;

                        NpgsqlParameter dist_strhs = new NpgsqlParameter("pr_dist_strhs", NpgsqlTypes.NpgsqlDbType.Integer);
                        dist_strhs.Direction = ParameterDirection.Output;

                        cmd.Parameters.Add(count_shipped);
                        cmd.Parameters.Add(sum_quantity);
                        cmd.Parameters.Add(measure);
                        cmd.Parameters.Add(dist_strhs);



                        cmd.ExecuteNonQuery();

                        //достаем значения
                        int count_shipped_res = Convert.ToInt32(count_shipped.Value);
                        int sum_quantity_res = Convert.ToInt32(sum_quantity.Value);
                        string measure_res = Convert.ToString(measure.Value);
                        int dist_strhs_res = Convert.ToInt32(dist_strhs.Value);


                        labelResultProc.Text = "Отгрузок: " + count_shipped_res + "  Кол - во: " + sum_quantity_res
                            + " " + measure_res + "  Кол - во складов, на которые отгружали товар: " + dist_strhs_res;

                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void альтернативнаяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var alt = new AltForm();
            alt.ShowDialog();
            dataSetRefresh();

        }

        private void vIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var all = new ViewForm();
            all.ShowDialog();
        }




        private void task1SQLToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Task1_sql t1 = new Task1_sql();
            t1.ShowDialog();
        }

        private void task1ORMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Task1_ormcs t1_orm = new Task1_ormcs();
            t1_orm.ShowDialog();

        }

        private void task2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Task2 t2 = new Task2();
            t2.ShowDialog();
        }

        private void task3SQLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Task3_sql t3_s = new Task3_sql();
            t3_s.ShowDialog();
        }

        private void task3ORMToolStripMenuItem_Click(object sender, EventArgs e)
        { 
            Task3_orm t3_o = new Task3_orm();
            t3_o.ShowDialog();
        }




    }
}

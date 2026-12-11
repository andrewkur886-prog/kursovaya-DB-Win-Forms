using kursovaya2._0.Models;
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
    public partial class Task1_ormcs : Form
    {
        public Task1_ormcs()
        {
            InitializeComponent();
        }

        private void buttonTask1_orm_Click(object sender, EventArgs e)
        {

            List<Task1_result> results = new List<Task1_result>();
            DateTime shipment_Date = dateTimePickerTask1_orm.Value;

            using (var db = new KursContext())
            {
                foreach (var sh in db.Shipments.ToList())
                {

                    if (sh.ShipmentDate > DateOnly.FromDateTime(shipment_Date))
                    {
                        foreach (var c in db.Customers.ToList())
                        {
                            if (c.CustomerId == sh.CustomerId)
                            {
                                Task1_result row = new Task1_result();
                                row.storehouse_ID = sh.StorehouseId;
                                row.customer_NAME = c.CustomerName;
                                row.customer_Address = c.Address;
                                row.product_ID = sh.ProductId;
                                results.Add(row);

                                break;
                            }
                        }
                    }

                }
            }

            dataGridViewTask1_orm.AutoGenerateColumns = true;

            dataGridViewTask1_orm.DataSource = results;


            SetRussianHeaders(dataGridViewTask1_orm);

            dataGridViewTask1_orm.AutoGenerateColumns = true;
            dataGridViewTask1_orm.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }





        private void SetRussianHeaders(DataGridView dataGridView)
        {
            var headers = new Dictionary<string, string>
            {
                { "storehouse_ID", "Код склада" },
                { "customer_NAME", "Наименование покупателя" },
                { "customer_Address", "Адрес покупателя" },
                { "product_ID", "Код товара" }
            };


            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                if (headers.ContainsKey(col.Name))
                    col.HeaderText = headers[col.Name];

            }
        }
    }
}

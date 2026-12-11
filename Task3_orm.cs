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
    public partial class Task3_orm : Form
    {
        public Task3_orm()
        {
            InitializeComponent();
        }

        private void buttonTask3_ormExe_Click(object sender, EventArgs e)
        {
            try
            {
                KursContext db = new KursContext();

                List<Task3_result> result = new List<Task3_result>();

                var cust = db.Customers.ToList();
                var strhs = db.Storehouses.ToList();
                var shipm = db.Shipments.ToList();


                for (int i = 0; i < strhs.Count; i++)
                {
                    bool t = true;

                    for (int j = 0; t && j < cust.Count; j++)
                    {
                        if (cust[j].Address == "Kazan")
                        {
                            bool f = false;

                            for (int k = 0; !f && k < shipm.Count; k++)
                            {
                                if (shipm[k].StorehouseId == strhs[i].StorehouseId && shipm[k].CustomerId == cust[j].CustomerId && shipm[k].Quantity > 100)
                                    f = true;
                            }

                            t = f;//если у нас из казани, то смотрим правда ли существует такая отгрузка на этот склад от него
                            //если существует то t останется true и будем дальше смотреть остальных покупателей, тк условие должно выполнится для всех
                        }
                    }

                    if (t)
                    {
                        Task3_result row = new Task3_result();
                        row.StorehouseID = strhs[i].StorehouseId;

                        result.Add(row);
                    }


                }
                dataGridViewTask3_orm.AutoGenerateColumns = true;

                dataGridViewTask3_orm.DataSource = result;

                dataGridViewTask3_orm.Columns["StorehouseID"].HeaderText = "Номер склада";

                dataGridViewTask3_orm.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка!\n" + ex.Message);
            }
        }

    }
}

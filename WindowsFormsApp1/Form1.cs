using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Helper;
using FreeSql;
using Entity;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            FreeSQLHelper.Init("DataSource=3.db",DataType.Sqlite);
            dataGridView1.DataSource = FreeSQLHelper.Instance.Select<User>().ToList();


        }
    }
}

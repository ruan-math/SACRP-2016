using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SACRP
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: esta linha de código carrega dados na tabela 'veiculosDataSet.cadastro'. Você pode movê-la ou removê-la conforme necessário.
            string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=veiculos.accdb";
            string query = "SELECT * From cadastro";
            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                using (OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn))
                {
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.EndEdit();
                ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).EndEdit();
                Validate();
                cadastroBindingSource.EndEdit();
                cadastroTableAdapter.Update(veiculosDataSet.cadastro);
                MessageBox.Show("Atualizado!");
                cadastroTableAdapter.Fill(veiculosDataSet.cadastro);

            }
            catch (System.Exception)
            {
                MessageBox.Show("Falha na atualização");
            }
        }
    }
}

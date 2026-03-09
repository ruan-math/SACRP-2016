using Emgu.CV;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Emgu.CV.CvEnum;
using System.IO;
using openalprnet;
using System.Net;
using System.Data.OleDb;
using System.Diagnostics;

namespace SACRP
{
    public partial class Form1 : Form
    {
        private VideoCapture capture;
        private Thread thread1;
        private Thread thread2;
        private Thread thread3;
        private Mat frame;
        public string output;
        private bool alpr_on = true;
        public static string pdetect = "";
        public static string placa = "";
        public static string modelo = "";
        public static string cor = "";
        public static string proprietario = "";
        public static string setor = "";
        public static string cargo = "";
        public static string cancela = "Fechada";
        private bool iflag = true;
        private bool debug = false;

        public Form1()
        {
            InitializeComponent();
        }

        public void Display()
        {
            while (capture != null && capture.IsOpened)
            {
                frame = capture.QueryFrame();
                if (frame != null)
                {
                    imageBox1.Image = frame;
                }
                else
                {
                    if (debug)
                    {
                        capture = new VideoCapture("Video20180427_125749.avi");
                    }
                    else
                    {
                        capture = new VideoCapture("rtsp://admin:410405@192.168.212.39:554");
                    }
                }
                if (debug)
                {
                    Thread.Sleep(29);
                }
            }           
        }

        private void Gate()
        {
            string registro = "";
            while (true)
            {
                if (cancela == "Aberta")
                {
                    registro = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss ") + placa + " " + modelo + " " + cor + " " + proprietario + " " + setor + "\r\n";
                    File.AppendAllText("acesso_permitido.txt", registro);
                    
                    // Simulação de abertura de cancela
                    this.Invoke((MethodInvoker)delegate {
                        button1.BackColor = Color.Green;
                    });
                    
                    Thread.Sleep(3000); // Tempo da cancela aberta
                    
                    cancela = "Fechada";
                    this.Invoke((MethodInvoker)delegate {
                        button1.BackColor = Color.Red;
                    });
                    
                    placa = "";
                    modelo = "";
                    cor = "";
                    proprietario = "";
                    setor = "";
                }
                Thread.Sleep(100);
            }
        }

        private void Recogn()
        {
            var alpr = new AlprNet("br", "./openalpr.conf", "./runtime_data");
            string prepete = "";
            if (!alpr.IsLoaded())
            {
                output = "OpenAlpr failed to load!";
                return;
            }

            alpr.TopN = 15;

            while (alpr_on)
            {
                if (frame != null)
                {
                    frame.Save("./img.jpg");
                    iflag = true;
                }

                Thread.Sleep(100);
                if (!File.Exists("./img.jpg")) continue;

                var results = alpr.Recognize("./img.jpg");

                if (results.Plates.Count > 0)
                {
                    string fileName = "acessos_images/acesso_" + DateTime.Now.ToString(@"yy-MM-dd_HH-mm-ss") + ".jpg";
                    if (!Directory.Exists("acessos_images")) Directory.CreateDirectory("acessos_images");
                    
                    if (!(File.Exists(fileName)))
                    {
                        File.Copy(@"img.jpg", fileName, true);
                    }

                    output = "Veículo detectado às " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + " \r\n";
 
                    foreach (var result in results.Plates)
                    {
                        output += "Placa processada em " + Math.Round(result.ProcessingTimeMs, 2) + " ms\r\n";
                        output += "Placa\t\tConfiança\tBR\r\n";
                        
                        if (iflag)
                        {
                            int i = 0;
                            foreach (var plate in result.TopNPlates)
                            {
                                i++;
                                string pmatch = plate.MatchesTemplate ? "Sim" : "Não";
                                output += plate.Characters + "\t\t" + Math.Round(plate.OverallConfidence, 2) + "%\t\t" + pmatch + "\r\n";
                                
                                if ((i == 1) || (plate.MatchesTemplate))
                                { 
                                    if (plate.Characters.Length < 7) continue;
                                    
                                    string pletters = plate.Characters.Substring(0, 3);
                                    string pnumbers = plate.Characters.Substring(3, 4);

                                    // Normalização de caracteres comuns em OCR
                                    pnumbers = pnumbers.Replace("O", "0").Replace("Q", "0").Replace("I", "1").Replace("Z", "2").Replace("S", "5").Replace("G", "6").Replace("B", "8");
                                    pletters = pletters.Replace("0", "O").Replace("1", "I").Replace("2", "Z").Replace("5", "S").Replace("6", "G").Replace("8", "B");
                                    
                                    pdetect = pletters + pnumbers;
                                        
                                    if (prepete != pdetect)
                                    {
                                        Search();
                                        prepete = pdetect;
                                    }
                                }
                            }
                            iflag = false;
                        }
                    }
                    File.AppendAllText("rawdata.txt", DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + " \r\n" + output);
                }
            }
        }

        public void Search()
        {
            string disp;
            bool found = false;

            this.Invoke((MethodInvoker)delegate {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].Cells[1].Value != null)
                    {
                        disp = dataGridView1.Rows[i].Cells[1].Value.ToString().Trim().ToUpper();
                        if (disp == pdetect.Trim().ToUpper())
                        {
                            placa = disp;
                            modelo = dataGridView1.Rows[i].Cells[2].Value?.ToString() ?? "";
                            cor = dataGridView1.Rows[i].Cells[3].Value?.ToString() ?? "";
                            proprietario = dataGridView1.Rows[i].Cells[4].Value?.ToString() ?? "";
                            setor = dataGridView1.Rows[i].Cells[5].Value?.ToString() ?? "";
                            found = true;
                            break;
                        }
                    }
                }
            });

            if (found)
            {
                cancela = "Aberta";
            }
            else
            {
                string registro = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss ") + pdetect + " placa não cadastrada \r\n";
                File.AppendAllText("acesso_negado.txt", registro);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try {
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
            } catch (Exception ex) {
                MessageBox.Show("Erro ao carregar banco de dados: " + ex.Message);
            }

            if (debug)
            {
                capture = new VideoCapture("Video20180427_125749.avi");
            }
            else
            {
                capture = new VideoCapture("rtsp://admin:410405@192.168.212.39:554");
            }

            thread1 = new Thread(Display);
            thread1.IsBackground = true;
            thread1.Start();

            thread2 = new Thread(Recogn);
            thread2.IsBackground = true;
            thread2.Start();

            thread3 = new Thread(Gate);
            thread3.IsBackground = true;
            thread3.Start();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            alpr_on = false;
            if (capture != null)
            {
                capture.Dispose();
            }
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void imageBox1_Click(object sender, EventArgs e)
        {
            if (frame != null) {
                string fileName = "img_" + DateTime.Now.ToString(@"yy-MM-dd_HH-mm-ss") + ".jpg";
                frame.Save(fileName);
                MessageBox.Show("Foto salva!");
            }
        }

        private void iniciarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alpr_on = true;
        }

        private void pararToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alpr_on = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            textBox1.Text = output;
            textBox2.Text = placa;
            textBox4.Text = modelo;
            textBox5.Text = cor;
            textBox6.Text = proprietario;
            textBox7.Text = setor;
            textBox3.Text = cancela;
        }

        private void novoCadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2();
            frm2.Show();
        }
    }
}

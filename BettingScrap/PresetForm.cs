using BettingScrap.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BettingScrap
{
    public partial class PresetForm : Form
    {
        string path = Path.GetDirectoryName(Application.ExecutablePath);
        MainFrom mainform;
        public PresetForm(MainFrom mainForm)
        {
            InitializeComponent();
            mainform = mainForm;

           // tbEatOrdersDelay.Text = Settings.Default.EatOrderDelayMS.ToString();
        }

        private void DisplayPresetting(DataGridView dgv, string filename)
        {
            dgv.Rows.Clear();
            using (StreamReader readtext = new StreamReader(filename))
            {
                string readMeText = null;
                while ((readMeText = readtext.ReadLine()) != null)
                {
                    int row = dgv.Rows.Add();
                    string[] prebets = readMeText.Split('\t');
                    string action = prebets[0];
                    string win = prebets[1];
                    string plc = prebets[2];
                    string tickets = prebets[3];
                    string price = prebets[4];
                    string min = prebets[5];
                    string max = prebets[6];
                    if (action == "check")
                    {
                        dgv.Rows[row].Cells[0].Value = true;
                    }
                    else
                    {
                        dgv.Rows[row].Cells[0].Value = false;
                    }

                    dgv.Rows[row].Cells[1].Value = win;
                    dgv.Rows[row].Cells[2].Value = plc;
                    dgv.Rows[row].Cells[3].Value = tickets;
                    dgv.Rows[row].Cells[4].Value = price;
                    dgv.Rows[row].Cells[5].Value = min;
                    dgv.Rows[row].Cells[6].Value = max;
                }
            }

        }
   
        private void PresetForm_Load(object sender, EventArgs e)
        {

            using (StreamReader readtext = new StreamReader(path + "\\auto_times.txt"))
            {
                string readMeText = null;
                int k = 0;
                while ((readMeText = readtext.ReadLine()) != null)
                {

                    if (k==0)
                    {
                        textBox1.Text = readMeText;
                    }
                    if (k==1)
                    {
                        textBox2.Text = readMeText;
                        break;
                    }

                    k++;
                }
            }

            DisplayPresetting(betDgv, path + "\\prebet.txt");
            DisplayPresetting(eatDgv, path + "\\preeat.txt");
            DisplayPresetting(eatDgv1, path + "\\preeat1.txt");
            DisplayPresetting(eatDgv2, path + "\\preeat2.txt");
            DisplayPresetting(dataGridView2, path + "\\preautobet.txt");
            DisplayPresetting(dataGridView1, path + "\\preautoeat.txt");
            string text = File.ReadAllText(path + "\\pgi_max_amount.txt");
            maxPgiAmtTxt.Text = text;

            string order_dealy = File.ReadAllText(path + "\\order_delay.txt");
            tbEatOrdersDelay.Text = order_dealy;
            Settings.Default.EatOrderDelayMS = Convert.ToInt32(order_dealy);
        }

        private void SavePresettingSub(DataGridView dgv, string filename)
        {
            var action = "";
     
            try
            {
                using (StreamWriter writetext = new StreamWriter(filename))
                {

                    for (int rows = 0; rows < dgv.Rows.Count; rows++)
                    {
                        if (dgv.Rows[rows].Cells[0].Value == null)
                        {
                            continue;
                        }
                       
                        if ((bool)dgv.Rows[rows].Cells[0].Value)
                        {
                            action = "check";
                        }
                        else
                        {
                            action = "uncheck";
                        }

                        var win = dgv.Rows[rows].Cells[1].Value.ToString();
                        var plc = dgv.Rows[rows].Cells[2].Value.ToString();
                        var tickets = dgv.Rows[rows].Cells[3].Value.ToString();
                        var price = dgv.Rows[rows].Cells[4].Value.ToString();
                        var min = dgv.Rows[rows].Cells[5].Value.ToString();
                        var max = dgv.Rows[rows].Cells[6].Value.ToString();
                        writetext.WriteLine(action + "\t" + win + "\t" + plc + "\t" + tickets + "\t" + price + "\t" + min + "\t" + max);

                    }

                }

            }
            catch (Exception)
            {

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int eatOrdersDelay = 250;

            if (!int.TryParse(tbEatOrdersDelay.Text, out eatOrdersDelay))
            {
                MessageBox.Show("Invalid delay for Eat orders.");

                this.DialogResult = DialogResult.None;
            }

            Settings.Default.EatOrderDelayMS = eatOrdersDelay;
            try
            {
                using (TextWriter writetext = new StreamWriter(path + "\\order_delay.txt",false))
                {
                    writetext.WriteLine(eatOrdersDelay);
                }

                using (StreamWriter writetext = new StreamWriter(path + "\\auto_times.txt"))
                {
                    writetext.WriteLine(textBox1.Text);
                    writetext.WriteLine(textBox2.Text);
                }
            }
            catch (Exception)
            {
            }

            SavePresettingSub(betDgv, path + "\\prebet.txt");
            SavePresettingSub(eatDgv, path + "\\preeat.txt");
            SavePresettingSub(eatDgv1, path + "\\preeat1.txt");
            SavePresettingSub(eatDgv2, path + "\\preeat2.txt");
            SavePresettingSub(dataGridView2, path + "\\preautobet.txt");
            SavePresettingSub(dataGridView1, path + "\\preautoeat.txt");
            int val = 0;
            bool res = Int32.TryParse(maxPgiAmtTxt.Text, out val);
            if (res == true && val > 0 && val < 20001)
            {
                mainform.pgi_max_amount = val;
                try
                {
                    using (StreamWriter writetext = new StreamWriter(path + "\\pgi_max_amount.txt"))
                    {
                        writetext.WriteLine(val);
                    }

                }
                catch (Exception)
                {

                }
            }
            else
            {
                MessageBox.Show("Please input 1 to 20000 only.");
                return;
            }
            MessageBox.Show("Saved Success.");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            mainform.Presetting();
            this.Close();
        }
    }
}

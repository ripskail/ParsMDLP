using FirebirdSql.Data.FirebirdClient;
using FirebirdSql.Data.Isql;
using MdlpApiClient;
using Newtonsoft.Json.Linq;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace ParsMDLP
{
    public partial class Form1 : Form
    {
     
        int count = 0;
        public Form1()
        {
            InitializeComponent();
            
          
        }


        private void timer_Tick(object sender, EventArgs e)
        {
            count++;
        }
        private void button15_Click(object sender, EventArgs e)
        {
            string path1 = textBox2.Text; // "C:\\123\\MDLP2\\POP\\";
            string p = textBox3.Text;//"C:\\123\\MDLP2\\";
            //string[] path = Directory.EnumerateFiles(p, ".csv");
            string[] AllFiles = Directory.GetFiles(p, "*.*", SearchOption.AllDirectories);
            string[] pop = new String[500000];
            string text = p.Replace("C:\\123\\MDLP2\\", "");
            // StreamWriter f = new StreamWriter(p + text + "123.txt");
            using (StreamReader reader = new StreamReader(AllFiles[0]))
            {
                string line;
                string pattern = @"\d{14}[a-zA-Z0-9]{13}";
                int i = 0;
                while ((line = reader.ReadLine()) != null)
                {//sgtin,"sys_id"

                    if (line != "\"sgtin\",\"sys_id\"")
                    {
                        //if (Regex.IsMatch(line, pattern, RegexOptions.IgnoreCase))
                        // {
                        string[] words = line.Split(',');
                        //string b = line.Replace("В обороте\"", "");
                        if (words[1] != "null") { 
                            string x = words[1].Replace("\"", "");
                            string c = x.Replace(",", "");
                            pop[i] = c;
                            i++;
                        }
                       // }
                    }
                }

            }
            string[] distinct = pop.Distinct().ToArray();
            for (int w = 0; w < distinct.Length - 1; w++)
            {
                Directory.CreateDirectory(path1 + distinct[w].Trim());
                StreamWriter f = new StreamWriter(path1 + distinct[w].Trim() + "\\123.xml");
                using (StreamReader reader = new StreamReader(AllFiles[0]))
                {
                    f.WriteLine("<documents version = \"1.38\">");
                    f.WriteLine("<unit_unpack  action_id=\"912\">");
                    f.WriteLine("<subject_id>" + distinct[w].Trim() + "</subject_id>");
                    f.WriteLine("<operation_date>" + textBox4.Text + "</operation_date>");
                    string line1;
                    string line2 = "";
                    int i = 0;
                    //string pattern = @"\d{14}[a-zA-Z0-9]{13}";
                    while ((line1 = reader.ReadLine()) != null)
                    {//sgtin,"sys_id"
                        if (line1 != "\"sgtin\",\"sys_id\"" & line1.Length > 30)
                        {

                            string[] words = line1.Split(',');
                            string x = words[1].Replace("\"", "");
                            string c = x.Replace(",", "");
                            if (line2 != words[0]) { 

                            f.WriteLine("<sscc>" + words[0].Replace("\"", "") + "</sscc>");
                            line2 = words[0];
                            }
                            i++;
                        }
                    }
                    f.WriteLine("</unit_unpack>");
                    f.WriteLine("</documents>");
                    f.Close();
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string path1 = textBox2.Text; // "C:\\123\\MDLP2\\POP\\";
            string p = textBox3.Text;//"C:\\123\\MDLP2\\";
            //string[] path = Directory.EnumerateFiles(p, ".csv");
            string[] AllFiles = Directory.GetFiles(p, "*.*", SearchOption.AllDirectories);
            string[] pop = new String[500000];
            string text = p.Replace("C:\\123\\MDLP2\\", "");
            // StreamWriter f = new StreamWriter(p + text + "123.txt");
            using (StreamReader reader = new StreamReader(AllFiles[0]))
            {
                string line;
                string pattern = @"\d{14}[a-zA-Z0-9]{13}";
                int i = 0;
                while ((line = reader.ReadLine()) != null)
                {//sgtin,"sys_id"

                    if (line != "\"sgtin\",\"sys_id\"")
                    {
                        if (Regex.IsMatch(line, pattern, RegexOptions.IgnoreCase))
                        {
                            string[] words = line.Split(',');
                            //string b = line.Replace("В обороте\"", "");
                            string x = words[1].Replace("\"", "");
                            string c = x.Replace(",", "");
                            pop[i] = c;
                            i++;
                        }
                    }
                }

            }
            string[] distinct = pop.Distinct().ToArray();
            for (int w = 0; w < distinct.Length - 1; w++)
            {
                Directory.CreateDirectory(path1 + distinct[w].Trim());
                StreamWriter f = new StreamWriter(path1 + distinct[w].Trim() + "\\123.xml");
                using (StreamReader reader = new StreamReader(AllFiles[0]))
                {
                    f.WriteLine("<documents version = \"1.38\">");
                    f.WriteLine("<withdrawal action_id=\"552\">");
                    f.WriteLine("<subject_id>" + distinct[w].Trim() + "</subject_id>");
                    f.WriteLine("<operation_date>" + textBox4.Text + "</operation_date>");
                    f.WriteLine("<doc_num>АктСписИСГ</doc_num>");
                    f.WriteLine("<doc_date>" + textBox5.Text + "</doc_date>");
                    f.WriteLine("<withdrawal_type>13</withdrawal_type>");//f.WriteLine("<withdrawal_type>13</withdrawal_type>");
                    f.WriteLine("<order_details>");
                    string line1;
                    int i = 0;
                    string pattern = @"\d{14}[a-zA-Z0-9]{13}";
                    while ((line1 = reader.ReadLine()) != null)
                    {//sgtin,"sys_id"
                        if (line1 != "\"sgtin\",\"sys_id\"" & line1.Length>30)
                        {
                           
                            string[] words = line1.Split(',');
                            string x = words[1].Replace("\"", "");
                            string c = x.Replace(",", "");
                            if (c.Trim().CompareTo(distinct[w].Trim()) == 0 && Regex.IsMatch(words[0], pattern, RegexOptions.IgnoreCase))
                            {

                                f.WriteLine("<sgtin>" + words[0].Replace("\"", "") + "</sgtin>");
                            }
                            i++;
                        }
                    }
                    f.WriteLine("</order_details>");
                    f.WriteLine("</withdrawal>");
                    f.WriteLine("</documents>");
                    f.Close();
                }
            }
        }




        private void button6_Click(object sender, EventArgs e)
        {
            string path1 = "D:\\Anton\\CARD\\50.TXT";

            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(path1);
            // получим корневой элемент
            XmlElement xRoot = xDoc.DocumentElement;
            if (xRoot != null)
            {
                // обход всех узлов в корневом элементе
                foreach (XmlElement xnode in xRoot)
                {
                    // получаем атрибут name
                    XmlNode attr = xnode.Attributes.GetNamedItem("CARDS");
                    //Console.WriteLine(attr.Value);

                    // обходим все дочерние узлы элемента user
                    foreach (XmlNode childnode in xnode.ChildNodes)
                    {
                        foreach (XmlNode childnode1 in childnode.ChildNodes)
                        {
                            // если узел - company
                            if (childnode1.Name == "NUM_CARD")
                            {
                                textBox1.Text += childnode1.InnerText + ",";
                                //Console.WriteLine($"Company: {childnode.InnerText}");
                            }
                            // если узел age
                            if (childnode1.Name == "age")
                            {
                                //Console.WriteLine($"Age: {childnode.InnerText}");
                            }
                        }
                    }
                    // Console.WriteLine();
                }
            }
        }


        private void button8_Click(object sender, EventArgs e)
        {//C:\123\MDLP2\123\qwe\lenin
            string path1 = textBox6.Text;//"C:\\123\\MDLP2\\123\\qwe\\";
            string[] allfolders = Directory.GetDirectories(path1);
            string[] pop = new String[50000];
            int i = 0;
            foreach (string folder in allfolders)
            {
                pop[i] = folder;
                i++;
            }
            string[] distinct = pop.Distinct().ToArray();
            for (int w = 0; w < distinct.Length; w++)
            {

                //Directory.CreateDirectory(path1 + distinct[w]);
                StreamWriter f = new StreamWriter(distinct[w] + ".xml");
                using (StreamReader reader = new StreamReader(distinct[w] + "\\123.txt"))
                {
                    f.WriteLine("<documents version = \"1.38\">");
                    f.WriteLine("<withdrawal action_id=\"552\">");
                    f.WriteLine("<subject_id>" + distinct[w] + "</subject_id>");
                    f.WriteLine("<operation_date>" + textBox8.Text + "</operation_date>");
                    f.WriteLine("<doc_num>1</doc_num>");
                    f.WriteLine("<doc_date>" + textBox7.Text + "</doc_date>");
                    f.WriteLine("<withdrawal_type>23</withdrawal_type>");
                    f.WriteLine("<order_details>");
                    string line1;
                    int ii = 0;
                    string pattern = @"\d{14}[a-zA-Z0-9]{13}";
                    while ((line1 = reader.ReadLine()) != null)
                    {
                        if (line1 != "\"sgtin\",\"sys_id\"")
                        {//\d{14}[a-zA-Z0-9]{13}
                            if (Regex.IsMatch(line1, pattern, RegexOptions.IgnoreCase))
                            {
                                f.WriteLine("<sgtin>" + line1 + "</sgtin>");
                                ii++;
                            }

                        }
                    }
                    f.WriteLine("</order_details>");
                    f.WriteLine("</withdrawal>");
                    f.WriteLine("</documents>");
                    f.Close();
                }
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private static string Host = "********";
        private static string User = "********";
        private static string DBname = "********";
        private static string Password = "*********";
        private static string Port = "*******";

        List<string> fb = new List<string>();
        private void button2_Click(object sender, EventArgs e)
        {
            string connString =
                   String.Format(
                       "Server={0}; User Id={1}; Database={2}; Port={3}; Password={4};SSLMode=Prefer",
                       Host,
                       User,
                       DBname,
                       Port,
                       Password);
            NpgsqlConnection nc = new NpgsqlConnection(connString);
            try
            {
                //Открываем соединение.
                nc.Open();

                using (var command = new NpgsqlCommand("SELECT w.ip_server,w.alias,w.id  FROM  \"Apteka\" w ORDER BY w.kod_parus ASC", nc))
                {

                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {//192.168.147.1/3050:devbase

                        fb.Add(reader.GetString(1).ToString() + "{" + reader.GetValue(0).ToString() + "{" + reader.GetValue(2).ToString());
                    }


                    reader.Close();
                }
                textBox9.AppendText(fb.Count.ToString());
                fireb(connString);
            }
            catch (Exception ex)
            {
                //Код обработки ошибок
                textBox1.AppendText(ex.Message.ToString());
            }
        }

        public void fireb(string connString)
        {
            int op = 0;
            foreach (var bird in fb)
            {
                op++;
                string[] words = bird.Split('{');
                try
                {
                    using (var con = new FbConnection("database=" + words[0] + ";user=*******;password=********;DataSource=" + words[1] + ";Port=*********"))
                    {
                        con.Open();
                        using (var transaction = con.BeginTransaction())
                        {
                            using (var comman = new FbCommand("select cp.PARAM_VALUE from CONF_PARAMS cp where cp.PARAM_NAME = 'SUBJECT_ID'", con, transaction))
                            {
                                using (var reader2 = comman.ExecuteReader())
                                {
                                    while (reader2.Read())
                                    {
                                        textBox1.AppendText(string.Format(
                                            "{0}" + Environment.NewLine,
                                            reader2.GetValue(0).ToString()
                                            )
                                            );
                                        NpgsqlConnection nc = new NpgsqlConnection(connString);
                                        try
                                        {
                                            nc.Open();
                                            using (var command = new NpgsqlCommand("UPDATE \"Apteka\"  SET subject = @q WHERE id = @n", nc))
                                            {
                                                command.Parameters.AddWithValue("n", Convert.ToInt32(words[2]));
                                                command.Parameters.AddWithValue("q", reader2.GetValue(0));
                                                int nRows = command.ExecuteNonQuery();
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            textBox1.AppendText(ex.Message.ToString());
                                            nc.Close();
                                        }
                                        nc.Close();
                                    }
                                }
                            }

                        }
                        con.Close();
                    }
                }
                catch (FbException ex)
                {
                    textBox1.AppendText(ex.StackTrace + Environment.NewLine);
                }
                textBox10.AppendText(op.ToString());
            }

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.Cancel)
                return;
            string filename = openFileDialog1.FileName;
            textBox11.Text = filename;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string[] sub = new string[200];
            string[] content;
            if (textBox11.Text != "" || textBox11.Text != null)
            {
                content = File.ReadAllLines(textBox11.Text);
                int i = 1;
                foreach (string line in content)
                {
                    string[] word = line.Split('}');

                    if (word[0] != sub[i - 1] || i == 1)
                    {
                        sub[i] = word[0];
                        i++;
                    }
                }


                string[] distinct = sub.Distinct().ToArray();
                string[] podc = new string[200];

                string connString =
                        String.Format(
                            "Server={0}; User Id={1}; Database={2}; Port={3}; Password={4};SSLMode=Prefer",
                            Host,
                            User,
                            DBname,
                            Port,
                            Password);
                int l = 0;
                for (int a = 1; a <= distinct.Length; a++)
                {
                    NpgsqlConnection nc = new NpgsqlConnection(connString);
                    try
                    {
                        nc.Open();
                        using (var command = new NpgsqlCommand("SELECT w.ip_server,w.alias  FROM  \"Apteka\" w WHERE w.subject = @n", nc))
                        {
                            command.Parameters.AddWithValue("n", distinct[a].ToString());
                            var reader = command.ExecuteReader();
                            DataTable schemaTable = reader.GetSchemaTable();
                            while (reader.Read())
                            {

                                /*if (schemaTable.Rows.Count > 0) {

                                    podc[l] = distinct[a] + "}" + reader.GetValue(0).ToString() + "}" + reader.GetString(1).ToString();
                                    l++;
                                }
                                else
                                {*/
                                podc[l] = distinct[a] + "}" + reader.GetValue(0).ToString() + "}" + reader.GetString(1).ToString();
                                l++;
                                //}

                            }
                            reader.Close();
                        }
                        textBox9.AppendText(fb.Count.ToString());
                        nc.Close();
                    }
                    catch (Exception ex)
                    {
                        nc.Close();
                        textBox1.AppendText(ex.Message.ToString());
                    }
                }
                string[] res = new string[20000];
                var result = podc.Where(x => !string.IsNullOrWhiteSpace(x));
                for (int y = 0; y < content.Length; y++)
                {
                    string[] word = content[y].Split('}');

                    foreach (string word2 in result)
                    {
                        if (word2 != "" || word2 != null)
                        {
                            string[] word3 = word2.Split('}');
                            if (word3[0] == word[0])
                            {
                                //word3[1] word3[2]   проверять word[1]
                                //content[y] = content[y] + "}" + word3[1] + "}" + word3[2];

                                try
                                {
                                    using (var con = new FbConnection("database=" + word3[2].Trim() + ";user=*******;password=********;DataSource=" + word3[1].Trim() + ";Port=*******"))
                                    {
                                        con.Open();
                                        using (var transaction = con.BeginTransaction())
                                        {
                                            using (var comman = new FbCommand("select ad.STATUS from BARCODEDM ad where ad.SGTIN =@n", con, transaction))
                                            {
                                                comman.Parameters.Add("@n", FbDbType.VarChar).Value = word[1];


                                                using (var reader2 = comman.ExecuteReader())
                                                {
                                                    while (reader2.Read())
                                                    {

                                                        if (reader2.GetValue(0).ToString() == "100")
                                                        {
                                                            res[y] = word[1] + "}" + word[0];
                                                        }

                                                        textBox1.AppendText(string.Format(
                                                        "{0}" + Environment.NewLine,
                                                        y
                                                        )
                                                        );

                                                    }
                                                }
                                            }

                                        }
                                        //con.Close();
                                    }
                                }
                                catch (FbException ex)
                                {

                                    textBox1.AppendText(ex.StackTrace + Environment.NewLine);
                                }
                            }
                        }
                    }

                }
                StreamWriter str = new StreamWriter("C:\\123\\ppp.txt");
                for (int z = 0; z < res.Length; z++)
                {
                    str.WriteLine(res[z]);
                }
                str.Close();

            }
            /*
            try
            {
                using (var con = new FbConnection("database=" + words[0] + ";user=************;password=********;DataSource=" + words[1] + ";Port=3050"))
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    {
                        using (var comman = new FbCommand("select cp.PARAM_VALUE from CONF_PARAMS cp where cp.PARAM_NAME = 'SUBJECT_ID'", con, transaction))
                        {
                            using (var reader2 = comman.ExecuteReader())
                            {
                                while (reader2.Read())
                                {
                                    textBox1.AppendText(string.Format(
                                        "{0}" + Environment.NewLine,
                                        reader2.GetValue(0).ToString()
                                        )
                                        );
                                    
                                }
                            }
                        }

                    }
                    con.Close();
                }
            }
            catch (FbException ex)
            {
                textBox1.AppendText(ex.StackTrace + Environment.NewLine);
            }
            */
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string allapt = textBox13.Text;
            string[] AllFiles = Directory.GetFiles(allapt, "*.*", SearchOption.AllDirectories);
            List<string> apteki = new List<string>();
            foreach (string file in AllFiles)
            {
                using (StreamReader reader = new StreamReader(file))
                {
                    string line1;
                    while ((line1 = reader.ReadLine()) != null)
                    {//sgtin,"sys_id"
                        if (line1 != "\"sgtin\",\"sys_id\"")
                        {
                            string[] words = line1.Split(',');
                            string x = words[1].Replace("\"", "");
                            string c = x.Replace(",", "");
                            string dm = words[0].Replace("\"", "");
                            if (c != "00000000532981") {
                                if (apteki.Count() == 0)
                                {
                                    apteki.Add(c);
                                    Directory.CreateDirectory(allapt + "\\" + c.Trim());
                                    StreamWriter f = new StreamWriter(allapt + "\\" + c.Trim() + "\\" + "1.txt");
                                    f.WriteLine("INSERT INTO CH_ZNAK (SGTIN) VALUES ('" + dm + "');");
                                    f.Close();
                                }
                                else
                                {
                                    int ff = 0;
                                    foreach (string str in apteki)
                                    {
                                        if (str == c)
                                        {
                                            ff++;
                                            File.AppendAllText(allapt + "\\" + c.Trim() + "\\" + "1.txt", "INSERT INTO CH_ZNAK (SGTIN) VALUES ('" + dm + "');" + Environment.NewLine);
                                        }
                                    }
                                    if (ff == 0)
                                    {
                                        apteki.Add(c);
                                        Directory.CreateDirectory(allapt + "\\" + c.Trim());
                                        StreamWriter f = new StreamWriter(allapt + "\\" + c.Trim() + "\\" + "1.txt");

                                        f.WriteLine("INSERT INTO CH_ZNAK (SGTIN) VALUES ('" + dm + "');");
                                        f.Close();
                                    }
                                }
                            }

                        }
                    }
                }
            }

            foreach (string str in apteki)
            {
                string x = str.Replace(allapt, "");
                List<string> lines = null;
                lines = File.ReadAllLines(allapt + "\\" + x.Trim() + "\\" + "1.txt").ToList();
                for (int i = 0; i <= lines.Count - 1; i++)
                {
                    if (i % 100 == 0 && i != 0)
                    {
                        lines.Insert(i, lines[i] + " commit;");
                    }
                    if (i == lines.Count)
                    {
                        lines.Insert(i, lines[i] + " commit;");
                    }
                }
                File.WriteAllLines(allapt + "\\" + x.Trim() + "\\" + "1.txt", lines);
                lines.Clear();
            }
            foreach (string str in apteki)
            {
                string x = str.Replace(allapt, "");

                File.AppendAllText(allapt + "\\" + x.Trim() + "\\" + "1.txt", "commit;");
            }

            string filemdlp = textBox13.Text;
            string[] AllFiles1 = Directory.GetDirectories(filemdlp, "*.*", SearchOption.AllDirectories);
            foreach (string file in AllFiles1)
            {
                List<string> lines = null;
                lines = File.ReadAllLines(file + "\\" + "1.txt").ToList();
                for (int i = 0; i <= lines.Count - 1; i++)
                {
                    //lines[i].IndexOf("commit;");
                    if (lines[i].IndexOf("commit;") > 1)
                    {
                        textBox1.AppendText(file + "-" + i + "-" + lines[i].IndexOf("commit;").ToString() + Environment.NewLine);
                        lines[i + 1] = "";
                    }
                }
                File.WriteAllLines(file + "\\" + "1.txt", lines);
                lines.Clear();
            }
            textBox1.AppendText("Распарсили csv!");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox13.Text = folderBrowserDialog1.SelectedPath;
            }
        }
        public bool ExecuteBatchScript(
           FbConnection connectionString,
           string pathToScriptFile, Dictionary<string, List<string>> ff,string dms)

        {
            try
            {
                var r = new StreamReader(pathToScriptFile, Encoding.GetEncoding("windows-1251"));

                FbScript script = new FbScript(r.ReadToEnd());
                script.Parse();

                var execution = new FbBatchExecution(connectionString);
                execution.AppendSqlStatements(script);
                execution.Execute(true);

            }
            catch (Exception ex)
            {
                ff[dms].Add("Ошибка!" + ex);
                return false;
            }
            return true;
        }


        void FDB(string file, string dms,string[] podc, Dictionary<string, List<string>> f)
        {
            int error = 0;
            f[dms].Add("START" + Environment.NewLine);

            foreach (var item in podc)
            {
                if (item != null)
                {
                    string[] word = item.Split('}');
                    //textBox1.AppendText("Подключение к FB - " + item + Environment.NewLine);
                    try
                    {
                        FbConnection conn = new FbConnection("database=" + word[1].Trim() + ";user=*********;password=**********;DataSource=" + word[0].Trim() + ";Port=*********");
                        try
                        {
                            conn.Open();
                            //using (var transaction = conn.BeginTransaction())
                            // {
                            using (FbCommand cmd = new FbCommand("delete from CH_ZNAK", conn))
                            {
                                cmd.ExecuteNonQuery();
                                f[dms].Add("ОЧИСТКА ТАБ АПТЕКИ - " + item + Environment.NewLine);
                            }
                            //textBox1.AppendText("Вставка! ins в табл" + item);
                            if (ExecuteBatchScript(conn, file + "\\1.txt",f, dms))
                            {
                                f[dms].Add("Успешно! ins в табл" + item + Environment.NewLine);
                            }
                            else {
                                f[dms].Add("Ошибка! ins в табл" + item + Environment.NewLine);
                                error = 1;
                                   }

                            if (ExecuteBatchScript(conn, "C:\\123\\script\\exZnak.txt",f, dms))
                            {
                                f[dms].Add("Успешно! выполнение proc" + item + Environment.NewLine);
                            }
                            else
                            {
                                f[dms].Add("Ошибка!  выполнение proc" + item + Environment.NewLine);
                                error = 1;
                            }

                            f[dms].Add(" select в табл" + item);
                            try
                            {
                                using (var comman = new FbCommand("select distinct tgs.sgtin from ch_znak tgs where tgs.status = 100", conn))
                                {

                                    using (var reader2 = comman.ExecuteReader())
                                    {
                                   
                                        
                                            int gg = 0;
                                            StreamWriter fs = new StreamWriter("C:\\123\\allaptekMDLP\\mdlp" + dms + ".xml");
                                            fs.WriteLine("<documents version = \"1.38\">");
                                            fs.WriteLine("<withdrawal action_id=\"552\">");
                                            fs.WriteLine("<subject_id>" + dms + "</subject_id>");
                                            fs.WriteLine("<operation_date>" + textBox4.Text + "</operation_date>");
                                            fs.WriteLine("<doc_num>900</doc_num>");
                                            fs.WriteLine("<doc_date>" + textBox5.Text + "</doc_date>");
                                            fs.WriteLine("<withdrawal_type>23</withdrawal_type>");
                                            fs.WriteLine("<order_details>");
                                            while (reader2.Read())
                                            {
                                                gg++;
                                                fs.WriteLine("<sgtin>" + reader2.GetValue(0).ToString() + "</sgtin>");

                                            }
                                            fs.WriteLine("</order_details>");
                                            fs.WriteLine("</withdrawal>");
                                            fs.WriteLine("</documents>");
                                            fs.Close();
                                            if (gg == 0)
                                            {
                                                f[dms].Add("Нет строк");
                                            }
                                            else
                                            {

                                                f[dms].Add("Успешно создан " + item + Environment.NewLine);
                                            }
                                        

                                    }
                                }
                            }
                            catch (Exception ex)
                            { f[dms].Add(ex+" " + item + Environment.NewLine); }

                                // transaction.Commit();
                                // transaction.Dispose();
                                conn.Close();
                            error = 1;




                        }
                        finally
                        {

                            conn.Close();

                        }

                    }
                    catch (FbException ex)
                    {
                        f[dms].Add(ex.StackTrace + Environment.NewLine);
                        error = 1;
                    }
                }
                else
                {
                    if (item == null) { }
                    else
                    {
                        f[dms].Add("НЕТ АПТЕКИ - " + item + Environment.NewLine);
                        
                    }
                }
            }
            if (error == 0)
            {
                File.WriteAllLines(file + "\\" + "log2.txt", f[dms]);
            }
            //System.IO.Directory.Move(file, file + "-1");

        }
        void FDBcheck(string file, string dms, string[] podc, Dictionary<string, List<string>> f)
        {
            int error = 0;
            f[dms].Add("START" + Environment.NewLine);

            foreach (var item in podc)
            {
                if (item != null)
                {
                    string[] word = item.Split('}');
                    //textBox1.AppendText("Подключение к FB - " + item + Environment.NewLine);
                    try
                    {
                        FbConnection conn = new FbConnection("database=" + word[1].Trim() + ";user=*********;password=***********;DataSource=" + word[0].Trim() + ";Port=*********");
                        try
                        {
                            conn.Open();
                            //using (var transaction = conn.BeginTransaction())
                            // {
                            using (FbCommand cmd = new FbCommand("delete from CH_ZNAK", conn))
                            {
                                cmd.ExecuteNonQuery();
                                f[dms].Add("ОЧИСТКА ТАБ АПТЕКИ - " + item + Environment.NewLine);
                            }
                            //textBox1.AppendText("Вставка! ins в табл" + item);
                            if (ExecuteBatchScript(conn, file + "\\1.txt", f, dms))
                            {
                                f[dms].Add("Успешно! ins в табл" + item + Environment.NewLine);
                            }
                            else
                            {
                                f[dms].Add("Ошибка! ins в табл" + item + Environment.NewLine);
                                error = 1;
                            }

                            if (ExecuteBatchScript(conn, "C:\\123\\script\\exZnak.txt", f, dms))
                            {
                                f[dms].Add("Успешно! выполнение proc" + item + Environment.NewLine);
                            }
                            else
                            {
                                f[dms].Add("Ошибка!  выполнение proc" + item + Environment.NewLine);
                                error = 1;
                            }

                            f[dms].Add(" select в табл" + item);
                            try
                            {
                                using (var comman = new FbCommand("select tgs.sgtin,tgs.status from ch_znak tgs", conn))
                                {

                                    using (var reader2 = comman.ExecuteReader())
                                    {
                                        StreamWriter fs = new StreamWriter("C:\\123\\allaptekMDLP\\mdlp" + dms + ".xml");
                                        while (reader2.Read())
                                        {
                                            fs.WriteLine(reader2.GetValue(0).ToString() +","+ dms + ","+ reader2.GetValue(1).ToString());

                                        }

                                        /* int gg = 0;
                                         StreamWriter fs = new StreamWriter("C:\\123\\allaptekMDLP\\mdlp" + dms + ".xml");
                                         fs.WriteLine("<documents version = \"1.38\">");
                                         fs.WriteLine("<withdrawal action_id=\"552\">");
                                         fs.WriteLine("<subject_id>" + dms + "</subject_id>");
                                         fs.WriteLine("<operation_date>" + textBox4.Text + "</operation_date>");
                                         fs.WriteLine("<doc_num>900</doc_num>");
                                         fs.WriteLine("<doc_date>" + textBox5.Text + "</doc_date>");
                                         fs.WriteLine("<withdrawal_type>23</withdrawal_type>");
                                         fs.WriteLine("<order_details>");
                                         while (reader2.Read())
                                         {
                                             gg++;
                                             fs.WriteLine("<sgtin>" + reader2.GetValue(0).ToString() + "</sgtin>");

                                         }
                                         fs.WriteLine("</order_details>");
                                         fs.WriteLine("</withdrawal>");
                                         fs.WriteLine("</documents>");
                                         fs.Close();
                                         if (gg == 0)
                                         {
                                             f[dms].Add("Нет строк");
                                         }
                                         else
                                         {

                                             f[dms].Add("Успешно создан " + item + Environment.NewLine);
                                         }*/


                                    }
                                }
                            }
                            catch (Exception ex)
                            { f[dms].Add(ex + " " + item + Environment.NewLine); }

                            // transaction.Commit();
                            // transaction.Dispose();
                            conn.Close();
                            error = 1;




                        }
                        finally
                        {
                            f[dms].Add("КОНЕЦ - " + item + Environment.NewLine);
                            conn.Close();

                        }

                    }
                    catch (FbException ex)
                    {
                        f[dms].Add(ex.StackTrace + Environment.NewLine);
                        error = 1;
                    }
                }
                else
                {
                    if (item == null) { }
                    else
                    {
                        f[dms].Add("НЕТ АПТЕКИ - " + item + Environment.NewLine);

                    }
                }
            }
            if (error == 0)
            {
                File.WriteAllLines(file + "\\" + "log2.txt", f[dms]);
            }
            //System.IO.Directory.Move(file, file + "-1");
            
        }
        private void button9_Click(object sender, EventArgs e)
        {
            string connString =
                        String.Format(
                            "Server={0}; User Id={1}; Database={2}; Port={3}; Password={4};SSLMode=Prefer",
                            Host,
                            User,
                            DBname,
                            Port,
                            Password);
            string apt = textBox12.Text;
            Dictionary<string, List<string>> podc = new Dictionary<string, List<string>>();
            //string[,] podc = new string[1,5];
            string filemdlp = textBox13.Text;
            string[] AllFiles1 = Directory.GetDirectories(filemdlp, "*.*", SearchOption.AllDirectories);

            foreach (string file in AllFiles1)
            {
                string dm = file.Replace(filemdlp, "");
                string dms = dm.Replace("\\", "");
                //podc[0, 0] = dms;
                podc[dms] = new List<string>();
                textBox1.AppendText("sub - " + dms + Environment.NewLine);
                NpgsqlConnection nc = new NpgsqlConnection(connString);
                try
                {
                    nc.Open();
                    using (var command = new NpgsqlCommand("SELECT w.ip_server,w.alias  FROM  \"Apteka\" w WHERE w.subject = @n", nc))
                    {
                        command.Parameters.AddWithValue("n", dms.Trim());
                        var reader = command.ExecuteReader();
                        DataTable schemaTable = reader.GetSchemaTable();
                        int l = 0;
                        while (reader.Read())
                        {
                            podc[dms].Add(reader.GetValue(0).ToString() + "}" + reader.GetString(1).ToString());
                            textBox1.AppendText("IP - " + podc[dms][l] + Environment.NewLine);
                            l++;
                        }
                        reader.Close();
                    }
                    nc.Close();
                }
                catch (Exception ex)
                {
                    nc.Close();
                    textBox1.AppendText(ex.Message.ToString());
                }
            }
            Dictionary<string, List<string>> asr = new Dictionary<string, List<string>>();
            List<Thread> ThrArr = new List<Thread>();
            int ind = 1;
            foreach (var item in podc) {

                string[] pc = new string[item.Value.Count];
                for (int i=0; i < item.Value.Count; i++) {
                    pc[i] = item.Value[i];
                }
                // StreamWriter f = new StreamWriter(textBox13.Text + "\\" + item.Key + "\\log.txt");
                asr[item.Key] = new List<string>();
                Thread devthread = new Thread(() => FDB(textBox13.Text + "\\" + item.Key, item.Key, pc, asr));
                devthread.Name = "thr" + ind.ToString();
                ThrArr.Add(devthread);
                devthread.Start();
                textBox1.AppendText("Поток зап - " + devthread.Name + Environment.NewLine);
                ind++;

            }
            


        }

        private void button10_Click(object sender, EventArgs e)
        {
            string filemdlp = textBox13.Text;
            string[] AllFiles1 = Directory.GetDirectories(filemdlp, "*.*", SearchOption.AllDirectories);
            foreach (string file in AllFiles1)
            {
                List<string> lines = null;
                lines = File.ReadAllLines(file + "\\" + "1.txt").ToList();
                for (int i = 0; i <= lines.Count - 1; i++)
                {
                    //lines[i].IndexOf("commit;");
                    if (lines[i].IndexOf("commit;") > 1)
                    {
                        textBox1.AppendText(file + "-" + i + "-" + lines[i].IndexOf("commit;").ToString() + Environment.NewLine);
                        lines[i + 1] = "";
                    }
                }
                File.WriteAllLines(file + "\\" + "1.txt", lines);
                lines.Clear();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            string allapt = "C:\\123\\allaptekMDLP\\3";
            string[] AllFiles = Directory.GetFiles(allapt, "*.*", SearchOption.AllDirectories);
            List<string> apteki = new List<string>();
              StreamWriter f = new StreamWriter(allapt + "\\" + "999.txt");
            foreach (string file in AllFiles)
            {
                using (StreamReader reader = new StreamReader(file))
                {
                    string line1;
                    while ((line1 = reader.ReadLine()) != null)
                    {
                        string[] wordsq = line1.Split('>');
                        if (wordsq[0] == "<sgtin")
                        {
                            string[] words = wordsq[1].Split('<');
                            
                                  
                                f.WriteLine(words[0]);
                                  

                        }
                    }
                }
            }
            f.Close();
        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            string connString =
                  String.Format(
                      "Server={0}; User Id={1}; Database={2}; Port={3}; Password={4};SSLMode=Prefer",
                      Host,
                      User,
                      DBname,
                      Port,
                      Password);
            
            // C:\123\allaptekMDLP\1
            string allapt = "C:\\123\\allaptekMDLP\\20";
            string[] AllFiles = Directory.GetFiles(allapt, "*.*", SearchOption.AllDirectories);
            List<string> apteki = new List<string>();
            StreamWriter f = new StreamWriter(allapt + "\\" + "999.txt");
            foreach (string file in AllFiles)
            {
                int i = 0;
                using (StreamReader reader = new StreamReader(file))
                {
                    string line1;
                    while ((line1 = reader.ReadLine()) != null)
                    {
                        string[] wordsq = line1.Split('>');
                        if (wordsq[0] == "<sgtin")
                        {
                            string[] words = wordsq[1].Split('<');


                            //f.WriteLine(words[0]);
                            i++;

                        }
                    }
                }
                string x = file.Replace("C:\\123\\allaptekMDLP\\20\\mdlp", "");
                string z = x.Replace(".xml", "");
                string ap = "";
                NpgsqlConnection nc = new NpgsqlConnection(connString);
                try
                {
                    nc.Open();
                    using (var command = new NpgsqlCommand("SELECT w.podraz FROM  \"Apteka\" w WHERE w.subject = @n", nc))
                    {
                        command.Parameters.AddWithValue("n", z);
                        var reader = command.ExecuteReader();
                        DataTable schemaTable = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            ap = reader.GetValue(0).ToString();
                        }
                        reader.Close();
                    }
                    textBox9.AppendText(fb.Count.ToString());
                    nc.Close();
                }
                catch (Exception ex)
                {
                    nc.Close();
                    textBox1.AppendText(ex.Message.ToString());
                }
                f.WriteLine(ap+","+i);
            }
            f.Close();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            string connString =
                  String.Format(
                      "Server={0}; User Id={1}; Database={2}; Port={3}; Password={4};SSLMode=Prefer",
                      Host,
                      User,
                      DBname,
                      Port,
                      Password);
            string filemdlp = textBox13.Text;
            string[] AllFiles1 = Directory.GetDirectories(filemdlp, "*.*", SearchOption.AllDirectories);
            StreamWriter f = new StreamWriter(filemdlp + "\\" + "999.txt");
            foreach (string file in AllFiles1)
            {
                string x = file.Replace("C:\\123\\allaptek\\", "");
                List<string> lines = null;
                lines = File.ReadAllLines(file + "\\" + "1.txt").ToList();
                string ap = "";
                NpgsqlConnection nc = new NpgsqlConnection(connString);
                try
                {
                    nc.Open();
                    using (var command = new NpgsqlCommand("SELECT w.podraz FROM  \"Apteka\" w WHERE w.subject = @n", nc))
                    {
                        command.Parameters.AddWithValue("n", x);
                        var reader = command.ExecuteReader();
                        DataTable schemaTable = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            ap = reader.GetValue(0).ToString();
                        }
                        reader.Close();
                    }
                    textBox9.AppendText(fb.Count.ToString());
                    nc.Close();
                }
                catch (Exception ex)
                {
                    nc.Close();
                    textBox1.AppendText(ex.Message.ToString());
                }
                f.WriteLine(ap + "," + lines.Count);
                lines.Clear();
            }
            f.Close();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            //C:\123\MDLP2\123\qwe\lenin
            string path1 = textBox6.Text;//"C:\\123\\MDLP2\\123\\qwe\\";
            string[] allfolders = Directory.GetDirectories(path1);
            string[] pop = new String[50000];
            int i = 0;
            foreach (string folder in allfolders)
            {
                pop[i] = folder;
                i++;
            }
            string[] distinct = pop.Distinct().ToArray();
            for (int w = 0; w < distinct.Length-1; w++)
            {
                double uu = 0;
                string text = distinct[w].Replace(path1, "");
                //Directory.CreateDirectory(path1 + distinct[w]);
                using (StreamReader reader = new StreamReader(distinct[w] + "\\123.txt"))
                {
                    string line1;
                    
                    while ((line1 = reader.ReadLine()) != null)
                    {
                        uu++;
                    }
                }
                double ui = uu / 20000;

                    StreamWriter f = new StreamWriter(distinct[w]+".xml");
                    using (StreamReader reader = new StreamReader(distinct[w] + "\\123.txt"))
                    {
                        f.WriteLine("<documents version = \"1.38\">");
                        f.WriteLine("<not_on_balance action_id=\"705\">");
                        f.WriteLine("<subject_id>" + text + "</subject_id>");
                        f.WriteLine("<operation_date>" + textBox8.Text + "</operation_date>");
                        f.WriteLine("<order_details>");
                        string line1;
                        int ii = 0;
                        string pattern = @"\d{14}[a-zA-Z0-9]{13}";
                        while ((line1 = reader.ReadLine()) != null)
                        {
                            if (line1 != "\"sgtin\",\"sys_id\"" )
                            {//\d{14}[a-zA-Z0-9]{13}
                                if (Regex.IsMatch(line1, pattern, RegexOptions.IgnoreCase))
                                {
                                    f.WriteLine("<sgtin>" + line1 + "</sgtin>");
                                    ii++;
                                }

                            }
                            else { ii++; }
                        }
                        f.WriteLine("</order_details>");
                        f.WriteLine("</not_on_balance>");
                        f.WriteLine("</documents>");
                        f.Close();
                    }
                
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            string connString =
                       String.Format(
                           "Server={0}; User Id={1}; Database={2}; Port={3}; Password={4};SSLMode=Prefer",
                           Host,
                           User,
                           DBname,
                           Port,
                           Password);
            string apt = textBox12.Text;
            Dictionary<string, List<string>> podc = new Dictionary<string, List<string>>();
            //string[,] podc = new string[1,5];
            string filemdlp = textBox13.Text;
            string[] AllFiles1 = Directory.GetDirectories(filemdlp, "*.*", SearchOption.AllDirectories);

            foreach (string file in AllFiles1)
            {
                string dm = file.Replace(filemdlp, "");
                string dms = dm.Replace("\\", "");
                //podc[0, 0] = dms;
                podc[dms] = new List<string>();
                textBox1.AppendText("sub - " + dms + Environment.NewLine);
                NpgsqlConnection nc = new NpgsqlConnection(connString);
                try
                {
                    nc.Open();
                    using (var command = new NpgsqlCommand("SELECT w.ip_server,w.alias  FROM  \"Apteka\" w WHERE w.subject = @n", nc))
                    {
                        command.Parameters.AddWithValue("n", dms.Trim());
                        var reader = command.ExecuteReader();
                        DataTable schemaTable = reader.GetSchemaTable();
                        int l = 0;
                        while (reader.Read())
                        {
                            podc[dms].Add(reader.GetValue(0).ToString() + "}" + reader.GetString(1).ToString());
                            textBox1.AppendText("IP - " + podc[dms][l] + Environment.NewLine);
                            l++;
                        }
                        reader.Close();
                    }
                    nc.Close();
                }
                catch (Exception ex)
                {
                    nc.Close();
                    textBox1.AppendText(ex.Message.ToString());
                }
            }
            Dictionary<string, List<string>> asr = new Dictionary<string, List<string>>();
            List<Thread> ThrArr = new List<Thread>();
            int ind = 1;
            foreach (var item in podc)
            {

                string[] pc = new string[item.Value.Count];
                for (int i = 0; i < item.Value.Count; i++)
                {
                    pc[i] = item.Value[i];
                }
                // StreamWriter f = new StreamWriter(textBox13.Text + "\\" + item.Key + "\\log.txt");
                asr[item.Key] = new List<string>();
                Thread devthread = new Thread(() => FDBcheck(textBox13.Text + "\\" + item.Key, item.Key, pc, asr));
                devthread.Name = "thr" + ind.ToString();
                ThrArr.Add(devthread);
                textBox1.AppendText("Поток зап - " + devthread.Name + Environment.NewLine);
                ind++;

            }



        }

        private void button17_Click(object sender, EventArgs e)
        {
            string path1 = textBox2.Text; // "C:\\123\\MDLP2\\POP\\";
            string p = textBox3.Text;//"C:\\123\\MDLP2\\";
            //string[] path = Directory.EnumerateFiles(p, ".csv");
            string[] AllFiles = Directory.GetFiles(p, "*.*", SearchOption.AllDirectories);
            string[] pop = new String[500000];
            string text = p.Replace("C:\\123\\MDLP2\\", "");
            // StreamWriter f = new StreamWriter(p + text + "123.txt");
            using (StreamReader reader = new StreamReader(AllFiles[0]))
            {
                string line;
                string pattern = @"\d{14}[a-zA-Z0-9]{13}";
                int i = 0;
                while ((line = reader.ReadLine()) != null)
                {//sgtin,"sys_id"

                    if (line != "\"sgtin\",\"sys_id\"")
                    {
                        //if (Regex.IsMatch(line, pattern, RegexOptions.IgnoreCase))
                        // {
                        string[] words = line.Split(',');
                        //string b = line.Replace("В обороте\"", "");
                        if (words[1] != "null")
                        {
                            string x = words[1].Replace("\"", "");
                            string c = x.Replace(",", "");
                            pop[i] = c;
                            i++;
                        }
                        // }
                    }
                }

            }
            string[] distinct = pop.Distinct().ToArray();
            for (int w = 0; w < distinct.Length - 1; w++)
            {
                Directory.CreateDirectory(path1 + distinct[w].Trim());
                StreamWriter f = new StreamWriter(path1 + distinct[w].Trim() + "\\123.xml");
                using (StreamReader reader = new StreamReader(AllFiles[0]))
                {
                    f.WriteLine("<documents version = \"1.38\">");
                    f.WriteLine("<refusal_sender  action_id=\"251\">");
                    f.WriteLine("<subject_id>00000000000897</subject_id>");
                    f.WriteLine("<operation_date>" + textBox4.Text + "</operation_date>");
                    f.WriteLine("<receiver_id>" + distinct[w].Trim() + "</receiver_id>");
                    f.WriteLine("<reason>Истек срок годности</reason>");
                    f.WriteLine("<order_details>");
                    string line1;
                    string line2 = "";
                    int i = 0;
                    //string pattern = @"\d{14}[a-zA-Z0-9]{13}";
                    while ((line1 = reader.ReadLine()) != null)
                    {//sgtin,"sys_id"
                        if (line1 != "\"sgtin\",\"sys_id\"" & line1.Length > 30)
                        {

                            string[] words = line1.Split(',');
                            string x = words[1].Replace("\"", "");
                            string c = x.Replace(",", "");
                            if (line2 != words[0] && words[0].Length < 25  && words[1] == distinct[w].Trim())
                            {

                                f.WriteLine("<sscc>" + words[0].Replace("\"", "") + "</sscc>");
                                line2 = words[0];
                            }
                            if (line2 != words[0] && words[0].Length > 25 && words[1] == distinct[w].Trim())
                            {

                                f.WriteLine("<sgtin>" + words[0].Replace("\"", "") + "</sgtin>");
                                line2 = words[0];
                            }
                            i++;
                        }
                    }
                    f.WriteLine("</order_details>");
                    f.WriteLine("</refusal_sender>");
                    f.WriteLine("</documents>");
                    f.Close();
                }
            }
        }
    }
}


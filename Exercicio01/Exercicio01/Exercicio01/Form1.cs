using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System;

namespace Exercicio01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public string GerarClasse(string nomeClasse, string[] propriedades)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("using System;");
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using System.Linq;");
            sb.AppendLine("using System.Text;");
            sb.AppendLine("using System.Threading.Tasks;");
            sb.AppendLine();
            sb.AppendLine($"namespace {typeof(Program).Assembly.GetName().Name}");
            sb.AppendLine("{");
            sb.AppendLine($"\tinternal class {nomeClasse}");
            sb.AppendLine("\t{");

            foreach (string prop in propriedades)
            {
                sb.AppendLine($"\t\tpublic string {prop} {{ get; set; }}");
            }

            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            listBox1.Items.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(textBox1.Text.Trim());
            textBox1.Clear();
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nomeClasse = textBox2.Text.Trim();
            string[] propriedades = listBox1.Items.Cast<string>().ToArray();

            if (string.IsNullOrWhiteSpace(nomeClasse) || propriedades.Length == 0)
            {
                MessageBox.Show("Preencha o nome da classe e pelo menos uma propriedade.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string codigoGerado = GerarClasse(nomeClasse, propriedades);
            string caminhoArquivo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ClasseGerada.txt");

            try
            {
                File.WriteAllText(caminhoArquivo, codigoGerado);
                MessageBox.Show($"Classe salva em: {caminhoArquivo}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Process.Start(new ProcessStartInfo(caminhoArquivo) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao criar o arquivo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void Form1_Load(object sender, EventArgs e)
        {
            // Código a ser executado ao carregar o formulário
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            // Código para capturar eventos do teclado no textBox1
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            // Código para capturar eventos do teclado no textBox2
        }
    }
}

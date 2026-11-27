using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.Json;
using System.Xml;

namespace eSports
{
    public partial class FormLogs : Form
    {
        public FormLogs()
        {
            InitializeComponent();
        }
        //bin debug logs
        private void mcLogs_DateChanged(object sender, DateRangeEventArgs e)
        {
            string caminhoArquivo =  Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName;

            if (File.Exists(caminhoArquivo))
            {
                using (StreamReader leitor = new StreamReader(caminhoArquivo))
                {
                    // Lê todo o conteúdo do arquivo e joga diretamente na TextBox
                    txtLogs.Text = leitor.ReadToEnd();
                }
            }
            else
            {
                MessageBox.Show("Arquivo não encontrado!");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Xml;
using eSports.Methods;

namespace eSports
{
    public partial class FormCreatePlayer : Form
    {
        public FormCreatePlayer()
        {
            InitializeComponent();
        }


        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {

                bool id = true;//checkID();
                bool name = checkName();
                bool age = checkAge();
                bool nickname = checkNickName();

                if (id && name && age && nickname)
                {
                    //adiciona o jogador à lista de jogadores

                    Player NewPlayer = new Player(int.Parse(txtID.Text), txtName.Text, txtNickName.Text, (int)nudAge.Value);
                }
               
            }
            catch (FormatException fex)
            {
                throw new FormatException("Erro!! O utilizador inseriu um valor errado em ID " + fex.Message);                
            }
            finally
            {
                txtID.Text = "";
                txtID.Focus();
                txtName.Text = "";
                txtNickName.Text = "";
                nudAge.Value = 0;
            }
        }

        bool checkID()
        {
            if (txtID.Text.Trim() == "")
            {
                erpErrors.SetError(txtID, "ID cannot be empty");
                return false;
            }
            else if (!int.TryParse(txtID.Text.Trim(), out _))
            {
                erpErrors.SetError(txtID, "ID must be a valid integer");
                return false;
            }
            else
            {
                erpErrors.SetError(txtID, "");
                return true;
            }
        }

        bool checkName()
        {
            if (txtName.Text.Trim() == "")
            {
                erpErrors.SetError(txtName, "Name cannot be empty");
                return false;
            }
            else
            {
                erpErrors.SetError(txtName, "");
                return true;
            }
        }

        bool checkAge()
        {
            if (nudAge.Value < 15 || nudAge.Value > 45)
            {
                erpErrors.SetError(nudAge, "Age must be between 15 and 45");
                return false;
            }
            else
            {
                erpErrors.SetError(nudAge, "");
                return true;
            }
        }

        bool checkNickName()
        {
            if(txtNickName.Text.Trim() == "")
            {
                erpErrors.SetError(txtNickName, "Nickname cannot be empty");
                return false;
            }
            else
            {
                erpErrors.SetError(txtNickName, "");
                return true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        { 
            this.Close();
        }
    }
}

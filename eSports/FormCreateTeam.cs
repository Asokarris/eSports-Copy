using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Xml;

namespace eSports
{
    public partial class FormCreateTeam : Form
    {
        public FormCreateTeam()
        {
            InitializeComponent();
        }

        private void FormCreateTeam_Load(object sender, EventArgs e)
        {
            cbbListOfTeams.Items.Clear();
            cbbListOfTeams.DataSource = DataBase.PlayersIDs;
            cbbListOfTeams.DisplayMember = "Name";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

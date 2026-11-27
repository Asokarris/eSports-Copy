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
    public partial class FormCreateMatch : Form
    {
        public FormCreateMatch()
        {
            InitializeComponent();
        }

        private void FormCreateMatch_Load(object sender, EventArgs e)
        {
            cbbTeamA.Items.Clear();
            cbbTeamB.Items.Clear();
            cbbTeamA.DataSource = DataBase.MatchersIDs;
            cbbTeamA.DisplayMember = "TeamHouse";
            cbbTeamA.DataSource = DataBase.MatchersIDs;
            cbbTeamA.DisplayMember = "TeamVisitor";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

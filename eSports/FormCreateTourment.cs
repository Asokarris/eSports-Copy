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
    public partial class FormCreateTourment : Form
    {
        public FormCreateTourment()
        {
            InitializeComponent();
        }

        private void FormCreateTourment_Load(object sender, EventArgs e)
        {
            // adicionar info da list a cbb
            cbbListOfTeams.Items.Clear() ;
            cbbListOfMatches.Items.Clear() ;
            cbbListOfTeams.DataSource = DataBase.TeamsIDs;
            cbbListOfTeams.DisplayMember = "Name" ;
            cbbListOfMatches.DataSource = DataBase.MatchersIDs;
            cbbListOfMatches.DisplayMember = "Id" ;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

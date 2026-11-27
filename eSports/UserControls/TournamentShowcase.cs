using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eSports.UserControls
{
    public partial class TournamentShowcase : UserControl
    {
        public TournamentShowcase()
        {
            InitializeComponent();
        }
        private void DrawTournamentMatches(List<Team> teams)
        {
            int byes = (int)Math.Pow(2, Math.Ceiling(Math.Log(teams.Count(), 2))) - teams.Count();

        }
    }
}

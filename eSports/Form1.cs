using eSports.UserControls;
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
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using eSports.Classes;
using eSports.Methods;

namespace eSports
{
    public partial class Form1 : Form
    {
        public Player player1 = new Player(1000, "NAME", "NICKNAME", 30);
        public Form1()
        {
            InitializeComponent();
            DataTransfer.ImportJson(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Save");

            //List<Player> players1 = new List<Player>()
            //{
            //    new Player(0, "Name1", "Nickname1", 20),
            //    new Player(1, "Name2", "Nickname2", 20),
            //    new Player(2, "Name3", "Nickname3", 20),
            //    new Player(3, "Name4", "Nickname4", 20)
            //};

            //List<Player> players2 = new List<Player>()
            //{
            //    new Player(4, "Name5", "Nickname5", 20),
            //    new Player(5, "Name6", "Nickname6", 20),
            //    new Player(6, "Name7", "Nickname7", 20),
            //    new Player(7, "Name8", "Nickname8", 20)
            //};
            //List<Team> teams = new List<Team>(){
            //    new Team(0, "Team1", "Coutnry", players1),
            //    new Team(1, "Team2", "Coutnry", players2)
            //};

            //List<Match> matchs = new List<Match>() {
            //    new Match(0,DateTime.Now, teams[0], teams[1], 5, 10),
            //    new Match(0,DateTime.Now, teams[1], teams[0], 5, 10),
            //    new Match(1,DateTime.Now.AddDays(5), teams[1], teams[0], 5, 10)
            //};
            //List<Tournament> tour = new List<Tournament>(){
            //    new Tournament(0, "Tournament 1", "Omega Strikers", teams, matchs)
            //};
            //DataBase.Championships.Add(new Championship(0, "Championship 1", 2024, tour));

            DataBase.Championships[0].Tournaments[0].Teams[0].Players.Add(new Player(99, "name", "Nick", 17));

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbpMatches.Controls.Clear();
            if (cbbChampionships.SelectedValue != null)
            {
                try
                {
                    if (cbbChampionships.SelectedValue is int id)
                    {
                        foreach (Tournament tournament in DataBase.Championships.Find(c => c.ID == id).Tournaments)
                        {
                            foreach (Match match in tournament.Matchs)
                            {
                                if (match.DateMatch.Date == DateTime.Today)
                                {
                                    MatchShowcase matchshowcase = new MatchShowcase(match);
                                    if (tbpMatches.Controls.Count > 0)
                                    {
                                        matchshowcase.Location = new Point(0, tbpMatches.Controls[tbpMatches.Controls.Count - 1].Bottom + 80);
                                    }
                                    tbpMatches.Controls.Add(matchshowcase);
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {

                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cbbChampionships.DataSource = DataBase.Championships;
            cbbChampionships.DisplayMember = "Name";
            cbbChampionships.ValueMember = "ID";
            tbpTournamets.Controls.Add(new TournamentMatch());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON file (*.json)|*.json";
            try
            {
                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    DataTransfer.ImportJson(dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data: " + ex.Message);
            }
            DataTransfer.ImportJson(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Data.json");
            cbbChampionships.BeginUpdate();
            cbbChampionships.DataSource = null;
            cbbChampionships.DataSource = DataBase.Championships;
            cbbChampionships.DisplayMember = "Name";
            cbbChampionships.ValueMember = "ID";
            cbbChampionships.EndUpdate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "JSON file (*.json)|*.json";
            dialog.FileName = "Data";
            try
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    DataTransfer.ExportJson(dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data: " + ex.Message);
            }
        }

        private void btn_Champions_Click(object sender, EventArgs e)
        {
            FormCreateChampionship ExitForm = Application.OpenForms.OfType<FormCreateChampionship>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormCreateChampionship championship = new FormCreateChampionship();
                championship.Show();
            }
        }

        private void btn_Match_Click(object sender, EventArgs e)
        {
            FormCreateMatch ExitForm = Application.OpenForms.OfType<FormCreateMatch>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormCreateMatch match = new FormCreateMatch();
                match.Show();
            }
        }

        private void btn_Player_Click(object sender, EventArgs e)
        {
            FormCreatePlayer ExitForm = Application.OpenForms.OfType<FormCreatePlayer>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormCreatePlayer player = new FormCreatePlayer();
                player.Show();
            }
        }

        private void btn_Team_Click(object sender, EventArgs e)
        {
            FormCreateTeam ExitForm = Application.OpenForms.OfType<FormCreateTeam>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormCreateTeam team = new FormCreateTeam();
                team.Show();
            }

        }

        private void btn_Tourments_Click(object sender, EventArgs e)
        {
            FormCreatePlayer ExitForm = Application.OpenForms.OfType<FormCreatePlayer>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormCreatePlayer player = new FormCreatePlayer();
                player.Show();
            }
        }

        private void btn_Logs_Click(object sender, EventArgs e)
        {
            FormLogs ExitForm = Application.OpenForms.OfType<FormLogs>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormLogs logs = new FormLogs();
                logs.Show();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DataTransfer.ExportJson(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Data");
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            DataTransfer.ImportJson(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Data");
            cbbChampionships.DataSource = null;
            cbbChampionships.Items.Clear();
            cbbChampionships.DataSource = DataBase.Championships;
            cbbChampionships.DisplayMember = "Name";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DataTransfer.ExportJson(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Save");
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            OpenFileDialog d = new OpenFileDialog();
            if(d.ShowDialog() == DialogResult.OK)
            {
                player1.Avatar = Image.FromFile(d.FileName);
            }
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            pictureBox1.Image = player1.Avatar;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog d = new OpenFileDialog();
            if (d.ShowDialog() == DialogResult.OK)
            {
                string json = File.ReadAllText(d.FileName);
                ExportData data = JsonSerializer.Deserialize<ExportData>(json);
            }
        }
    }
}

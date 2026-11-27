using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace eSports
{
    public class Player
    {
        #region General Properties
            private int m_Id;
            private string m_Name;
            private string m_Nickname;
            private int m_Age;
            private List<int> m_Points = new List<int>();
        #endregion

        #region Custom Properties
            [JsonIgnore, XmlIgnore]
            private Image m_Avatar;
        #endregion

        #region General Getters Setters
        public int ID
        {
            get { return m_Id; }
            set { m_Id = value; }
        }

        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        public string NickName
        {
            get { return m_Nickname; }
            set { m_Nickname = value; }
        }

        public int Age
        {
            get { return m_Age; }
            set { m_Age = value; }
        }

        public List<int> Points
        {
            get { return m_Points; }
            set { m_Points = value; }
        }
        #endregion

        #region Custom Getters Setters
        public Image Avatar
        {
            get { return m_Avatar; }
            set { m_Avatar = value; }
        }

        #endregion
        public Player(int id, string name, string nickname, int age)
        {
            ID = id;
            Name = name;
            NickName = nickname;
            Age = age;
            DataBase.PlayersIDs.Add(id);
        }
    }
}

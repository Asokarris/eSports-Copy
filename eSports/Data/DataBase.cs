using eSports.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eSports
{
    public static class DataBase
    {
        private static List<Championship> m_Championships = new List<Championship>();
        private static List<int> m_TournamentsIDs = new List<int>();
        private static List<int> m_TeamsIDs = new List<int>();
        private static List<int> m_PlayersIDs = new List<int>();
        private static List<int> m_MatchesIDs = new List<int>();

        public static List<Championship> Championships
        {
            get { return m_Championships; }
            set { m_Championships = value; } 
        }
        public static List<int> TournamentsIDs
        {
            get { return m_TournamentsIDs; }
            set { m_TournamentsIDs = value; }
        }
        public static List<int> TeamsIDs
        {
            get { return m_TeamsIDs; }
            set { m_TeamsIDs = value; }
        }
        public static List<int> PlayersIDs
        {
            get { return m_PlayersIDs; }
            set { m_PlayersIDs = value; }
        }
        public static List<int> MatchersIDs
        {
            get { return m_MatchesIDs; }
            set { m_MatchesIDs = value; }
        }
    }

    public class ExportData
    {
        private List<Championship> m_Championships = new List<Championship>();

        public ExportData() { }

        public List<Championship> Championships
        {
            get { return m_Championships; }
            set { m_Championships = value; }
        }
    }
    public static class ImportLog
    {
        public static List<string> Skipped = new List<string>();
    }

    public class SafeListConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsGenericType
                && typeToConvert.GetGenericTypeDefinition() == typeof(List<>);
        }

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            Type itemType = typeToConvert.GetGenericArguments()[0];
            return (JsonConverter)Activator.CreateInstance(
                typeof(SafeListConverter<>).MakeGenericType(itemType));
        }
    }

    public class SafeListConverter<T> : JsonConverter<List<T>>
    {
        public override List<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("A list was expected.");

            List<T> list = new List<T>();

            using (JsonDocument document = JsonDocument.ParseValue(ref reader))
            {
                int index = 0;
                foreach (JsonElement element in document.RootElement.EnumerateArray())
                {
                    try
                    {
                        T item = element.Deserialize<T>(options);
                        if (item != null)
                            list.Add(item);
                    }
                    catch (Exception ex)
                    {
                        ImportLog.Skipped.Add(typeof(T).Name + " #" + index + ": " + ex.Message);
                    }
                    index++;
                }
            }

            return list;
        }

        public override void Write(Utf8JsonWriter writer, List<T> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            foreach (T item in value)
                JsonSerializer.Serialize(writer, item, options);
            writer.WriteEndArray();
        }
    }
    public static class DataTransfer
    {
        private static readonly JsonSerializerOptions ExportOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static void ExportJson(string path)
        {
            ExportData data = new ExportData();
            data.Championships = DataBase.Championships;

            string json = JsonSerializer.Serialize(data, ExportOptions);
            File.WriteAllText(path, json);
        }

        public static void ImportJson(string path)
        {
            JsonSerializerOptions importOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            importOptions.Converters.Add(new SafeListConverterFactory());

            //ImportLog.Skipped.Clear();
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                ExportData data = JsonSerializer.Deserialize<ExportData>(json, importOptions);

                if (data == null || data.Championships == null)
                    throw new InvalidDataException("The file has no data.");

                foreach (Championship championship in data.Championships)
                {
                    if (championship.Tournaments == null)
                        championship.Tournaments = new List<Tournament>();

                    foreach (Tournament tournament in championship.Tournaments)
                    {
                        if (tournament.Teams == null) tournament.Teams = new List<Team>();
                        if (tournament.Matchs == null) tournament.Matchs = new List<Match>();
                        if (tournament.Layout == null) tournament.Layout = MatchLayoutPresets.Cs2();
                    }
                }

                DataBase.Championships.Clear();
                DataBase.Championships.AddRange(data.Championships);
            }
        }
    }
}

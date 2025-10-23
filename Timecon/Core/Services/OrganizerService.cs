using System.Text.Json;
using Timecon.Core.Models;

namespace Timecon.Core.Services
{
    public class OrganizerService
    {
        private readonly string _dataPath;
        private OrganizerData _data;

        public OrganizerService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(appDataPath, "Timecon");
            Directory.CreateDirectory(appFolder);
            _dataPath = Path.Combine(appFolder, "organizer_data.json");

            LoadData();
        }

        public OrganizerData GetData() => _data;

        public void SaveData()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_data, options);
                File.WriteAllText(_dataPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных органайзера: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_dataPath))
                {
                    string json = File.ReadAllText(_dataPath);
                    _data = JsonSerializer.Deserialize<OrganizerData>(json) ?? new OrganizerData();
                }
                else
                {
                    _data = new OrganizerData();
                    SaveData();
                }
            }
            catch (Exception)
            {
                _data = new OrganizerData();
            }
        }

        // Методы для работы с событиями
        public void AddEvent(CalendarEvent calendarEvent)
        {
            _data.Events.Add(calendarEvent);
            SaveData();
        }

        public void RemoveEvent(CalendarEvent calendarEvent)
        {
            _data.Events.Remove(calendarEvent);
            SaveData();
        }

        // Методы для работы с задачами
        public void AddTask(TaskItem task)
        {
            _data.Tasks.Add(task);
            SaveData();
        }

        public void RemoveTask(TaskItem task)
        {
            _data.Tasks.Remove(task);
            SaveData();
        }

        // Методы для работы с контактами
        public void AddContact(Contact contact)
        {
            _data.Contacts.Add(contact);
            SaveData();
        }

        public void RemoveContact(Contact contact)
        {
            _data.Contacts.Remove(contact);
            SaveData();
        }
    }
}
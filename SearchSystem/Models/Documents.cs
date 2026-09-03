namespace SearchSystem.Models
{
    public class Documents //Таблица непосредственно с документами
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? OriginalFileName { get; set; } // Название документа для учителя
        public string Description { get; set; } = string.Empty; // Описание или Ключевые слова
        public DateTime DocDate { get; set; }     // Дата самого документа
        public bool IsDigital { get; set; }       // Электронный или Бумажный?
        public string? FilePath { get; set; }     // Имя уникального файла на диске
        public int? LocationId { get; set; }     // Ссылка на физическое место (для бумажных)
        public Location? Location { get; set; } //Связь с локацией
    }
}

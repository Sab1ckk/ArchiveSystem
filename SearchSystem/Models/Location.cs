namespace SearchSystem.Models
{
    public class Location //Место физического хранения бумажных документов
    {
        public int Id { get; set; }
        public string Rack {  get; set; } = string.Empty; //Стиллаж
        public string Shelf { get; set; } = string.Empty; //Полка
        public string? Box { get; set; } //Коробка если есть
        public List<Documents> Documents { get; set; } = new(); //Связь с документами
    }
}

namespace TeamWebApi.Models
{
    public class BreakfastFood
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MainIngredient { get; set; }
        public bool IsSavory { get; set; }
        public int Calories { get; set; }
    }
}
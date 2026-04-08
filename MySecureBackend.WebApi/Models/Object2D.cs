namespace MySecureBackend.WebApi.Models
{
    public class Object2D
    {
        public Guid Id { get; set; }
        public string PrefabId { get; set; } = string.Empty;
        public float PositionX { get; set; }
        public float PositionY { get; set; }
        public int SortingLayer { get; set; }
        public Guid Environment2DId { get; set; }
    }
}


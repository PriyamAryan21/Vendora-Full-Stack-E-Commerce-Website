namespace server.Entities
{
    public abstract class AutitBaseEntity
    {
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public bool isDeleted { get; set; } = false;
    }
}

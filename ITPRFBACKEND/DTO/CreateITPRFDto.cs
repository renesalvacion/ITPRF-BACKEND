namespace ITPRFBACKEND.DTO
{
    public class CreateITPRFDto
    {
        public string ProjectType { get; set; } = null!;

        public string? Branch { get; set; }
        public int PmId { get; set; }


        public string SystemName { get; set; } = null!;

        public string Department { get; set; } = null!;

        public DateTime ExpectedDate { get; set; }

        public string Purpose { get; set; } = null!;

        public string? DetailedDescription { get; set; }
     
    }
}
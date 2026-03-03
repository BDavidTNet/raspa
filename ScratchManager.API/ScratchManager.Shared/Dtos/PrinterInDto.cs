namespace ScratchManager.Shared.Dtos
{
    public class PrinterInDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string SharedFolderPath { get; set; } = null!;

        public string SharedFolderUser { get; set; } = null!;

        public string SharedFolderPassword { get; set; } = null!;

        public bool IsActive { get; set; }

    }

}

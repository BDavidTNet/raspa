namespace ScratchManager.Shared.Dtos
{
    public class PrinterOutDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string SharedFolderPath { get; set; } = null!;

        public bool IsActive { get; set; }

    }

}

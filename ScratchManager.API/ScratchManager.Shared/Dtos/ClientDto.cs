using ScratchManager.Shared.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace ScratchManager.Shared.Dtos
{
    public class ClientDto
    {

        public int Id { get; set; }

        [Display(Name = "Nombre")]
        [RequiredEs]
        [StringLengthEs(100, MinimumLength = 4)]
        [AlphanumericEs(AllowSpaces = true, Es = true)]
        public string Name { get; set; } = null!;


        [Display(Name = "Prefijo")]
        [RequiredEs]
        [StringLengthEs(3, MinimumLength = 1)]
        [AlphanumericEs(AllowSpaces = false, Es = true)]
        public string Prefix { get; set; } = null!;


        [Display(Name = "Activo")]
        [RequiredEs]
        public bool IsActive { get; set; }

    }
}

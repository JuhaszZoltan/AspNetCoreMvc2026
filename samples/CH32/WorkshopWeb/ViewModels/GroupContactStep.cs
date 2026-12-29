using System.ComponentModel.DataAnnotations;
using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 29.4: minden lépésnek saját modellje és saját szabályai vannak.
// 2. lépés: kik vagytok?
public class GroupContactStep
{
    [Required(ErrorMessage = "Add meg a csoport nevét.")]
    [StringLength(100, ErrorMessage = "A név legfeljebb 100 karakter.")]
    [Display(Name = "Iskola, cég vagy a csoport neve")]
    public string? Organization { get; set; }

    [Required(ErrorMessage = "Telefonszám nélkül nem tudunk egyeztetni.")]
    [Phone(ErrorMessage = "Ez nem telefonszám.")]
    [StringLength(30, ErrorMessage = "A telefonszám legfeljebb 30 karakter.")]
    [Display(Name = "Telefonszám")]
    public string? Phone { get; set; }

    [StringLength(500, ErrorMessage = "A megjegyzés legfeljebb 500 karakter.")]
    [Display(Name = "Amit még tudnunk kell")]
    public string? Note { get; set; }

    public static GroupContactStep From(GroupRequest? request)
    {
        return new GroupContactStep
        {
            Organization = request?.Organization,
            Phone = request?.Phone,
            Note = request?.Note
        };
    }

    public void CopyTo(GroupRequest request)
    {
        request.Organization = Organization;
        request.Phone = Phone;
        request.Note = Note;
    }
}

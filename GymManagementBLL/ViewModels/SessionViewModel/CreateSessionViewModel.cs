using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels
{
    public class CreateSessionViewModel
    {
        [Required(ErrorMessage ="Description Is Required")]
        [StringLength (500,MinimumLength =10,ErrorMessage ="Description must Be Between 10 And 500" )]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage ="Capacity Is Required")]
        [Range(0,25,ErrorMessage ="Capacity Must Be Between 0 And 25")]
        public int Capacity { get; set; }

        [Required(ErrorMessage ="Start Date Is Required")]
        [Display(Name ="Start Date & Time")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage ="End Date Is Required ")]
        [Display(Name ="Start date & Time")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage ="Trainer Is Required")]
        [Display(Name ="Trainer")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage ="Category Is Required")]
        [Display(Name="Category")]
        public int CategoryId { get; set; }


    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels
{
    public class UpdatePlanViewModel
    {
        public string PlanName { get; set; } = null!;

        [Required(ErrorMessage ="Description Is Required")]
        [StringLength(200 , MinimumLength = 5 , ErrorMessage ="Description Must Be Between 5 And 200 characters")]
        public string Description { get; set; } = null!;
       
        [Required(ErrorMessage ="Duration Days Is Required")]
        [Range(1 , 365 ,ErrorMessage ="Duration Days Must Be Between 1 And 365 Days")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage ="Price Is Required")]
        [Range(0.01 , 10000 , ErrorMessage ="Price Must Be Greater than 0")]
        public decimal Price { get; set; }

    }
}

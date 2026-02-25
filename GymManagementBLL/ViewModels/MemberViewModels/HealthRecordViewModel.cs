using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels
{
    public class HealthRecordViewModel
    {
      [Range(0.1, 300,ErrorMessage ="Height Must Be Bigger Than 0")]
      public decimal Height { get; set; }

      [Range(0.1, 500,ErrorMessage ="Weight Must Be Bigger Than 0")]
      public decimal Weight { get; set; }
      public string? BloodType { get; set; }
      public string? Note { get; set; } = null!;
     
    }
}

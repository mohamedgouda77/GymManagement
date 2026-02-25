using GymManagementDAL.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name Is Required")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name must contain letters and spaces only.")]      
        public string Name { get; set; } = null!;
        public string? Photo { get; set; }

        [Required(ErrorMessage ="Email Is Required")]
        [EmailAddress(ErrorMessage =("Invalid Email Address"))]
        [DataType(DataType.EmailAddress)]
        public string Email {  set; get; } = null!;
        
        [Required(ErrorMessage ="Phone Is Required")]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Invalid Phone Number")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage ="Date Of Birth Is Required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage ="Gender Is Required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage ="Building Number Is Required")]
        [Range(1 , int.MaxValue,ErrorMessage ="Building Number Must Be Bigger Than 0")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage ="City Is Required")]
        [StringLength(100,MinimumLength =2,ErrorMessage ="City Must Be Between 2 And 100 Characters ")]
        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF\s]+$",  ErrorMessage = "Can only contain letters and spaces")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 And 200 Characters ")]
        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF\s]+$", ErrorMessage = "Can only contain letters and spaces")]
        public string Street { get; set; } = null!;


        public HealthRecordViewModel HealthRecordViewModel { get; set; } = null!;
















    }
}

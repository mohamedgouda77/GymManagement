using GymManagementDAL.Entities;
using GymManagementDAL.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels
{
    public class CreateTrainerViewModel
    {

        [Required(ErrorMessage ="Name Is Required")]
        [RegularExpression(@"^[\u0600-\u06FFa-zA-Z]+( [\u0600-\u06FFa-zA-Z]+)*$",ErrorMessage = "Name must contain letters and single spaces only")]
        public string Name { get; set; } = null!;
        public string? Photo {  get; set; }

        [Required(ErrorMessage ="Email Is Required")]
        [EmailAddress(ErrorMessage ="Email Is Not valid")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage ="Phone Number Is Required")]
        [RegularExpression(@"^01[0-2,5][0-9]{8}$",ErrorMessage = "Please enter a valid Egyptian mobile number")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage ="Date Of Birth Is Required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; } 

        [Required(ErrorMessage ="Gender Is Required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage ="Building Number Is Required")]
        [Range(1 , int.MaxValue, ErrorMessage ="Building Number Must Be Bigger Than 0")]
        public int BuildingNumber { get; set; } 
        [Required(ErrorMessage ="City Name Is Required")]
        [StringLength(100,MinimumLength =2 , ErrorMessage ="City Name Must Be Between 2 And 100 Characteres")]
        [RegularExpression(@"^[\u0600-\u06FFa-zA-Z]+( [\u0600-\u06FFa-zA-Z]+)*$", ErrorMessage = "Name must contain letters and single spaces only")]
        public string City { get; set; } = null!;
        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Street Number Must Be Between 2 And 100 Characteres")]
        [RegularExpression(@"^[\u0600-\u06FFa-zA-Z]+( [\u0600-\u06FFa-zA-Z]+)*$", ErrorMessage = "Street Name must contain letters and single spaces only")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage ="Speciality Is Required")]
        [EnumDataType(typeof(Specialties))]
        public Specialties Specialties { get; set; } 

    }
}

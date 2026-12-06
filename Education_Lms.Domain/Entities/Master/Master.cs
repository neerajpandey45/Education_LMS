using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Domain.Entities.Master
{
    #region CountryMaster
    public class CountryMaster
    {
        [Key]
        public Guid CountryID { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; } = "Admin";
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedIPAddress { get; set; }
        public string? ModifiedIPAddress { get; set; }
    }
    #endregion CountryMaster

    #region UserMaster
    public class UserMaster
    {
        [Key]
        public Guid? UserID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailID { get; set; }
        public string? PhoneNo { get; set; }
        public string? AlternatePhoneNo { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Password { get; set; }
        public string? CountryCode { get; set; }
        public string? StateCode { get; set; }
        public string? CityName { get; set; }
        public Guid UserRoleID { get; set; }
        public string? Pincode { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime? PasswordChangedDate { get; set; }
    }
    #endregion UserMaster

    #region RoleMaster
    public class RoleMaster
    {
        [Key]
        public Guid? RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? RoleDescription { get; set; }
    }
    #endregion RoleMaster
}

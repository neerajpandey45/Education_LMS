using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Application.DTOs.Master
{
    #region CountryMaster
    public class CountryMasterRequest
    {
        public Guid? CountryID { get; set; } 
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class CountryMasterResponse
    {
        public Guid CountryID { get; set; }

        public string? CountryCode { get; set; }

        public string? CountryName { get; set; }

        public bool IsActive { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }
    }
    #endregion CountryMaster

    #region UserMaster
    public class UserMasterRequest
    {
        public Guid? UserID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailID { get; set; }
        public string? PhoneNo { get; set; }
        public string? AlternatePhoneNo { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Password { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Pincode { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
    }

    public class UserMasterResponse
    {
        public Guid? UserID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
    public class UserMasterDetailsResponse
    {
        public Guid? UserID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailID { get; set; }
        public string? PhoneNo { get; set; }
        public string? AlternatePhoneNo { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Password { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Pincode { get; set; }
        public bool IsActive { get; set; } = false;
    }
    #endregion UserMaster
}

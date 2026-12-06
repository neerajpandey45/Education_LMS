using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Education_Lms.Application.Common
{
    public class CommonMethod
    {
        public static void ValidateRequired(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} is required.");
        }

        public static void ValidateMaxLength(string? value, string fieldName, int maxLength)
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length > maxLength)
                throw new ArgumentException($"{fieldName} cannot exceed {maxLength} characters.");
        }

        public static void ValidateEmail(string? email)
        {
            ValidateRequired(email, "Email ID");

            if (!Regex.IsMatch(email!.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Please enter a valid email ID.");
        }

        public static void ValidateNumeric(string? value, string fieldName)
        {
            ValidateRequired(value, fieldName);

            if (!Regex.IsMatch(value!.Trim(), @"^\d+$"))
                throw new ArgumentException($"{fieldName} must contain numeric values only.");
        }

        public static void ValidatePhoneNumber(string? phone, bool isRequired = true)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                if (isRequired)
                    ValidateRequired(phone, "Phone number");

                return;
            }

            ValidateNumeric(phone, "Phone number");

            if (phone.Trim().Length != 10)
                throw new ArgumentException("Phone number must be exactly 10 digits.");
        }

        public static void ValidatePincode(string? pincode)
        {
            ValidateNumeric(pincode, "Pincode");

            if (pincode!.Trim().Length != 6)
                throw new ArgumentException("Pincode must be exactly 6 digits.");
        }
        public static void ValidatePassword(string? password)
        {
            string message = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                message = "Password is required.";
            }
            else if (password.Length < 8)
            {
                message = "Password must contain at least 8 characters.";
            }
            else if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                message = "Password must contain at least one uppercase letter.";
            }
            else if (!Regex.IsMatch(password, @"[a-z]"))
            {
                message = "Password must contain at least one lowercase letter.";
            }
            else if (!Regex.IsMatch(password, @"\d"))
            {
                message = "Password must contain at least one number.";
            }
            else if (!Regex.IsMatch(password, @"[^a-zA-Z0-9\s]"))
            {
                message = "Password must contain at least one special character.";
            }

            if (!string.IsNullOrEmpty(message))
            {
                throw new ArgumentException(message);
            }

            return;
        }
        #region Common Message Response
        public class ApiResponse<T>
        {
            public bool Status { get; set; }
            public string Message { get; set; } = string.Empty;
            public T? Data { get; set; }
            public string? Focus { get; set; }
        }
        public static ApiResponse<T> Response<T>(bool status, string message, T? data = default, string? focus = null)
        {
            return new ApiResponse<T>
            {
                Status = status, Message = message,Data = data,Focus = focus
            };
        }
        public static string SomethingWentWrong = "Something went wrong. Please try again later.";
        public static string NoRecordFound = "No record found.";
        public static string RecordFetchedSuccessfully = "Record fetched successfully.";

        #endregion Commom Message Resposne
    }
}

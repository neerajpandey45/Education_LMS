using Education_Lms.Application.Common;
using Education_Lms.Application.Common.Validation;
using Education_Lms.Application.DTOs.Master;
using Education_Lms.Application.Interfaces.Repositories.Master;
using Education_Lms.Application.Interfaces.Services.Master;
using Education_Lms.Domain.Entities.Master;

namespace Education_Lms.Application.Services.Master
{
    public class UserMasterService :IUserMasterService
    {
        private readonly IUserMasterRepository _userRepository;

        public UserMasterService(IUserMasterRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Insert / Update User
        public async Task<UserMasterResponse> InsertUpdateUserAsync(UserMasterRequest request, CancellationToken cancellationToken = default)
        {
            ValidateRequest(request);

            // Duplicate Email Check
            bool emailExists = await _userRepository.ExistsByUserEmailAsync(request.EmailID, request.UserID, cancellationToken);
            bool PhoneNoExists = await _userRepository.ExistsByUserPhoneAsync(request.PhoneNo, request.UserID, cancellationToken);

            if (emailExists)
                throw new FieldValidationException("Email ID already exists.", "txtEmailID");


            if (PhoneNoExists)
                throw new FieldValidationException("Phone No already exists.", "txtPhoneNo");

            UserMaster user;

            // INSERT
            if (request.UserID == null || request.UserID == Guid.Empty)
            {
                user = new UserMaster
                {
                    UserID = Guid.NewGuid(),
                    FirstName = request.FirstName.Trim(),
                    LastName = request.LastName.Trim(),
                    EmailID = request.EmailID.Trim(),
                    PhoneNo = request.PhoneNo,
                    AlternatePhoneNo = request.AlternatePhoneNo,
                    Address1 = request.Address1.Trim(),
                    CountryCode = request.Country,
                    StateCode= request.State,
                    CityName = request.City,
                   // UserRoleID = request.Role,
                    Pincode = request.Pincode,
                    Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };

                await _userRepository.AddUserAsync(user);
            }
            // UPDATE
            else
            {
                user = await _userRepository.GetUserByIdAsync(request.UserID.Value);

                if (user == null)
                    throw new ArgumentException("User not found.");

                user.FirstName = request.FirstName.Trim();
                user.LastName = request.LastName.Trim();
                user.EmailID = request.EmailID.Trim();
                user.PhoneNo = request.PhoneNo;
                user.AlternatePhoneNo = request.AlternatePhoneNo;
                user.Address1 = request.Address1.Trim();
                user.CountryCode = request.Country;
                user.StateCode = request.State;
                user.CityName = request.City;
                user.Pincode = request.Pincode;
                user.ModifiedDate=DateTime.UtcNow;
                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    CommonMethod.ValidatePassword(request.Password);

                    user.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);

                    user.PasswordChangedDate = DateTime.UtcNow;
                }
                _userRepository.UpdateUser(user);
            }

            //await _userRepository.SaveChangesAsync();

            try
            {
                await _userRepository.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                var error = ex.GetBaseException().Message;
                throw new Exception("Database Error: " + error, ex);
            }
            return MapToResponse(user);
        }

        // Get All Users
        // Get All Users
        public async Task<IReadOnlyList<UserMasterResponse>> GetAllUserAsync(CancellationToken cancellationToken = default)
        {
            var users = await _userRepository.GetAllUserAsync(cancellationToken);

            // Agar repository se List milti hai toh use IReadOnlyList mein convert karne ke liye .ToList() ya .AsReadOnly() use kar sakte hain
            return users.Select(MapToResponse).ToList();
        }

        // Get User By ID
        public async Task<UserMasterDetailsResponse> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
                throw new ArgumentException("User not found.");

           return MapToDetailsResponse(user);
        }

        // Delete User
        public async Task<bool> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
                throw new ArgumentException("User not found.");

            _userRepository.DeleteUser(user);

            await _userRepository.SaveChangesAsync();

            return true;
        }

        // Request Validation
        private static void ValidateRequest(UserMasterRequest request)
        {
            if (request == null)
                throw new ArgumentException("Request cannot be null.");

            FieldValidator.Check(request.FirstName, "first name", "txtFirstName", FieldType.Enter, 100);
            FieldValidator.Check(request.LastName, "last name", "txtLastName", FieldType.Enter, 100);
            FieldValidator.Check(request.EmailID, "email ID", "txtEmailID", FieldType.Enter);

            CommonMethod.ValidateEmail(request.EmailID);

            if (!string.IsNullOrWhiteSpace(request.PhoneNo))
                CommonMethod.ValidatePhoneNumber(request.PhoneNo, false);

            if (!string.IsNullOrWhiteSpace(request.AlternatePhoneNo))
                CommonMethod.ValidatePhoneNumber(request.AlternatePhoneNo, false);

            FieldValidator.Check(request.Address1, "address 1", "txtAddress1", FieldType.Enter, 300);
            FieldValidator.Check(request.Country, "country", "ddlCountry", FieldType.Select);
            FieldValidator.Check(request.State, "state", "ddlState", FieldType.Select);
            FieldValidator.Check(request.City, "city", "ddlCity", FieldType.Select);
            //FieldValidator.Check(request.Role, "role", "ddlRole", FieldType.Select);

            if (request.UserID == null || request.UserID == Guid.Empty)
            {
                FieldValidator.Check(request.Password, "password", "txtPassword", FieldType.Enter);
            }
            if (request.Password != "")
            {
                CommonMethod.ValidatePassword(request.Password);
            }

            if (!string.IsNullOrWhiteSpace(request.Pincode))
                CommonMethod.ValidatePincode(request.Pincode);

        }

        // Response Mapping
        private static UserMasterResponse MapToResponse(UserMaster user)
        {
            return new UserMasterResponse
            {
                UserID = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName             
            };
        }
        private static UserMasterDetailsResponse MapToDetailsResponse(UserMaster user)
        {
            return new UserMasterDetailsResponse
            {
                UserID = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailID = user.EmailID,
                PhoneNo = user.PhoneNo,
                AlternatePhoneNo = user.AlternatePhoneNo,
                Address1 = user.Address1,
                Country = user.CountryCode,
                State = user.StateCode,
                City = user.CityName,
                Pincode = user.Pincode,
                IsActive = user.IsActive
            };
        }
    }
}

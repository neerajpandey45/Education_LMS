
using Education_Lms.Application.Common;
using Education_Lms.Application.Common.Validation;
using Education_Lms.Application.DTOs.Master;
using Education_Lms.Application.Interfaces.Services;
using Education_Lms.Application.Interfaces.Services.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Education_Lms.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly ICountryMasterService _countryMasterService;
        private readonly IUserMasterService _userMasterService;

        public MasterController(ICountryMasterService countryMasterService, IUserMasterService userMasterService)
        {
            _countryMasterService = countryMasterService;
            _userMasterService = userMasterService;
        }

        #region Country Master

        [HttpPost("InsertUpdateCountry")]
        public async Task<IActionResult> InsertUpdateCountry([FromBody] CountryMasterRequest request, CancellationToken cancellationToken)
        {
            IActionResult response;

            try
            {
                var isInsert = request.CountryID == null || request.CountryID == Guid.Empty;

                var result = await _countryMasterService.InsertUpdateAsync(request, cancellationToken);

                if (isInsert)
                {
                    response = CreatedAtAction(nameof(GetCountryById), new { countryId = result.CountryID },
                    CommonMethod.Response(true, "Country saved successfully.", result));
                }
                else
                {
                    response = Ok(CommonMethod.Response(true, "Country updated successfully.", result));
                }
            }
            catch (FieldValidationException ex)
            {
                response = BadRequest(CommonMethod.Response<object>(false, ex.Message, focus: ex.ControlId));
            }
            catch (ArgumentException ex)
            {
                response = BadRequest(CommonMethod.Response<object>(false, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                response = Conflict(CommonMethod.Response<object>(false, ex.Message));
            }
            catch (Exception)
            {
                response = StatusCode(500, CommonMethod.Response<object>(false, CommonMethod.SomethingWentWrong));
            }

            return response;
        }

        [HttpGet("Country/{countryId:guid}")]
        public async Task<IActionResult> GetCountryById(Guid countryId, CancellationToken cancellationToken)
        {
            IActionResult response;

            try
            {
                var result = await _countryMasterService.GetByIdAsync(countryId, cancellationToken);

                if (result == null)
                {
                    response = NotFound(CommonMethod.Response<object>(false,CommonMethod.NoRecordFound));
                }
                else
                {
                    response = Ok(CommonMethod.Response(true, CommonMethod.RecordFetchedSuccessfully, result));
                }
            }
            catch (Exception)
            {
                response = StatusCode(500, CommonMethod.Response<object>(false, CommonMethod.SomethingWentWrong));
            }

            return response;
        }

        [HttpGet("Countries")]
        public async Task<IActionResult> GetAllCountries(CancellationToken cancellationToken)
        {
            IActionResult response;

            try
            {
                var result = await _countryMasterService.GetAllAsync(cancellationToken);

                response = Ok(CommonMethod.Response(true, CommonMethod.RecordFetchedSuccessfully, result));
            }
            catch (Exception)
            {
                response = StatusCode(500, CommonMethod.Response<object>(false, CommonMethod.SomethingWentWrong));
            }

            return response;
        }

        [HttpDelete("Country/{countryId:guid}")]
        public async Task<IActionResult> DeleteCountry(Guid countryId, CancellationToken cancellationToken)
        {
            IActionResult response;

            try
            {
                var deleted = await _countryMasterService.DeleteAsync(countryId, cancellationToken);

                if (!deleted)
                {
                    response = NotFound(CommonMethod.Response<object>(false, "Country not found."));
                }
                else
                {
                    response = Ok(CommonMethod.Response<object>(true, "Country deleted successfully."));
                }
            }
            catch (Exception)
            {
                response = StatusCode(500, CommonMethod.Response<object>(false, CommonMethod.SomethingWentWrong));
            }

            return response;
        }

        #endregion

        #region User Master

        [HttpPost("InsertUpdateUser")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> InsertUpdateUser([FromBody] UserMasterRequest request, CancellationToken cancellationToken)
        {
            IActionResult response;

            try
            {
                var isInsert = request.UserID == null || request.UserID == Guid.Empty;

                var result = await _userMasterService.InsertUpdateUserAsync(request, cancellationToken);

                if (isInsert)
                {
                    response = CreatedAtAction(nameof(GetUserById), new { userId = result.UserID },
                        CommonMethod.Response(true, "User saved successfully.", result));
                }
                else
                {
                    response = Ok(CommonMethod.Response(true, "User updated successfully.", result));
                }
            }
            catch (FieldValidationException ex)
            {
                response = BadRequest(CommonMethod.Response<object>(false, ex.Message, focus: ex.ControlId));
            }
            catch (ArgumentException ex)
            {
                response = BadRequest(CommonMethod.Response<object>(false, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                response = Conflict(CommonMethod.Response<object>(false, ex.Message));
            }
            catch (Exception ex)
            {
                response = StatusCode(500, CommonMethod.Response<object>(false, CommonMethod.SomethingWentWrong));
            }

            return response;
        }

        [HttpGet("User/{userId:guid}")]
        public async Task<IActionResult> GetUserById(Guid userId, CancellationToken cancellationToken)
        {
            IActionResult response;

            try
            {
                var result = await _userMasterService.GetUserByIdAsync(userId, cancellationToken);

                if (result == null)
                {
                    response = NotFound(CommonMethod.Response<object>(false, CommonMethod.NoRecordFound));
                }
                else
                {
                    response = Ok(CommonMethod.Response(true, CommonMethod.RecordFetchedSuccessfully, result,"txtFirstName"));
                }
            }
            catch (Exception)
            {
                response = StatusCode(500, CommonMethod.Response<object>(false, CommonMethod.SomethingWentWrong));
            }

            return response;
        }

        [HttpGet("Users")]
        public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
        {
            IActionResult response;

            try
            {
                var result = await _userMasterService.GetAllUserAsync(cancellationToken);

                response = Ok(CommonMethod.Response(true,CommonMethod.RecordFetchedSuccessfully, result));
            }
            catch (Exception)
            {
                response = StatusCode(500, CommonMethod.Response<object>(false, CommonMethod.SomethingWentWrong));
            }

            return response;
        }

        [HttpDelete("User/{userId:guid}")]
        public async Task<IActionResult> DeleteUser(Guid userId, CancellationToken cancellationToken)
        {
            IActionResult response;

            try
            {
                var deleted = await _userMasterService.DeleteUserAsync(userId, cancellationToken);

                if (!deleted)
                {
                    response = NotFound(CommonMethod.Response<object>(false, CommonMethod.NoRecordFound));
                }
                else
                {
                    response = Ok(CommonMethod.Response<object>(true, "User deleted successfully."));
                }
            }
            catch (Exception)
            {
                response = StatusCode(500, CommonMethod.Response<object>(false,CommonMethod.SomethingWentWrong));
            }

            return response;
        }

        #endregion
    }
}

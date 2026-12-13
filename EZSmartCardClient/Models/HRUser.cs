using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EZSmartCardClient.Models;

public class HRUser
{
    /// <summary>
    /// The only date of birth format EZSmartCard accepts, because it is the format the ID
    /// verification reads off the identity document.
    /// </summary>
    public const string DOBFormat = "yyyy-MM-dd";

    public HRUser() { }

    public HRUser(string firstName, string lastName, string email, string managerEmail)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Alias = email.Split("@")[0];
        Active = true;
        ManagerEmail = managerEmail;
    }

    public override bool Equals(object? obj)
    {
        if (obj is HRUser user)
        {
            return Email == user.Email
                && FirstName == user.FirstName
                && MiddleName == user.MiddleName
                && LastName == user.LastName
                && Email == user.Email
                && Alias == user.Alias
                && ManagerEmail == user.ManagerEmail
                && Clearances == user.Clearances
                && CostCenter == user.CostCenter
                && Active == user.Active
                && DocumentNumber == user.DocumentNumber
                && DOB == user.DOB
                && Country == user.Country
                && UserGuid == user.UserGuid;
        }
        return false;
    }

    /// <summary>
    /// Rewrites <see cref="DOB"/> as yyyy-MM-dd. A serialized date and time
    /// (1990-03-04T00:00:00) keeps the date it was written with; any other date is read
    /// with this machine's culture. A value that is not a date is left as it is, and the
    /// server reports it in <see cref="HRAddResponseModel.InvalidDOBEmails"/>.
    /// </summary>
    public void NormalizeDOB()
    {
        if (string.IsNullOrWhiteSpace(DOB))
        {
            DOB = string.Empty;
            return;
        }
        string trimmedDOB = DOB.Trim();
        if (IsDOBFormat(trimmedDOB))
        {
            DOB = trimmedDOB;
            return;
        }
        if (
            trimmedDOB.Length > DOBFormat.Length
            && trimmedDOB[DOBFormat.Length] == 'T'
            && IsDOBFormat(trimmedDOB.Substring(0, DOBFormat.Length))
        )
        {
            DOB = trimmedDOB.Substring(0, DOBFormat.Length);
            return;
        }
        if (
            DateTime.TryParse(
                trimmedDOB,
                CultureInfo.CurrentCulture,
                DateTimeStyles.None,
                out DateTime parsedDOB
            )
        )
        {
            DOB = parsedDOB.ToString(DOBFormat, CultureInfo.InvariantCulture);
        }
    }

    private static bool IsDOBFormat(string dob)
    {
        return DateOnly.TryParseExact(
            dob,
            DOBFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _
        );
    }

    public override int GetHashCode()
    {
        // ReSharper disable once NonReadonlyMemberInGetHashCode
        return Email.GetHashCode();
    }

    [JsonPropertyName("FirstName")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("MiddleName")]
    public string MiddleName { get; set; } = string.Empty;

    [JsonPropertyName("LastName")]
    public string LastName { get; set; } = string.Empty;

    [JsonPropertyName("Email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("Alias")]
    public string Alias { get; set; } = string.Empty;

    /// <summary>
    /// Entra ID (Azure AD) object ID of the user. Populated when the user is sourced from
    /// Entra so lifecycle reconciliation can match on this immutable ID instead of email.
    /// </summary>
    [JsonPropertyName("UserGuid")]
    public string UserGuid { get; set; } = string.Empty;

    [JsonPropertyName("ManagerEmail")]
    public string ManagerEmail { get; set; } = string.Empty;

    [JsonPropertyName("Clearances")]
    public string Clearances { get; set; } = string.Empty;

    [JsonPropertyName("CostCenter")]
    public string CostCenter { get; set; } = string.Empty;

    [JsonPropertyName("Active")]
    public bool Active { get; set; }

    [JsonPropertyName("Deleted")]
    public bool Deleted { get; set; } = false;

    [JsonPropertyName("LastUpdated")]
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("DeleteTime")]
    public DateTime? DeleteTime { get; set; }

    [JsonPropertyName("RemovedFromDomains")]
    public bool RemovedFromDomains { get; set; } = false;

    [JsonPropertyName("DocumentNumber")]
    public string DocumentNumber { get; set; } = string.Empty; //optional for ID verification

    /// <summary>
    /// Optional, for ID verification: the date of birth as yyyy-MM-dd (<see cref="DOBFormat"/>).
    /// </summary>
    [JsonPropertyName("DOB")]
    public string DOB { get; set; } = string.Empty;

    [JsonPropertyName("Country")]
    public string Country { get; set; } = string.Empty; //optional for ID verification
}

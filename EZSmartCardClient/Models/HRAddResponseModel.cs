using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EZSmartCardClient.Models;

public class HRAddResponseModel
{
    [JsonPropertyName("Added")]
    public List<HRUser> Added { get; set; } = new();

    [JsonPropertyName("Updated")]
    public List<HRUser> Updated { get; set; } = new();

    [JsonPropertyName("Invalid")]
    public List<HRUser> Invalid { get; set; } = new();

    /// <summary>
    /// Emails of users whose DOB was not a yyyy-MM-dd date. The rest of each user was still
    /// added or updated; the DOB was not.
    /// </summary>
    [JsonPropertyName("InvalidDOBEmails")]
    public List<string> InvalidDOBEmails { get; set; } = new();
}

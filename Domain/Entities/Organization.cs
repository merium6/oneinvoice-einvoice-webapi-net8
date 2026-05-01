using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Organization : BaseEntity<int> // Use int

{
    public  string OrgName { get; private set; }
    public  string OrgEmail { get; private set; }
    public  string OrgAddress { get; private set; }
    public ICollection<Company> Companies { get; set; }
    public ICollection<UserCompany> UserCompanies { get; set; } // Track users in the organization

    // ✅ Constructor for creating new organizations
    public Organization(string orgName, string orgEmail, string orgAddress)
    {
        OrgName = orgName;
        OrgEmail = orgEmail;
        OrgAddress = orgAddress;
    }

    // ✅ Method for updating organization details
    public void Update(string orgName, string orgEmail, string orgAddress)
    {
        OrgName = orgName;
        OrgEmail = orgEmail;
        OrgAddress = orgAddress;
    }
}

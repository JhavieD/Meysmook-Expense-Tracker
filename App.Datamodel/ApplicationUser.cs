using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Datamodel
{
    public class ApplicationUser : IdentityUser
    {
        public string LastName { get; set; }
        public string Firstname { get; set; }
    }
}

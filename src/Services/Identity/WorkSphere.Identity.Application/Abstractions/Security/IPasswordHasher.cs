using System;
using System.Collections.Generic;
using System.Text;

namespace WorkSphere.Identity.Application.Abstractions.Security
{
    public interface IPasswordHasher
    {
        // Why a separate interface?
        // Application defines what it needs.
        //Infrastructure decides how password hashing and verification are implemented.
        //The handler doesn't need to know which hashing library is used.
        string HashPassword(string password);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="password"></param>
        /// <param name="passwordHash"></param>
        /// <returns></returns>

        bool VerifyPassword(string password, string passwordHash);
    }
}

using Microsoft.EntityFrameworkCore.Query;
using Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BLL.Security;

public static class TokenHasher
{

    public static OperationResult<string> HashToken(string token)
    {
        if(string.IsNullOrWhiteSpace(token))
        {
            return OperationResult<string>.Failed("توکن نباید خالی باشد");
        }
        byte[] tokenbytes = Encoding.UTF8.GetBytes(token);
        byte[] hashBytes = SHA256.HashData(tokenbytes);

        string hash = Convert.ToHexString(hashBytes);

        return OperationResult<string>.Ok(hash);
    }

    public static bool VerifyToken(string token,string storedHash)
    {
        if(string.IsNullOrWhiteSpace(token)
            ||
            string.IsNullOrWhiteSpace(storedHash))
        {
            return false;
        }

        byte[] tokenBytes= Encoding.UTF8.GetBytes(token);
        byte[] tokenhash=SHA256.HashData(tokenBytes);

        byte[] etoken;
        try
        {
            etoken = Convert.FromHexString(storedHash);
        }
        catch (FormatException)
        {
            return false;
        }
        if (etoken.Length != 32)
        {
            return false;
        }
         return CryptographicOperations.FixedTimeEquals(tokenhash, etoken);
    }

}

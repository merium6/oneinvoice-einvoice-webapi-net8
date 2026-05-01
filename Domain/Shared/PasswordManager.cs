using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Shared;
public class PasswordManager
{
    public class PasswordResult
    {
        public string HashedPassword { get; set; }
        public byte[] Salt { get; set; }
        public string CipherHeader { get; set; }
    }
    // Method to create a hashed password using PBKDF2
    public static PasswordResult CreatePasswordHash(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Username and password cannot be null or empty.");
        }

        try
        {
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Concatenate username and password to use as the input for hashing
            string combinedInput = username + password;

            int iterationCount = 300000; // Example iteration count
            int numBytesRequested = 256 / 8; // Example byte request size

            var hashedPassword = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: combinedInput, // Use combined username and password
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: iterationCount,
                numBytesRequested: numBytesRequested));

            // Construct the CipherHeader
            var cipherHeader = $"PRF:{KeyDerivationPrf.HMACSHA256};Iterations:{iterationCount};SaltSize:{salt.Length * 8};KeySize:{numBytesRequested * 8}";

            return new PasswordResult
            {
                HashedPassword = hashedPassword,
                CipherHeader = cipherHeader,
                Salt = salt
            };
        }
        catch (Exception ex)
        {
            // Log the exception (logging mechanism not shown here)
            throw new InvalidOperationException("An error occurred while creating the password hash.", ex);
        }
    }


    // Method to validate a password against a stored hash
    public static bool ValidatePassword(string username, string enteredPassword, byte[] salt, string storedHash)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(enteredPassword) || salt == null || salt.Length == 0 || string.IsNullOrEmpty(storedHash))
        {
            throw new ArgumentException("Invalid argument provided for password validation.");
        }
        try
        {
            // Concatenate username and password for the validation process
            string combinedInput = username + enteredPassword;

            // Generate the hash of the combined username and entered password with the same salt
            string enteredHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: combinedInput,
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 300000,
            numBytesRequested: 256 / 8));

            // Compare the hashes
            return storedHash == enteredHash;
        }
        catch (Exception ex)
        {
            // Log the exception (logging mechanism not shown here)
            throw new InvalidOperationException("An error occurred while validating the password.", ex);
        }
    }


    // Updated method to change a user's password
    public static PasswordResult ChangePassword(string username, string currentPassword, string newPassword, byte[] currentSalt, string storedHash)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(currentPassword) || currentSalt == null || currentSalt.Length == 0 || string.IsNullOrEmpty(storedHash))
        {
            throw new ArgumentException("Invalid argument provided for Change password.");
        }
        // Validate the current password
        if (!ValidatePassword(username, currentPassword, currentSalt, storedHash))
        {
            throw new Exception("Current password is invalid.");
        }

        try
        {
            // Generate a new password hash
            return CreatePasswordHash(username, newPassword);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to change password.", ex);
        }
    }

    // ResetPassword and ForgotPassword methods should be updated to integrate with your system's user verification and notification mechanisms.


    // Updated method for resetting a password
    public static PasswordResult ResetPassword(string username)
    {
        try
        {
            // Generate a new, random password
            var newPassword = Guid.NewGuid().ToString();

            return CreatePasswordHash(username, newPassword);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to reset password.", ex);
        }
    }

    // Updated method for handling a forgotten password
    public static PasswordResult ForgotPassword(string username)
    {
        try
        {
            // In a real implementation, you would verify the user's identity and generate a temporary password or reset link
            var tempPassword = Guid.NewGuid().ToString();

            return CreatePasswordHash(username, tempPassword);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to process forgotten password.", ex);
        }
    }
}
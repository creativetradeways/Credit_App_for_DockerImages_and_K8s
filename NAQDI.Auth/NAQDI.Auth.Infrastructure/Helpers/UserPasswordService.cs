using Credit.Shared.Helpers;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Helpers
{
    public class UserPasswordService : IUserPasswordService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuthAppSettingsConfiguration _settings;

        private static readonly char[] UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        private static readonly char[] LowercaseChars = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
        private static readonly char[] NumberChars = "0123456789".ToCharArray();
        private static readonly char[] SpecialChars = "!@#$%^&*-_=+<.>?".ToCharArray();

        public UserPasswordService(IUnitOfWork unitOfWork, AuthAppSettingsConfiguration settings)
        {
            _unitOfWork = unitOfWork;
            _settings = settings;
        }
        public async Task AddUserPassword(string newPassword, string userId, CancellationToken token)
        {
            var encryptedPassword = AESEncryption.Encrypt(newPassword, _settings.Settings.SecurityManager);
            await _unitOfWork.UserPassword.AddAsync(new Core.Entities.User.UserPassword()
            {
                CreatedDate = DateTime.Now,
                Password = encryptedPassword,
                UserId = userId
            }, token);
            await _unitOfWork.CompleteAsync(token);
        }

        public async Task<bool> CheckIsOldPassword(string newPassword, string userId, CancellationToken token)
        {
            var passTries = _settings.Settings.OldPassword;
            List<string> oldPasswordsLst = await _unitOfWork.UserPassword.GetOldPAssword(userId, passTries, token);

            var newEncryptedPassword = AESEncryption.Encrypt(newPassword, _settings.Settings.SecurityManager);

            var matchedPassword = oldPasswordsLst.Where(p => p == newEncryptedPassword);
            foreach (var item in oldPasswordsLst)
            {
                if (AESEncryption.Decrypt(item, _settings.Settings.SecurityManager) == newPassword)
                {
                    return true;

                }
            }
            if (matchedPassword.Any())
            {
                return true;
            }
            await AddUserPassword(newPassword, userId, token);
            return false;

        }

        public string GeneratePassword()
        {
            int minLength = 8;
            int maxLength = 12;
            if (minLength < 8 || maxLength > 12)
            {
                throw new ArgumentOutOfRangeException("Password length must be between 8 and 12 characters.");
            }

            int passwordLength = new Random().Next(minLength, maxLength + 1);  // Random length between minLength and maxLength

            using (var rng = RandomNumberGenerator.Create())  // Use RandomNumberGenerator for secure random values
            {
                var passwordChars = new char[passwordLength];

                // Ensure at least one character from each category
                passwordChars[0] = GetRandomChar(UppercaseChars, rng);
                passwordChars[1] = GetRandomChar(LowercaseChars, rng);
                passwordChars[2] = GetRandomChar(NumberChars, rng);
                passwordChars[3] = GetRandomChar(SpecialChars, rng);

                // Fill the remaining password length with random characters from all categories
                for (int i = 4; i < passwordLength; i++)
                {
                    passwordChars[i] = GetRandomChar(UppercaseChars.Concat(LowercaseChars).Concat(NumberChars).Concat(SpecialChars).ToArray(), rng);
                }

                // Shuffle the password to mix up the characters
                passwordChars = passwordChars.OrderBy(c => GetRandomByte(rng)).ToArray();

                return new string(passwordChars);
            }
        }

        private char GetRandomChar(char[] characterSet, RandomNumberGenerator rng)
        {
            byte[] randomByte = new byte[1];
            rng.GetBytes(randomByte);
            int randomIndex = randomByte[0] % characterSet.Length;
            return characterSet[randomIndex];
        }

        private byte GetRandomByte(RandomNumberGenerator rng)
        {
            byte[] randomByte = new byte[1];
            rng.GetBytes(randomByte);
            return randomByte[0];
        }
    }
}

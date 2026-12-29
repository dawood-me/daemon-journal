// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using System.Security.Cryptography;
namespace DaemonJournal.Services;
public sealed class PinSecurityService
{
private const int SaltSize = 16;
private const int HashSize = 32;
private const int Iterations = 210_000;
public sealed record PinCredential(
string Salt,
string Hash,
int Iterations);
public PinCredential CreatePin(string pin)
{
ValidatePin(pin);
byte[] salt = RandomNumberGenerator.GetBytes
byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
pin,
salt,
Iterations,
HashAlgorithmName.SHA256,
HashSize);
return new PinCredential(
Convert.ToBase64String(salt),
Convert.ToBase64String(hash),
Iterations);
}
public bool VerifyPin(string pin, PinCredential
{
if (string.IsNullOrWhiteSpace(pin) ||
credential is null ||
credential.Iterations < 100_000)
return false;
try
{
byte[] salt =
Convert.FromBase64String(credential.Salt);
byte[] expectedHash =
Convert.FromBase64String(credential.Hash);
byte[] actualHash = Rfc2898DeriveBytes.P
pin,
salt,
credential.Iterations,
HashAlgorithmName.SHA256,

expectedHash.Length);
return CryptographicOperations.FixedTime
actualHash,
expectedHash);
}
catch (FormatException)
{
return false;
}
}
private static void ValidatePin(string pin)
{
if (string.IsNullOrWhiteSpace(pin) ||
pin.Length < 4 ||
pin.Length > 12 ||
pin.Any(c => !char.IsDigit(c)))
{
throw new ArgumentException(
"PIN must contain 4–12 digits.");
}
}
}

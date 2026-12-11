using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Sim.Framework.Domain.Security;

/// <summary>
/// Manages JWT signing keys with kid-based lookup for key rotation.
/// Configured via <c>JwtSettings:SigningKeys:Keys</c>; the key marked
/// <c>IsActive=true</c> signs new tokens, all keys validate existing ones.
/// Each key may be HMAC-SHA256 (Secret) or SM2 (Algorithm=SM2WITHSM3, PublicKey/PrivateKey).
/// </summary>
public class JwtSigningKeyStore
{
    private readonly Dictionary<string, SecurityKey> _keys = new();
    private readonly JwtSigningKeyDescriptor? _activeDescriptor;

    public JwtSigningKeyStore(IConfiguration configuration)
    {
        var keyDescriptors = configuration
            .GetSection("JwtSettings:SigningKeys:Keys")
            .Get<List<JwtSigningKeyDescriptor>>() ?? [];

        foreach (var kd in keyDescriptors.Where(IsValidDescriptor))
        {
            _keys[kd.Kid] = CreateSecurityKey(kd);

            if (kd.IsActive)
            {
                if (_activeDescriptor != null)
                {
                    throw new InvalidOperationException(
                        $"Multiple active JWT signing keys detected: '{_activeDescriptor.Kid}' and '{kd.Kid}'. " +
                        "Only one key may be marked IsActive=true.");
                }

                _activeDescriptor = kd;
            }
        }

        if (keyDescriptors.Count > 0 && _keys.Count == 0)
        {
            throw new InvalidOperationException(
                "JwtSettings:SigningKeys is configured but contains no valid keys " +
                "(HMAC keys need a Secret of at least 32 bytes; SM2 keys need a PublicKey).");
        }

        if (keyDescriptors.Count > 0 && _activeDescriptor == null)
        {
            throw new InvalidOperationException(
                "JwtSettings:SigningKeys is configured but no key is marked IsActive=true.");
        }
    }

    /// <summary>
    /// Whether signing keys are configured (kid is written to token headers).
    /// </summary>
    public bool IsMultiKeyMode => _activeDescriptor != null;

    /// <summary>
    /// The active signing key; null when no keys are configured.
    /// </summary>
    public SecurityKey? GetActiveKey() =>
        (_activeDescriptor != null && _keys.TryGetValue(_activeDescriptor.Kid, out var activeKey))
            ? activeKey
            : null;

    /// <summary>
    /// The algorithm used to sign new tokens. SM2 keys require Algorithm=SM2WITHSM3;
    /// HMAC keys use HMAC-SHA256.
    /// </summary>
    public string GetActiveAlgorithm()
    {
        if (_activeDescriptor != null && !string.IsNullOrWhiteSpace(_activeDescriptor.Algorithm))
        {
            return _activeDescriptor.Algorithm;
        }

        return SecurityAlgorithms.HmacSha256;
    }

    /// <summary>
    /// The kid of the active key, or null when no keys are configured.
    /// </summary>
    public string? GetActiveKid() => _activeDescriptor?.Kid;

    /// <summary>
    /// Resolves signing keys for token validation. Looks up by kid first,
    /// then falls back to all known keys (unknown kid).
    /// </summary>
    public IEnumerable<SecurityKey> ResolveSigningKeys(string? kid)
    {
        if (!string.IsNullOrEmpty(kid) && _keys.TryGetValue(kid, out var matchedKey))
        {
            yield return matchedKey;
        }

        if (string.IsNullOrEmpty(kid) || !_keys.ContainsKey(kid))
        {
            foreach (var key in _keys.Values)
            {
                yield return key;
            }
        }
    }

    private static bool IsValidDescriptor(JwtSigningKeyDescriptor kd)
    {
        if (string.IsNullOrWhiteSpace(kd.Kid))
        {
            return false;
        }

        if (string.Equals(kd.Algorithm, GmCryptoAlgorithms.Sm2WithSm3, StringComparison.OrdinalIgnoreCase))
        {
            return !string.IsNullOrWhiteSpace(kd.PublicKey);
        }

        return !string.IsNullOrWhiteSpace(kd.Secret)
               && Encoding.UTF8.GetByteCount(kd.Secret) >= 32;
    }

    private static SecurityKey CreateSecurityKey(JwtSigningKeyDescriptor kd)
    {
        if (string.Equals(kd.Algorithm, GmCryptoAlgorithms.Sm2WithSm3, StringComparison.OrdinalIgnoreCase))
        {
            return new Sm2SecurityKey(kd.PublicKey, kd.PrivateKey, kd.Kid);
        }

        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(kd.Secret));
    }
}

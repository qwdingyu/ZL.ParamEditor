using System;
using System.Net;

namespace ZL.ParamEditor.Utilities
{
    public static class IpAddressValidator
    {
        public static bool Validate(string text, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                return true; // empty allowed
            }

            text = text.Trim();

            if (IPAddress.TryParse(text, out var addr))
                return true;

            var parts = text.Split('/');
            if (parts.Length == 2)
            {
                if (!IPAddress.TryParse(parts[0], out var baseAddr))
                {
                    error = "基础地址无效";
                    return false;
                }
                if (!int.TryParse(parts[1], out var mask))
                {
                    error = "掩码无效";
                    return false;
                }
                if (baseAddr.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    if (mask < 0 || mask > 32)
                    {
                        error = "IPv4 掩码应在 0-32 之间";
                        return false;
                    }
                    return true;
                }
                if (baseAddr.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                {
                    if (mask < 0 || mask > 128)
                    {
                        error = "IPv6 掩码应在 0-128 之间";
                        return false;
                    }
                    return true;
                }
                error = "未知地址族";
                return false;
            }

            error = "无效的 IP / CIDR 格式";
            return false;
        }
    }
}

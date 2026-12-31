using System.Collections.Generic;
using System.Runtime.InteropServices;

public class Fancy
{
    private const long Mod = 1_000_000_007;
    private readonly List<int> _values = new List<int>(1024);
    private long _mul = 1;
    private long _add = 0;

    public Fancy()
    {
    }

    public void Append(int val)
    {
        long inv = ModPow(_mul, Mod - 2);
        long normalized = ((val - _add) % Mod + Mod) % Mod;
        _values.Add((int)((normalized * inv) % Mod));
    }

    public void AddAll(int inc)
    {
        _add = (_add + inc) % Mod;
    }

    public void MultAll(int m)
    {
        _mul = (_mul * m) % Mod;
        _add = (_add * m) % Mod;
    }

    public int GetIndex(int idx)
    {
        ReadOnlySpan<int> span = CollectionsMarshal.AsSpan(_values);
        if ((uint)idx >= (uint)span.Length)
        {
            return -1;
        }
        return (int)((_mul * span[idx] + _add) % Mod);
    }

    private static long ModPow(long baseVal, long exp)
    {
        long result = 1;
        baseVal %= Mod;
        while (exp > 0)
        {
            if ((exp & 1) != 0)
            {
                result = (result * baseVal) % Mod;
            }
            baseVal = (baseVal * baseVal) % Mod;
            exp >>= 1;
        }
        return result;
    }
}
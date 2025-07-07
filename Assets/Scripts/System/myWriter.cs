using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

public class MyWriter : IDisposable
{
    private sbyte[] _buffer;
    private int _posWrite;
    private int _length;
    private bool _disposed;

    public MyWriter(short command)
    {
        _length = 2048;
        _buffer = new sbyte[_length];
        _posWrite = 0;
    }

    public void WriteSByte(sbyte value)
    {
        EnsureCapacity(1);
        _buffer[_posWrite++] = value;
    }

    public void WriteByte(sbyte value) => WriteSByte(value);
    public void WriteByte(int value) => WriteSByte((sbyte)value);

    public void WriteFloat(float value)
    {
        EnsureCapacity(4);
        byte[] bytes = BitConverter.GetBytes(value);
        foreach (var b in bytes)
        {
            WriteSByte((sbyte)b);
        }
    }

    public void WriteChar(char value)
    {
        WriteSByte(0);
        WriteSByte((sbyte)value);
    }

    public void WriteUnsignedByte(byte value) => WriteSByte((sbyte)value);

    public void WriteUnsignedByte(sbyte[] value)
    {
        EnsureCapacity(value.Length);
        Array.Copy(value, 0, _buffer, _posWrite, value.Length);
        _posWrite += value.Length;
    }

    public void WriteShort(short value)
    {
        EnsureCapacity(2);
        WriteSByte((sbyte)(value >> 8));
        WriteSByte((sbyte)value);
    }

    public void WriteInt(int value)
    {
        EnsureCapacity(4);
        for (int i = 3; i >= 0; i--)
        {
            WriteSByte((sbyte)(value >> (i * 8)));
        }
    }

    public void WriteLong(long value)
    {
        EnsureCapacity(8);
        for (int i = 7; i >= 0; i--)
        {
            WriteSByte((sbyte)(value >> (i * 8)));
        }
    }

    public void WriteBool(bool value) => WriteSByte((sbyte)(value ? 1 : 0));

    public void WriteString(string value)
    {
        byte[] utf8Bytes = Encoding.UTF8.GetBytes(value);
        WriteShort((short)utf8Bytes.Length);
        EnsureCapacity(utf8Bytes.Length);
        foreach (byte b in utf8Bytes)
        {
            WriteSByte((sbyte)b);
        }
    }

    public void WriteUTF(string value) => WriteString(value);

    public void Write(sbyte value) => WriteSByte(value);

    public void Write(sbyte[] value)
    {
        EnsureCapacity(value.Length);
        Array.Copy(value, 0, _buffer, _posWrite, value.Length);
        _posWrite += value.Length;
    }

    public void Write(List<sbyte> value) => Write(value.ToArray());

    public void Write(byte[] value) => Write(ConvertArrayByteToSByte(value));

    public sbyte[]? GetData()
    {
        if (_posWrite <= 0) return null;
        sbyte[] result = new sbyte[_posWrite];
        Array.Copy(_buffer, result, _posWrite);
        return result;
    }

    public int[]? GetIntData()
    {
        if (_posWrite <= 0) return null;
        int[] result = new int[_posWrite];
        for (int i = 0; i < _posWrite; i++)
        {
            result[i] = _buffer[i];
        }
        return result;
    }

    private void EnsureCapacity(int additional)
    {
        if (_posWrite + additional >= _length)
        {
            _length += 1024 + additional;
            Array.Resize(ref _buffer, _length);
        }
    }

    public static sbyte[] ConvertArrayByteToSByte(byte[] input)
    {
        if (input == null) return Array.Empty<sbyte>();
        sbyte[] output = new sbyte[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            output[i] = (sbyte)input[i];
        }
        return output;
    }

    public void Close() => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _buffer = null;
        _length = 0;
        _posWrite = 0;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    ~MyWriter()
    {
        Dispose();
    }
}

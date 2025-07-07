using System;
using System.Text;
using System.IO;

public class MyReader : IDisposable
{
    private sbyte[] _buffer;
    private int _posRead;
    private int _posMark;
    private bool _disposed;

    public MyReader(sbyte[] data)
    {
        _buffer = data ?? throw new ArgumentNullException(nameof(data));
    }

    public sbyte ReadSByte()
    {
        if (_posRead >= _buffer.Length) throw new EndOfStreamException("Lỗi đọc sbyte: EOF");
        return _buffer[_posRead++];
    }

    public sbyte ReadByte() => ReadSByte();
    public sbyte Readsbyte() => ReadSByte();

    public void Mark(int readlimit) => _posMark = _posRead;
    public void Reset() => _posRead = _posMark;

    public byte ReadUnsignedByte() => ConvertSbyteToByte(ReadSByte());

    public short ReadShort()
    {
        if (_posRead + 1 >= _buffer.Length) throw new EndOfStreamException("Không đủ dữ liệu để đọc short.");
        return (short)((_buffer[_posRead++] << 8) | (_buffer[_posRead++] & 0xFF));
    }

    public ushort ReadUnsignedShort()
    {
        if (_posRead + 1 >= _buffer.Length) throw new EndOfStreamException("Không đủ dữ liệu để đọc ushort.");
        return (ushort)((_buffer[_posRead++] << 8) | (_buffer[_posRead++] & 0xFF));
    }

    public int ReadInt()
    {
        if (_posRead + 3 >= _buffer.Length) throw new EndOfStreamException("Không đủ dữ liệu để đọc int.");
        return (_buffer[_posRead++] << 24) | ((_buffer[_posRead++] & 0xFF) << 16) |
               ((_buffer[_posRead++] & 0xFF) << 8) | (_buffer[_posRead++] & 0xFF);
    }

    public long ReadLong()
    {
        if (_posRead + 7 >= _buffer.Length) throw new EndOfStreamException("Không đủ dữ liệu để đọc long.");
        long num = 0;
        for (int i = 0; i < 8; i++) num = (num << 8) | (_buffer[_posRead++] & 0xFF);
        return num;
    }

    public bool ReadBool() => ReadSByte() > 0;
    public bool Readbool() => ReadBool();

    public string Readstring()
    {
        short length = ReadShort();
        if (_posRead + length > _buffer.Length) throw new EndOfStreamException("Không đủ dữ liệu để đọc chuỗi.");
        byte[] array = new byte[length];
        for (int i = 0; i < length; i++) array[i] = ConvertSbyteToByte(ReadSByte());
        return Encoding.UTF8.GetString(array);
    }

    public string ReadstringUTF() => Readstring();
    public string ReadUTF() => ReadstringUTF();

    public int Read()
    {
        return _posRead < _buffer.Length ? ReadSByte() : -1;
    }

    public float ReadFloat()
    {
        if (_posRead + 3 >= _buffer.Length) throw new EndOfStreamException("Không đủ dữ liệu để đọc float.");
        byte[] bytes = new byte[4];
        for (int i = 0; i < 4; i++) bytes[i] = ConvertSbyteToByte(ReadSByte());
        return BitConverter.ToSingle(bytes, 0);
    }

    public int Read(ref sbyte[] data)
    {
        if (data == null || _posRead >= _buffer.Length) return 0;
        int count = Math.Min(data.Length, _buffer.Length - _posRead);
        for (int i = 0; i < count; i++) data[i] = ReadSByte();
        return count;
    }

    public void ReadFully(sbyte[] data)
    {
        if (data == null || _posRead + data.Length > _buffer.Length) return;
        for (int i = 0; i < data.Length; i++) data[i] = ReadSByte();
    }

    public sbyte[] ReadUnsignedByte(int length)
    {
        if (_posRead + length > _buffer.Length) throw new EndOfStreamException("Không đủ dữ liệu để đọc mảng sbyte.");
        sbyte[] result = new sbyte[length];
        for (int i = 0; i < length; i++) result[i] = ReadSByte();
        return result;
    }

    public int Available() => _buffer.Length - _posRead;

    private static byte ConvertSbyteToByte(sbyte value) => (byte)(value >= 0 ? value : value + 256);

    public static byte[] ConvertSbyteToByte(sbyte[] values)
    {
        if (values == null) return Array.Empty<byte>();
        byte[] result = new byte[values.Length];
        for (int i = 0; i < values.Length; i++) result[i] = ConvertSbyteToByte(values[i]);
        return result;
    }

    public void Read(ref sbyte[] data, int offset, int length)
    {
        if (data == null || offset < 0 || length <= 0 || offset + length > data.Length) return;
        for (int i = 0; i < length; i++) data[offset + i] = ReadSByte();
    }

    public void Close()
    {
        Dispose();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _buffer = null;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    ~MyReader()
    {
        Dispose();
    }
}

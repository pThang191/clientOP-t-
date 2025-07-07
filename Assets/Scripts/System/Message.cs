public class Message
{
    public short Command { get; private set; }
    private MyReader _reader;
    private MyWriter _writer;
    public Message(short command, sbyte[] data)
    {
        Command = command;
        _reader = new MyReader(data);
    }
    public Message(short command)
    {
        Command = (short)command;
        _writer = new MyWriter(Command);
    }
    public void writeByte(byte value) => _writer.WriteByte(value);
    public void writeSByte(sbyte value) => _writer.WriteSByte(value);
    public void writeInt(int value) => _writer.WriteInt(value);
    public void writeShort(short value) => _writer.WriteShort(value);
    public void WriteFloat(float value) => _writer.WriteFloat(value);
    public void writeLong(long value) => _writer.WriteLong(value);
    public void writeBool(bool value) => _writer.WriteBool(value);
    public void writeUTF(string value) => _writer.WriteUTF(value);

    public byte readByte() => (byte)_reader.ReadByte();
    public sbyte readSByte() => _reader.ReadSByte();
    public int readInt() => _reader.ReadInt();
    public short readShort() => _reader.ReadShort();
    public float readFloat() => _reader.ReadFloat();
    public long readLong() => _reader.ReadLong();
    public bool readBool() => _reader.ReadBool();
    public string readUTF() => _reader.ReadUTF();
    public sbyte[] GetData()
    {
        return _writer.GetData();
    }
    public void cleanup()
    {
        //_writer.Close();
    }
}

using System.IO;
using System.Text;

namespace _Content.Scripts.Gameplay.Save
{
    public sealed class BinarySaveSerializer : ISaveSerializer
    {
        private const int Magic = 0x484D5356;
        private const int FormatVersion = 1;

        public byte[] Serialize(GameSaveData data)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream, Encoding.UTF8, true);

            writer.Write(Magic);
            writer.Write(FormatVersion);
            writer.Write(data.Version);
            writer.Write(data.SavedAtUnixSeconds);
            writer.Write(data.SceneId ?? string.Empty);
            writer.Flush();

            return stream.ToArray();
        }

        public GameSaveData Deserialize(byte[] bytes)
        {
            using var stream = new MemoryStream(bytes, false);
            using var reader = new BinaryReader(stream, Encoding.UTF8, true);

            if (reader.ReadInt32() != Magic)
                throw new InvalidDataException("Неизвестный формат сейва");

            if (reader.ReadInt32() != FormatVersion)
                throw new InvalidDataException("Неподдерживаемая версия сейва");

            return new GameSaveData
            {
                Version = reader.ReadInt32(),
                SavedAtUnixSeconds = reader.ReadInt64(),
                SceneId = reader.ReadString()
            };
        }
    }
}
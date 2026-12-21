using System;
using System.IO;
using Core.Utils;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Save
{
    public sealed class SaveService : ISaveService
    {
        private const string FileName = "save.bytes";

        private readonly ISaveSerializer _serializer;
        private readonly string _path;

        public SaveService(ISaveSerializer serializer)
        {
            _serializer = serializer;
            _path = Path.Combine(Application.persistentDataPath, FileName);
        }

        public bool Exists => File.Exists(_path);

        public void Save(GameSaveData data)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path));

                var temp = _path + ".tmp";
                File.WriteAllBytes(temp, _serializer.Serialize(data));

                if (File.Exists(_path))
                    File.Delete(_path);

                File.Move(temp, _path);
            }
            catch (Exception e)
            {
                CoreLog.Warning($"Save: запись не удалась — {e.Message}");
            }
        }

        public GameSaveData Load()
        {
            if (!Exists)
                return null;

            try
            {
                return _serializer.Deserialize(File.ReadAllBytes(_path));
            }
            catch (Exception e)
            {
                CoreLog.Warning($"Save: чтение не удалось — {e.Message}");
                Delete();
                return null;
            }
        }

        public void Delete()
        {
            try
            {
                if (File.Exists(_path))
                    File.Delete(_path);
            }
            catch (Exception e)
            {
                CoreLog.Warning($"Save: удаление не удалось — {e.Message}");
            }
        }
    }
}
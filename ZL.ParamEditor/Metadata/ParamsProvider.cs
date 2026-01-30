using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace ZL.ParamEditor.Metadata
{

    public interface IParameterDescriptorProvider
    {
        CommandMetadata GetMetadata(string command);
        // P0 FIX: 增加一个属性来暴露加载错误
        IReadOnlyList<string> LoadErrors { get; }
    }

    public class FileBasedParameterDescriptorProvider : IParameterDescriptorProvider
    {
        private readonly string _metadataDirectory;
        private readonly Dictionary<string, CommandMetadata> _cache = new();
        // P0 FIX: 用于存储加载过程中遇到的所有错误
        public List<string> LoadErrors { get; private set; } = new List<string>();
        IReadOnlyList<string> IParameterDescriptorProvider.LoadErrors => LoadErrors;

        public FileBasedParameterDescriptorProvider(string metadataDirectory = @"Cfg\CommandMetadata")
        {
            _metadataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, metadataDirectory);
            if (!Directory.Exists(_metadataDirectory))
            {
                try
                {
                    Directory.CreateDirectory(_metadataDirectory);
                    LoadErrors.Add($"Info: Metadata directory not found, created at: {_metadataDirectory}");
                }
                catch (Exception ex)
                {
                    LoadErrors.Add($"Fatal: Could not create metadata directory '{_metadataDirectory}'. Error: {ex.Message}");
                }
            }
            LoadAllMetadata();
        }
        private void LoadAllMetadata()
        {
            _cache.Clear();
            if (!Directory.Exists(_metadataDirectory)) return;

            var files = Directory.GetFiles(_metadataDirectory, "*.json");
            foreach (var file in files)
            {
                try
                {
                    var jsonContent = File.ReadAllText(file);

                    // 反序列化为新的、更丰富的 CommandMetadata 对象
                    var metadata = JsonConvert.DeserializeObject<CommandMetadata>(jsonContent);

                    if (metadata != null && !string.IsNullOrEmpty(metadata.Command))
                    {
                        _cache[metadata.Command] = metadata;
                    }
                    else if (metadata != null)
                    {
                        var commandFromFile = Path.GetFileNameWithoutExtension(file);
                        metadata.Command = commandFromFile; // 回填Command
                        _cache[commandFromFile] = metadata;
                        LoadErrors.Add($"Warning in '{Path.GetFileName(file)}': 'command' field is missing. Used filename '{commandFromFile}' as command key.");
                    }
                }
                catch (JsonException jsonEx)
                {
                    LoadErrors.Add($"Error parsing JSON from '{Path.GetFileName(file)}': {jsonEx.Message}");
                }
                catch (Exception ex)
                {
                    LoadErrors.Add($"Error loading metadata from '{Path.GetFileName(file)}': {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 根据命令名称获取其完整的UI元数据。
        /// </summary>
        /// <param name="command">命令名称</param>
        /// <returns>
        /// 一个 CommandMetadata 对象。
        /// 如果找不到对应的命令，会返回一个安全的空 CommandMetadata 对象，
        /// 其内部的列表（Descriptors, ExposedProperties）也都是空的，
        /// 从而防止调用方出现 NullReferenceException。
        /// </returns>
        public CommandMetadata GetMetadata(string command)
        {
            if (string.IsNullOrEmpty(command)) return new CommandMetadata();

            if (_cache.TryGetValue(command, out var metadata)) return metadata;

            // 即使找不到，也返回安全的空对象
            return new CommandMetadata { Command = command };
        }
    }
}

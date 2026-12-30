using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Classes;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Results;

namespace WillBoard.Infrastructure.Services.Instance
{
    public class InstanceFFtoolService : IFFtoolService
    {
        private static readonly TimeSpan InformationTimeout = TimeSpan.FromSeconds(10);
        private static readonly TimeSpan PreviewTimeout = TimeSpan.FromSeconds(30);

        private readonly ILogger _logger;
        private readonly IHostEnvironment _hostEnvironment;

        public InstanceFFtoolService(ILogger<InstanceFFtoolService> logger, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<Result<FFinformation, string>> GetInformationAsync(string sourcePath, string mimeType)
        {
            var formatWhitelist = GetFormatWhitelist(mimeType);
            if (formatWhitelist is null)
            {
                return Result<FFinformation, string>.ErrorResult($"MIME type \"{mimeType}\" is not supported.");
            }

            var codecWhitelist = GetCodecWhitelist(formatWhitelist);
            if (codecWhitelist is null)
            {
                return Result<FFinformation, string>.ErrorResult($"Format \"{formatWhitelist}\" is not supported.");
            }

            var inputArgumentList = GetInputArgumentList(sourcePath, formatWhitelist, codecWhitelist);
            var outputArgumentList = new List<string>() { "-show_entries", "format=format_name,duration:stream=index,codec_name,codec_type,width,height:stream_side_data=rotation", "-print_format", "json" };

            var argumentList = new List<string>() { "-hide_banner", "-loglevel", "error" };
            argumentList.AddRange(inputArgumentList);
            argumentList.AddRange(outputArgumentList);

            var ffprobePath = GetFFprobePath();
            var result = await ExecuteAsync(ffprobePath, argumentList, InformationTimeout);
            if (result.Success == false)
            {
                return Result<FFinformation, string>.ErrorResult(result.Error);
            }

            var ffinformation = ParseInformation(result.Value);

            return ffinformation;
        }

        public async Task<Status<string>> CreateVideoPreviewAsync(string sourcePath, string mimeType, string previewPath, int width, int height)
        {
            var outputArgumentList = new List<string>() { "-map", "0:v:0", "-frames:v", "1", "-filter:v", $"scale={width}:{height}" };

            return await CreatePreviewAsync(sourcePath, mimeType, previewPath, outputArgumentList);
        }

        public async Task<Status<string>> CreateAudioPreviewAsync(string sourcePath, string mimeType, string previewPath, int width, int height)
        {
            var outputArgumentList = new List<string>() { "-filter_complex", $"aformat=sample_rates=4000:channel_layouts=mono,asetnsamples=n=65536:p=0,atrim=end_sample=14400000,showwavespic=s={width}x{height}:colors=000000", "-frames:v", "1" };

            return await CreatePreviewAsync(sourcePath, mimeType, previewPath, outputArgumentList);
        }

        private async Task<Status<string>> CreatePreviewAsync(string sourcePath, string mimeType, string previewPath, List<string> outputArgumentList)
        {
            var formatWhitelist = GetFormatWhitelist(mimeType);
            if (formatWhitelist is null)
            {
                return Status<string>.ErrorStatus($"MIME type \"{mimeType}\" is not supported.");
            }

            var codecWhitelist = GetCodecWhitelist(formatWhitelist);
            if (codecWhitelist is null)
            {
                return Status<string>.ErrorStatus($"Format whitelist \"{formatWhitelist}\" is not supported.");
            }

            var inputArgumentList = GetInputArgumentList(sourcePath, formatWhitelist, codecWhitelist);
            var outputFileArgumentList = new List<string>() { "-f", "image2", "-c:v", "png", "-threads", "1", "-update", "1", previewPath };

            var argumentList = new List<string>() { "-nostdin", "-hide_banner", "-loglevel", "error", "-filter_threads", "1" };
            argumentList.AddRange(inputArgumentList);
            argumentList.AddRange(outputArgumentList);
            argumentList.AddRange(outputFileArgumentList);

            var ffmpegPath = GetFFmpegPath();
            var result = await ExecuteAsync(ffmpegPath, argumentList, PreviewTimeout);
            if (result.Success == false)
            {
                return Status<string>.ErrorStatus(result.Error);
            }

            if (File.Exists(previewPath) == false)
            {
                return Status<string>.ErrorStatus("Preview was not created.");
            }

            return Status<string>.SuccessStatus();
        }

        private static List<string> GetInputArgumentList(string sourcePath, string formatWhitelist, string codecWhitelist)
        {
            return new List<string>() { "-max_alloc", "1073741824", "-threads", "1", "-protocol_whitelist", "file", "-format_whitelist", formatWhitelist, "-codec_whitelist", codecWhitelist, "-i", sourcePath };
        }

        private static string GetFormatWhitelist(string mimeType)
        {
            return mimeType switch
            {
                "video/webm" => "matroska",
                "audio/webm" => "matroska",
                "video/mp4" => "mov",
                "audio/mpeg" => "mp3",
                "audio/flac" => "flac",
                _ => null
            };
        }

        private static string GetCodecWhitelist(string formatWhitelist)
        {
            return formatWhitelist switch
            {
                "matroska" => "vp8,vp9,av1,libdav1d,opus,vorbis,webvtt",
                "mov" => "h264,hevc,vp9,av1,libdav1d,aac,mp3,mp3float,opus,flac,mjpeg,png,mov_text",
                "mp3" => "mp3,mp3float,mjpeg,png",
                "flac" => "flac,mjpeg,png",
                _ => null
            };
        }

        private static Result<FFinformation, string> ParseInformation(string json)
        {
            using (var document = JsonDocument.Parse(json))
            {
                if (document.RootElement.TryGetProperty("format", out JsonElement format) == false)
                {
                    return Result<FFinformation, string>.ErrorResult("Format is not available.");
                }

                if (format.TryGetProperty("duration", out JsonElement durationElement) == false ||
                    double.TryParse(durationElement.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double duration) == false ||
                    double.IsFinite(duration) == false)
                {
                    return Result<FFinformation, string>.ErrorResult("Duration is not available.");
                }

                var streamCollection = new List<FFinformationStream>();
                if (document.RootElement.TryGetProperty("streams", out JsonElement streams) == true)
                {
                    foreach (var stream in streams.EnumerateArray())
                    {
                        var ffinformationStream = ParseStream(stream);
                        streamCollection.Add(ffinformationStream);
                    }
                }

                var ffinformation = new FFinformation()
                {
                    Format = new FFinformationFormat()
                    {
                        Name = GetString(format, "format_name"),
                        Duration = duration
                    },
                    StreamCollection = streamCollection.ToArray()
                };

                return Result<FFinformation, string>.ValueResult(ffinformation);
            }
        }

        private static FFinformationStream ParseStream(JsonElement stream)
        {
            var width = GetInt32(stream, "width");
            var height = GetInt32(stream, "height");

            var isRotated = IsRotated(stream);

            var ffinformationStream = new FFinformationStream()
            {
                Index = GetInt32(stream, "index"),
                CodecName = GetString(stream, "codec_name"),
                CodecType = GetString(stream, "codec_type") switch
                {
                    "video" => FFinformationStreamCodecType.Video,
                    "audio" => FFinformationStreamCodecType.Audio,
                    "data" => FFinformationStreamCodecType.Data,
                    "subtitle" => FFinformationStreamCodecType.Subtitle,
                    "attachment" => FFinformationStreamCodecType.Attachment,
                    _ => FFinformationStreamCodecType.Unknown
                },
                Width = isRotated == true ? height : width,
                Height = isRotated == true ? width : height
            };

            return ffinformationStream;
        }

        private static bool IsRotated(JsonElement stream)
        {
            if (stream.TryGetProperty("side_data_list", out JsonElement sideDataList) == false)
            {
                return false;
            }

            foreach (var sideData in sideDataList.EnumerateArray())
            {
                if (sideData.TryGetProperty("rotation", out JsonElement rotation) == true && rotation.ValueKind == JsonValueKind.Number)
                {
                    var rotationDegrees = Math.Round(rotation.GetDouble());
                    return Math.Abs(rotationDegrees) % 180 == 90;
                }
            }

            return false;
        }

        private static int GetInt32(JsonElement element, string name)
        {
            return element.TryGetProperty(name, out JsonElement value) == true ? value.GetInt32() : 0;
        }

        private static string GetString(JsonElement element, string name)
        {
            return element.TryGetProperty(name, out JsonElement value) == true ? value.GetString() : "";
        }

        private static async Task<string> ReadTextAsync(TextReader textReader, int lengthMaximum)
        {
            var stringBuilder = new StringBuilder();
            var bufferCharArray = new char[1024];

            int readLength;
            do
            {
                readLength = await textReader.ReadAsync(bufferCharArray);
                stringBuilder.Append(bufferCharArray, 0, Math.Min(readLength, lengthMaximum - stringBuilder.Length));
            }
            while (readLength > 0);

            return stringBuilder.ToString();
        }

        private async Task<Result<string, string>> ExecuteAsync(string fileName, List<string> argumentList, TimeSpan timeout)
        {
            using (var process = new Process())
            {
                process.StartInfo.FileName = fileName;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.StandardOutputEncoding = Encoding.UTF8;
                process.StartInfo.StandardErrorEncoding = Encoding.UTF8;
                process.StartInfo.CreateNoWindow = true;

                if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux())
                {
                    process.StartInfo.KillOnParentExit = true;
                }

                foreach (var argument in argumentList)
                {
                    process.StartInfo.ArgumentList.Add(argument);
                }

                try
                {
                    process.Start();
                }
                catch (Exception exception)
                {
                    throw new Exception($"FFtool process \"{fileName}\" did not start.", exception);
                }

                var outputTask = ReadTextAsync(process.StandardOutput, 1_048_576);
                var errorTask = ReadTextAsync(process.StandardError, 4_096);

                var isTimeout = false;

                using (var cancellationTokenSource = new CancellationTokenSource(timeout))
                {
                    try
                    {
                        await process.WaitForExitAsync(cancellationTokenSource.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        isTimeout = true;
                        process.Kill(true);
                        await process.WaitForExitAsync();
                    }
                }

                var output = await outputTask;
                var error = await errorTask;

                if (isTimeout == true)
                {
                    _logger.LogWarning("FFtool process \"{FileName}\" was killed after {Timeout}.", fileName, timeout);
                    return Result<string, string>.ErrorResult("Process timed out.");
                }

                if (process.ExitCode != 0)
                {
                    return Result<string, string>.ErrorResult($"Process exited with {process.ExitCode} code. {error}");
                }

                if (output.Length == 1_048_576)
                {
                    return Result<string, string>.ErrorResult("Process output is too long.");
                }

                return Result<string, string>.ValueResult(output);
            }
        }

        private string GetFFprobePath()
        {
            var platformFileName = GetPlatformFileName();
            return $"{_hostEnvironment.ContentRootPath}/Assets/FFprobe/ffprobe-{platformFileName}";
        }

        private string GetFFmpegPath()
        {
            var platformFileName = GetPlatformFileName();
            return $"{_hostEnvironment.ContentRootPath}/Assets/FFmpeg/ffmpeg-{platformFileName}";
        }

        private static string GetPlatformFileName()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) == true)
            {
                return "win-64.exe";
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) == true)
            {
                return "linux-64";
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) == true)
            {
                return "osx-64";
            }

            throw new NotSupportedException("OS platform is not supported");
        }
    }
}

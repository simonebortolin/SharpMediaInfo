using System;
using System.Numerics;
using SharpMediaInfo.Types;

namespace SharpMediaInfo.Tracks
{
    public partial class ImageTrack
    {
        /// <summary>
        /// Count of objects available in this stream created by MediaInfo when analyzing file. This is mostly for internal use
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Count { get; init; } //Count

        /// <summary>
        /// Status of bit field when parsing. Options are: 0=IsAccepted, 1=IsFilled, 2=IsUpdated, 3=IsFinished. This is mostly for internal use
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Status { get; init; } //Status

        /// <summary>
        /// Total number of streams available for this StreamKind. Counting starts at 1
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamCount { get; init; } //StreamCount

        /// <summary>
        /// Name of stream type. Options are: Audio, General, Image, Menu, Other, Text, or Video
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamKind { get; init; } //StreamKind

        /// <summary>
        /// Name of stream type. Options are: Audio, General, Image, Menu, Other, Text, or Video
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamKindString { get; init; } //StreamKind/String

        /// <summary>
        /// Identification number for stream, assigned in order of parsing. Counting starts at 0
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamKindID { get; init; } //StreamKindID

        /// <summary>
        /// Identification number for stream when multiple, assigned in order of parsing. Counting starts at 1
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamKindPos { get; init; } //StreamKindPos

        /// <summary>
        /// Stream order in the file for type of stream. Counting starts at 0
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamOrder { get; init; } //StreamOrder

        /// <summary>
        /// Order of the first fully decodable packet parsed in the file for stream type. Counting starts at 0
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FirstPacketOrder { get; init; } //FirstPacketOrder

        /// <summary>
        /// Last **Inform** call. This is mostly for internal use
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Inform { get; init; } //Inform

        /// <summary>
        /// The identification number for this stream in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ID { get; init; } //ID

        /// <summary>
        /// The identification number for this stream in this file (String format)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string IDString { get; init; } //ID/String

        /// <summary>
        /// Identification for this stream in the original medium of the material
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceMediumID { get; init; } //OriginalSourceMedium_ID

        /// <summary>
        /// Identification for this stream in the original medium of the material (String format)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceMediumIDString { get; init; } //OriginalSourceMedium_ID/String

        /// <summary>
        /// The unique ID for this stream, should be copied with stream copy
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string UniqueID { get; init; } //UniqueID

        /// <summary>
        /// The unique ID for this stream, should be copied with stream copy
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string UniqueIDString { get; init; } //UniqueID/String

        /// <summary>
        /// The menu ID for this stream in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MenuID { get; init; } //MenuID

        /// <summary>
        /// The menu ID for this stream in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MenuIDString { get; init; } //MenuID/String

        /// <summary>
        /// Type
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Type { get; init; } //Type

        /// <summary>
        /// Type
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TypeString { get; init; } //Type/String

        /// <summary>
        /// Title of track
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Title { get; init; } //Title

        /// <summary>
        /// Format used
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Format { get; init; } //Format

        /// <summary>
        /// Format used and any additional features or settings
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatString { get; init; } //Format/String

        /// <summary>
        /// More details about the identified Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatInfo { get; init; } //Format/Info

        /// <summary>
        /// Link to a description of this format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatUrl { get; init; } //Format/Url

        /// <summary>
        /// Commercial name used by vendor for these settings or Format field if there is no difference
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatCommercial { get; init; } //Format_Commercial

        /// <summary>
        /// Commercial name used by vendor for these settings, if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatCommercialIfAny { get; init; } //Format_Commercial_IfAny

        /// <summary>
        /// Version for the identified format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatVersion { get; init; } //Format_Version

        /// <summary>
        /// Profile of the Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatProfile { get; init; } //Format_Profile

        /// <summary>
        /// Compression method used
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatCompression { get; init; } //Format_Compression

        /// <summary>
        /// Format features needed for fully supporting the content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatAdditionalFeatures { get; init; } //Format_AdditionalFeatures

        /// <summary>
        /// High Dynamic Range Format used
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormat { get; init; } //HDR_Format

        /// <summary>
        /// HDR Format used, along with version, profile, level, layers, settings, and compatibility information
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormatString { get; init; } //HDR_Format/String

        /// <summary>
        /// Commercial name used by vendor for these HDR settings or HDR Format field if there is no difference
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormatCommercial { get; init; } //HDR_Format_Commercial

        /// <summary>
        /// Version of HDR Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormatVersion { get; init; } //HDR_Format_Version

        /// <summary>
        /// Profile of HDR Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormatProfile { get; init; } //HDR_Format_Profile

        /// <summary>
        /// Level of HDR Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormatLevel { get; init; } //HDR_Format_Level

        /// <summary>
        /// HDR Format settings
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormatSettings { get; init; } //HDR_Format_Settings

        /// <summary>
        /// HDR Format compatibility with commercial products (e.g. HDR10)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormatCompatibility { get; init; } //HDR_Format_Compatibility

        /// <summary>
        /// Settings used and required by decoder
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettings { get; init; } //Format_Settings

        /// <summary>
        /// Order of bytes required for decoding. Options are Big/Little
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsEndianness { get; init; } //Format_Settings_Endianness

        /// <summary>
        /// Data packing method used in DPX frames (e.g. Packed, Filled A, Filled B)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsPacking { get; init; } //Format_Settings_Packing

        /// <summary>
        /// Wrapping mode set for format (e.g. Frame, Clip)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsWrapping { get; init; } //Format_Settings_Wrapping

        /// <summary>
        /// How this file is muxed in the container (e.g. Muxed in Video #1)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MuxingMode { get; init; } //MuxingMode

        /// <summary>
        /// Internet Media Type (aka MIME Type, Content-Type)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string InternetMediaType { get; init; } //InternetMediaType

        /// <summary>
        /// Codec identifier as indicated by the container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecID { get; init; } //CodecID

        /// <summary>
        /// Codec identifier, as indicated by the container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDString { get; init; } //CodecID/String

        /// <summary>
        /// More information about this codec identifier
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDInfo { get; init; } //CodecID/Info

        /// <summary>
        /// Common alternative names for this codec identifier
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDHint { get; init; } //CodecID/Hint

        /// <summary>
        /// A link to more details about this codec identifier
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDUrl { get; init; } //CodecID/Url

        /// <summary>
        /// Codec description, as defined by the container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDDescription { get; init; } //CodecID_Description

        /// <summary>
        /// Width of frame (trimmed to "clean aperture" size if present) in pixels, as integer (e.g. 1920)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Width { get; init; } //Width

        /// <summary>
        /// Width of frame (trimmed to "clean aperture" size if present) in pixels, presented in SI unit digit spacing style, with measurement (e.g. 1 920 pixels)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string WidthString { get; init; } //Width/String

        /// <summary>
        /// Offset between original width and displayed width, in pixels
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? WidthOffset { get; init; } //Width_Offset

        /// <summary>
        /// Offset between original width and displayed width, in pixels
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string WidthOffsetString { get; init; } //Width_Offset/String

        /// <summary>
        /// Width of frame (not including aperture size if present) in pixels, presented as integer (e.g. 1920)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? WidthOriginal { get; init; } //Width_Original

        /// <summary>
        /// Width of frame (not including aperture size if present) in pixels, present in SI unit digit spacing style, with measurement (e.g. 1 920 pixels)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string WidthOriginalString { get; init; } //Width_Original/String

        /// <summary>
        /// Height of frame (including aperture size if present) in pixels, presented as integer (e.g. 1080)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Height { get; init; } //Height

        /// <summary>
        /// Height of frame (including aperture size if present) in pixels, present in SI unit digit spacing style, with measurement (e.g. 1 080 pixels)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HeightString { get; init; } //Height/String

        /// <summary>
        /// Offset between original height and displayed height, in pixels
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? HeightOffset { get; init; } //Height_Offset

        /// <summary>
        /// Offset between original height and displayed height, in pixels
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HeightOffsetString { get; init; } //Height_Offset/String

        /// <summary>
        /// Height of frame (not including aperture size if present) in pixels, presented as integer (e.g. 1080)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? HeightOriginal { get; init; } //Height_Original

        /// <summary>
        /// Height of frame (not including aperture size if present) in pixels, present in SI unit digit spacing style, with measurement (e.g. 1 080 pixels)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HeightOriginalString { get; init; } //Height_Original/String

        /// <summary>
        /// Pixel Aspect ratio
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? PixelAspectRatio { get; init; } //PixelAspectRatio

        /// <summary>
        /// Pixel Aspect ratio
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PixelAspectRatioString { get; init; } //PixelAspectRatio/String

        /// <summary>
        /// Original (in the raw stream) Pixel Aspect ratio
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? PixelAspectRatioOriginal { get; init; } //PixelAspectRatio_Original

        /// <summary>
        /// Original (in the raw stream) Pixel Aspect ratio
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PixelAspectRatioOriginalString { get; init; } //PixelAspectRatio_Original/String

        /// <summary>
        /// The proportional relationship between the width and height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DisplayAspectRatio { get; init; } //DisplayAspectRatio

        /// <summary>
        /// The proportional relationship between the width and height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DisplayAspectRatioString { get; init; } //DisplayAspectRatio/String

        /// <summary>
        /// The proportional relationship between the width and height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DisplayAspectRatioOriginal { get; init; } //DisplayAspectRatio_Original

        /// <summary>
        /// The proportional relationship between the width and height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DisplayAspectRatioOriginalString { get; init; } //DisplayAspectRatio_Original/String

        /// <summary>
        /// Width of frame, not considering black bars
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? ActiveWidth { get; init; } //Active_Width

        /// <summary>
        /// Width of frame, not considering black bars, in pixels, presented in SI unit digit spacing style, with measurement (e.g. 1 920 pixels)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ActiveWidthString { get; init; } //Active_Width/String

        /// <summary>
        /// Height of frame, not considering black bars
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? ActiveHeight { get; init; } //Active_Height

        /// <summary>
        /// Height of frame, not considering black bars, in pixels, presented in SI unit digit spacing style, with measurement (e.g. 1 080 pixels)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ActiveHeightString { get; init; } //Active_Height/String

        /// <summary>
        /// The proportional relationship between the active width and active height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? ActiveDisplayAspectRatio { get; init; } //Active_DisplayAspectRatio

        /// <summary>
        /// The proportional relationship between the active width and active height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ActiveDisplayAspectRatioString { get; init; } //Active_DisplayAspectRatio/String

        /// <summary>
        /// Color profile of the image (e.g. YUV)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColorSpace { get; init; } //ColorSpace

        /// <summary>
        /// Ratio of chroma to luma in encoded image (e.g. 4:2:2)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ChromaSubsampling { get; init; } //ChromaSubsampling

        /// <summary>
        /// Color information stored in the frame, as integer (e.g. 10)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? BitDepth { get; init; } //BitDepth

        /// <summary>
        /// Color information stored in the frame, as string (e.g. 10 bits)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitDepthString { get; init; } //BitDepth/String

        /// <summary>
        /// Compression mode (Lossy, Lossless)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CompressionMode { get; init; } //Compression_Mode

        /// <summary>
        /// Compression mode (Lossy, Lossless)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CompressionModeString { get; init; } //Compression_Mode/String

        /// <summary>
        /// Stream size divided by uncompressed stream size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double CompressionRatio { get; init; } //Compression_Ratio

        /// <summary>
        /// Size of this stream, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamSize { get; init; } //StreamSize

        /// <summary>
        /// Size of this stream, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString { get; init; } //StreamSize/String

        /// <summary>
        /// Size of this stream, with measurement (measured in powers of 1024) rounded to the nearest integer (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString1 { get; init; } //StreamSize/String1

        /// <summary>
        /// Size of this stream, measurement (measured in powers of 1024) rounded to the two most significant digits (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString2 { get; init; } //StreamSize/String2

        /// <summary>
        /// Size of this stream, measurement (measured in powers of 1024) rounded to the three most significant digits (e.g. 10.5 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString3 { get; init; } //StreamSize/String3

        /// <summary>
        /// Size of this stream, measurement (measured in powers of 1024) rounded to the four most significant digits (e.g. 10.50 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString4 { get; init; } //StreamSize/String4

        /// <summary>
        /// Size of this stream, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString5 { get; init; } //StreamSize/String5

        /// <summary>
        /// Size of this stream divided by total file size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeProportion { get; init; } //StreamSize_Proportion

        /// <summary>
        /// Size of this stream after demuxing, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamSizeDemuxed { get; init; } //StreamSize_Demuxed

        /// <summary>
        /// Size of this stream after demuxing, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString { get; init; } //StreamSize_Demuxed/String

        /// <summary>
        /// Size of this stream after demuxing, with measurement (measured in powers of 1024) rounded to the nearest integer (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString1 { get; init; } //StreamSize_Demuxed/String1

        /// <summary>
        /// Size of this stream after demuxing, measurement (measured in powers of 1024) rounded to the two most significant digits (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString2 { get; init; } //StreamSize_Demuxed/String2

        /// <summary>
        /// Size of this stream after demuxing, measurement (measured in powers of 1024) rounded to the three most significant digits (e.g. 10.5 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString3 { get; init; } //StreamSize_Demuxed/String3

        /// <summary>
        /// Size of this stream after demuxing, measurement (measured in powers of 1024) rounded to the four most significant digits (e.g. 10.50 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString4 { get; init; } //StreamSize_Demuxed/String4

        /// <summary>
        /// Size of this stream after demuxing, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString5 { get; init; } //StreamSize_Demuxed/String5

        /// <summary>
        /// Software used to create the file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibrary { get; init; } //Encoded_Library

        /// <summary>
        /// Software used to create the file, in the format "CompanyName ProductName (OperatingSystem) Version (Date)"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibraryString { get; init; } //Encoded_Library/String

        /// <summary>
        /// Name of the encoding software
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibraryName { get; init; } //Encoded_Library_Name

        /// <summary>
        /// Version of the encoding software
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibraryVersion { get; init; } //Encoded_Library_Version

        /// <summary>
        /// Release date of the encoding software, in UTC
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibraryDate { get; init; } //Encoded_Library_Date

        /// <summary>
        /// Parameters used by the encoding software
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibrarySettings { get; init; } //Encoded_Library_Settings

        /// <summary>
        /// Language, formatted as 2-letter ISO 639-1 if exists, else 3-letter ISO 639-2, and with optional ISO 3166-1 country separated by a dash if available (e.g. en, en-US, en-CN)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Language { get; init; } //Language

        /// <summary>
        /// Language, as full name (e.g. English)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString { get; init; } //Language/String

        /// <summary>
        /// Language, as full name (e.g. English)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString1 { get; init; } //Language/String1

        /// <summary>
        /// Language, formatted as 2-letter ISO 639-1, if exists (e.g. en)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString2 { get; init; } //Language/String2

        /// <summary>
        /// Language, formatted as 3-letter ISO 639-2, if exists (e.g. eng)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString3 { get; init; } //Language/String3

        /// <summary>
        /// Language, formatted as 2-letter ISO 639-1, if exists, with optional ISO 3166-1 country separated by a dash if available (e.g. en-US)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString4 { get; init; } //Language/String4

        /// <summary>
        /// More information about Language (e.g. Director's Comment)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageMore { get; init; } //Language_More

        /// <summary>
        /// Type of assisted service (e.g. visually impaired, commentary, voice over)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceKind { get; init; } //ServiceKind

        /// <summary>
        /// Type of assisted service (e.g. visually impaired, commentary, voice over)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceKindString { get; init; } //ServiceKind/String

        /// <summary>
        /// Set if this stream should not be used (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Disabled { get; init; } //Disabled

        /// <summary>
        /// Set if this stream should not be used (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DisabledString { get; init; } //Disabled/String

        /// <summary>
        /// Flag set if this stream should be used if no language found matches the user preference (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Default { get; init; } //Default

        /// <summary>
        /// Flag set if this stream should be used if no language found matches the user preference (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DefaultString { get; init; } //Default/String

        /// <summary>
        /// Flag set if this stream should be used regardless of user preferences, often used for sparse subtitle dialogue in an otherwise unsubtitled movie (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Forced { get; init; } //Forced

        /// <summary>
        /// Flag set if this stream should be used regardless of user preferences, often used for sparse subtitle dialogue in an otherwise unsubtitled movie (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ForcedString { get; init; } //Forced/String

        /// <summary>
        /// Number of a group in order to provide versions of the same track
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlternateGroup { get; init; } //AlternateGroup

        /// <summary>
        /// Number of a group in order to provide versions of the same track
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlternateGroupString { get; init; } //AlternateGroup/String

        /// <summary>
        /// Plot outline or a summary of the story
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Summary { get; init; } //Summary

        /// <summary>
        /// Time that the encoding of this item was completed, in UTC
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedDate { get; init; } //Encoded_Date

        /// <summary>
        /// Time that the tags were added to this item, in UTC
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TaggedDate { get; init; } //Tagged_Date

        /// <summary>
        /// Whether this stream is encrypted and, if available, how it is encrypted
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Encryption { get; init; } //Encryption

        /// <summary>
        /// Presence of color description (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourDescriptionPresent { get; init; } //colour_description_present

        /// <summary>
        /// Presence of colour description (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourDescriptionPresentSource { get; init; } //colour_description_present_Source

        /// <summary>
        /// Presence of colour description (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourDescriptionPresentOriginal { get; init; } //colour_description_present_Original

        /// <summary>
        /// Presence of colour description (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourDescriptionPresentOriginalSource { get; init; } //colour_description_present_Original_Source

        /// <summary>
        /// Color range for YUV color space
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourRange { get; init; } //colour_range

        /// <summary>
        /// Colour range for YUV colour space (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourRangeSource { get; init; } //colour_range_Source

        /// <summary>
        /// Colour range for YUV colour space (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourRangeOriginal { get; init; } //colour_range_Original

        /// <summary>
        /// Colour range for YUV colour space (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourRangeOriginalSource { get; init; } //colour_range_Original_Source

        /// <summary>
        /// Chromaticity coordinates of the source primaries
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourPrimaries { get; init; } //colour_primaries

        /// <summary>
        /// Chromaticity coordinates of the source primaries (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourPrimariesSource { get; init; } //colour_primaries_Source

        /// <summary>
        /// Chromaticity coordinates of the source primaries (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourPrimariesOriginal { get; init; } //colour_primaries_Original

        /// <summary>
        /// Chromaticity coordinates of the source primaries (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ColourPrimariesOriginalSource { get; init; } //colour_primaries_Original_Source

        /// <summary>
        /// Opto-electronic transfer characteristic of the source picture
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TransferCharacteristics { get; init; } //transfer_characteristics

        /// <summary>
        /// Opto-electronic transfer characteristic of the source picture (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TransferCharacteristicsSource { get; init; } //transfer_characteristics_Source

        /// <summary>
        /// Opto-electronic transfer characteristic of the source picture (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TransferCharacteristicsOriginal { get; init; } //transfer_characteristics_Original

        /// <summary>
        /// Opto-electronic transfer characteristic of the source picture (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TransferCharacteristicsOriginalSource { get; init; } //transfer_characteristics_Original_Source

        /// <summary>
        /// Matrix coefficients used in deriving luma and chroma signals from the green, blue, and red primaries
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MatrixCoefficients { get; init; } //matrix_coefficients

        /// <summary>
        /// Matrix coefficients used in deriving luma and chroma signals from the green, blue, and red primaries (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MatrixCoefficientsSource { get; init; } //matrix_coefficients_Source

        /// <summary>
        /// Matrix coefficients used in deriving luma and chroma signals from the green, blue, and red primaries (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MatrixCoefficientsOriginal { get; init; } //matrix_coefficients_Original

        /// <summary>
        /// Matrix coefficients used in deriving luma and chroma signals from the green, blue, and red primaries (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MatrixCoefficientsOriginalSource { get; init; } //matrix_coefficients_Original_Source

        /// <summary>
        /// Chromaticity coordinates of the source primaries of the mastering display
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayColorPrimaries { get; init; } //MasteringDisplay_ColorPrimaries

        /// <summary>
        /// Chromaticity coordinates of the source primaries of the mastering display (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayColorPrimariesSource { get; init; } //MasteringDisplay_ColorPrimaries_Source

        /// <summary>
        /// Chromaticity coordinates of the source primaries of the mastering display (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayColorPrimariesOriginal { get; init; } //MasteringDisplay_ColorPrimaries_Original

        /// <summary>
        /// Chromaticity coordinates of the source primaries of the mastering display (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayColorPrimariesOriginalSource { get; init; } //MasteringDisplay_ColorPrimaries_Original_Source

        /// <summary>
        /// Luminance of the mastering display
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayLuminance { get; init; } //MasteringDisplay_Luminance

        /// <summary>
        /// Luminance of the mastering display (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayLuminanceSource { get; init; } //MasteringDisplay_Luminance_Source

        /// <summary>
        /// Min luminance of the mastering display
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayLuminanceMin { get; init; } //MasteringDisplay_Luminance_Min

        /// <summary>
        /// Max luminance of the mastering display
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayLuminanceMax { get; init; } //MasteringDisplay_Luminance_Max

        /// <summary>
        /// Luminance of the mastering display (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayLuminanceOriginal { get; init; } //MasteringDisplay_Luminance_Original

        /// <summary>
        /// Luminance of the mastering display (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayLuminanceOriginalSource { get; init; } //MasteringDisplay_Luminance_Original_Source

        /// <summary>
        /// Min luminance of the mastering display (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayLuminanceOriginalMin { get; init; } //MasteringDisplay_Luminance_Original_Min

        /// <summary>
        /// Max luminance of the mastering display (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteringDisplayLuminanceOriginalMax { get; init; } //MasteringDisplay_Luminance_Original_Max

        /// <summary>
        /// Maximum content light level
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxCLL { get; init; } //MaxCLL

        /// <summary>
        /// Maximum content light level, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxCLLString { get; init; } //MaxCLL/String

        /// <summary>
        /// Maximum content light level (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxCLLSource { get; init; } //MaxCLL_Source

        /// <summary>
        /// Maximum content light level (if incoherencies), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxCLLOriginal { get; init; } //MaxCLL_Original

        /// <summary>
        /// Maximum content light level (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxCLLOriginalString { get; init; } //MaxCLL_Original/String

        /// <summary>
        /// Maximum content light level (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxCLLOriginalSource { get; init; } //MaxCLL_Original_Source

        /// <summary>
        /// Maximum frame average light level
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxFALL { get; init; } //MaxFALL

        /// <summary>
        /// Maximum frame average light level
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxFALLString { get; init; } //MaxFALL/String

        /// <summary>
        /// Maximum frame average light level (source), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxFALLSource { get; init; } //MaxFALL_Source

        /// <summary>
        /// Maximum frame average light level (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxFALLOriginal { get; init; } //MaxFALL_Original

        /// <summary>
        /// Maximum frame average light level (if incoherencies), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxFALLOriginalString { get; init; } //MaxFALL_Original/String

        /// <summary>
        /// Maximum frame average light level (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxFALLOriginalSource { get; init; } //MaxFALL_Original_Source

    }
}

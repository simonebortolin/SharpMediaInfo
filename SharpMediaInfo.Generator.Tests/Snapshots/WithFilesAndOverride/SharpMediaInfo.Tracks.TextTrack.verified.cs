using System;
using System.Numerics;
using SharpMediaInfo.Types;

namespace SharpMediaInfo.Tracks
{
    public partial class TextTrack
    {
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
        /// Settings used and required by decoder
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettings { get; init; } //Format_Settings

        /// <summary>
        /// Wrapping mode set for format (e.g. Frame, Clip)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsWrapping { get; init; } //Format_Settings_Wrapping

        /// <summary>
        /// Features from the format that are required to fully support the file content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatAdditionalFeatures { get; init; } //Format_AdditionalFeatures

        /// <summary>
        /// Internet Media Type (aka MIME Type, Content-Type)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string InternetMediaType { get; init; } //InternetMediaType

        /// <summary>
        /// How this file is muxed in the container (e.g. Muxed in Video #1)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MuxingMode { get; init; } //MuxingMode

        /// <summary>
        /// More information about MuxingMode
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MuxingModeMoreInfo { get; init; } //MuxingMode_MoreInfo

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
        /// Play time of the stream, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan Duration { get; init; } //Duration

        /// <summary>
        /// Play time from first display to last display, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan DurationStart2end { get; init; } //Duration_Start2End

        /// <summary>
        /// Timestamp of first command, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan DurationStartCommand { get; init; } //Duration_Start_Command

        /// <summary>
        /// Timestamp of first display, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan DurationStart { get; init; } //Duration_Start

        /// <summary>
        /// Timestamp of after the last display, in s (ms for text output)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan DurationEnd { get; init; } //Duration_End

        /// <summary>
        /// Timestamp of the last command, in s (ms for text output)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan DurationEndCommand { get; init; } //Duration_End_Command

        /// <summary>
        /// Duration of the first frame (if different than other frames), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan DurationFirstFrame { get; init; } //Duration_FirstFrame

        /// <summary>
        /// Duration of the last frame (if different than other frames), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan DurationLastFrame { get; init; } //Duration_LastFrame

        /// <summary>
        /// Temporal coordinate system used for timestamps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationBase { get; init; } //Duration_Base

        /// <summary>
        /// Duration of content stored in the file (if different than duration), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan SourceDuration { get; init; } //Source_Duration

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames),in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan SourceDurationFirstFrame { get; init; } //Source_Duration_FirstFrame

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames),in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan SourceDurationLastFrame { get; init; } //Source_Duration_LastFrame

        /// <summary>
        /// Bit rate mode of this stream (CBR, VBR)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateMode { get; init; } //BitRate_Mode

        /// <summary>
        /// Bit rate mode of this stream, as word (Variable, Constant)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateModeString { get; init; } //BitRate_Mode/String

        /// <summary>
        /// Bit rate of this stream, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public BitRate BitRate { get; init; } //BitRate

        /// <summary>
        /// Minimum bit rate of this stream, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public BitRate BitRateMinimum { get; init; } //BitRate_Minimum

        /// <summary>
        /// Nominal bit rate of this stream, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public BitRate BitRateNominal { get; init; } //BitRate_Nominal

        /// <summary>
        /// Maximum bit rate of this stream, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public BitRate BitRateMaximum { get; init; } //BitRate_Maximum

        /// <summary>
        /// Encoded bit rate (with forced padding), if container padding is present, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public BitRate BitRateEncoded { get; init; } //BitRate_Encoded

        /// <summary>
        /// "Width of frame (trimmed to ""clean aperture"" size if present) in characters"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public FrameSize Width { get; init; } //Width

        /// <summary>
        /// Height of frame (including aperture size if present) in characters
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public FrameSize Height { get; init; } //Height

        /// <summary>
        /// The proportional relationship between the width and height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public AspectRatio DisplayAspectRatio { get; init; } //DisplayAspectRatio

        /// <summary>
        /// The proportional relationship between the width and height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public AspectRatio DisplayAspectRatioOriginal { get; init; } //DisplayAspectRatio_Original

        /// <summary>
        /// Frame rate mode, as acronym (e.g. CFR, VFR)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateMode { get; init; } //FrameRate_Mode

        /// <summary>
        /// Frame rate mode, as word (e.g. Constant, Variable)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateModeString { get; init; } //FrameRate_Mode/String

        /// <summary>
        /// Frame rate mode, as acronym (e.g. CFR, VFR)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateModeOriginal { get; init; } //FrameRate_Mode_Original

        /// <summary>
        /// Frame rate mode, as word (e.g. Constant, Variable)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateModeOriginalString { get; init; } //FrameRate_Mode_Original/String

        /// <summary>
        /// Maximum frames per second
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateMaximum { get; init; } //FrameRate_Maximum

        /// <summary>
        /// Maximum frames per second, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateMaximumString { get; init; } //FrameRate_Maximum/String

        /// <summary>
        /// Numer of frames
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameCount { get; init; } //FrameCount

        /// <summary>
        /// Number of displayed elements
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long ElementCount { get; init; } //ElementCount

        /// <summary>
        /// Number of frames according to media header (media/stts atom) data
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceFrameCount { get; init; } //Source_FrameCount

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
        /// Color information stored in the video frames, as integer (e.g. 10)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? BitDepth { get; init; } //BitDepth

        /// <summary>
        /// Color information stored in the video frames, as string (e.g. 10 bits)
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
        /// Delay fixed in the stream (relative), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan Delay { get; init; } //Delay

        /// <summary>
        /// Delay settings (e.g. in case of timecode)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySettings { get; init; } //Delay_Settings

        /// <summary>
        /// Delay drop frame information
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayDropFrame { get; init; } //Delay_DropFrame

        /// <summary>
        /// Source location of the Delay (e.g. Container, Stream, empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySource { get; init; } //Delay_Source

        /// <summary>
        /// Source location of the Delay (e.g. Container, Stream, empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySourceString { get; init; } //Delay_Source/String

        /// <summary>
        /// Delay, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan DelayOriginal { get; init; } //Delay_Original

        /// <summary>
        /// Delay settings (e.g. in case of timecode)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalSettings { get; init; } //Delay_Original_Settings

        /// <summary>
        /// Delay drop frame information
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalDropFrame { get; init; } //Delay_Original_DropFrame

        /// <summary>
        /// Delay source (e.g. Container, Stream, empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalSource { get; init; } //Delay_Original_Source

        /// <summary>
        /// Delay fixed in the stream relative to video, in ms (e.g. -80)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan VideoDelay { get; init; } //Video_Delay

        /// <summary>
        /// Time code for first frame in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan TimeCodeFirstFrame { get; init; } //TimeCode_FirstFrame

        /// <summary>
        /// Time code for last frame (excluding the duration of the last frame) in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan TimeCodeLastFrame { get; init; } //TimeCode_LastFrame

        /// <summary>
        /// Time code drop frame
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeDropFrame { get; init; } //TimeCode_DropFrame

        /// <summary>
        /// Additional time code settings
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeSettings { get; init; } //TimeCode_Settings

        /// <summary>
        /// Time code source (Container, Stream, SystemScheme1, SDTI, ANC, etc.)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeSource { get; init; } //TimeCode_Source

        /// <summary>
        /// Maximum frame number in time codes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeMaxFrameNumber { get; init; } //TimeCode_MaxFrameNumber

        /// <summary>
        /// Theoritical maximum frame number in time codes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeMaxFrameNumberTheory { get; init; } //TimeCode_MaxFrameNumber_Theory

        /// <summary>
        /// Size of this stream after demuxing, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize StreamSizeDemuxed { get; init; } //StreamSize_Demuxed

        /// <summary>
        /// Title of file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Title { get; init; } //Title

        /// <summary>
        /// Name of the software package used to create the file (e.g. Microsoft WaveEdiTY)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedApplication { get; init; } //Encoded_Application

        /// <summary>
        /// "Name of the software package used to create the file, in the format ""CompanyName ProductName (OperatingSystem) Version (Date)"""
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedApplicationString { get; init; } //Encoded_Application/String

        /// <summary>
        /// Name of the company of the encoding application
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedApplicationCompanyName { get; init; } //Encoded_Application_CompanyName

        /// <summary>
        /// Name of the encoding product
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedApplicationName { get; init; } //Encoded_Application_Name

        /// <summary>
        /// Version of the encoding product
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedApplicationVersion { get; init; } //Encoded_Application_Version

        /// <summary>
        /// URL associated with the encoding software
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedApplicationUrl { get; init; } //Encoded_Application_Url

        /// <summary>
        /// Software used to create the file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibrary { get; init; } //Encoded_Library

        /// <summary>
        /// "Software used to create the file, in the format ""CompanyName ProductName (OperatingSystem) Version (Date)"""
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibraryString { get; init; } //Encoded_Library/String

        /// <summary>
        /// Name of the encoding software company
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedLibraryCompanyName { get; init; } //Encoded_Library_CompanyName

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
        /// Operating System of the encoding software
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedOperatingSystem { get; init; } //Encoded_OperatingSystem

        /// <summary>
        /// Language, formatted as 2-letter ISO 639-1 if exists, else 3-letter ISO 639-2, and with optional ISO 3166-1 country separated by a dash if available (e.g. en, en-US, en-CN)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public Language Language { get; init; } //Language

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
        public bool? Disabled { get; init; } //Disabled

        /// <summary>
        /// Set if this stream should not be used (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DisabledString { get; init; } //Disabled/String

        /// <summary>
        /// Flag set if this stream should be used if no language found matches the user preference (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public bool? Default { get; init; } //Default

        /// <summary>
        /// Flag set if this stream should be used if no language found matches the user preference (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DefaultString { get; init; } //Default/String

        /// <summary>
        /// Flag set if this stream should be used regardless of user preferences, often used for sparse subtitle dialogue in an otherwise unsubtitled movie (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public bool? Forced { get; init; } //Forced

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
        /// Time/date/year that the encoding of this content was completed
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedDate { get; init; } //Encoded_Date

        /// <summary>
        /// Time/date/year that the tags were added to this content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TaggedDate { get; init; } //Tagged_Date

        /// <summary>
        /// Whether this stream is encrypted and, if available, how it is encrypted
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Encryption { get; init; } //Encryption

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsTotal { get; init; } //Events_Total

        /// <summary>
        /// Minimum duration per event, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan EventsMinDuration { get; init; } //Events_MinDuration

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsPopOn { get; init; } //Events_PopOn

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsRollUp { get; init; } //Events_RollUp

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsPaintOn { get; init; } //Events_PaintOn

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LinesCount { get; init; } //Lines_Count

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LinesMaxCountPerEvent { get; init; } //Lines_MaxCountPerEvent

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LinesMaxCharacterCount { get; init; } //Lines_MaxCharacterCount

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FirstDisplayDelayFrames { get; init; } //FirstDisplay_Delay_Frames

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FirstDisplayType { get; init; } //FirstDisplay_Type

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public FrameRate? FrameRate { get; init; } //FrameRate+FrameRate_Num+FrameRate_Den

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public FrameRate? FrameRate_Minimum { get; init; } //FrameRate_Minimum

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public FrameRate? FrameRate_Nominal { get; init; } //FrameRate_Nominal

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public FrameRate? FrameRate_Original { get; init; } //FrameRate_Original+FrameRate_Original_Num+FrameRate_Original_Den

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize StreamSize { get; init; } //StreamSize+StreamSize_Proportion

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize Source_StreamSize { get; init; } //Source_StreamSize+Source_StreamSize_Proportion

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize StreamSize_Encoded { get; init; } //StreamSize_Encoded+StreamSize_Encoded_Proportion

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize Source_StreamSize_Encoded { get; init; } //Source_StreamSize_Encoded+Source_StreamSize_Encoded_Proportion

    }
}

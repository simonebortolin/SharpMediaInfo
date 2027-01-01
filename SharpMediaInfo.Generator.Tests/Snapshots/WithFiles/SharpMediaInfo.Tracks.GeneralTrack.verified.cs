using System;
using System.Numerics;
using SharpMediaInfo.Types;

namespace SharpMediaInfo.Tracks
{
    public partial class GeneralTrack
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
        /// Identification for this stream in the original medium of the material, taken from Tag metadata
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceMediumID { get; init; } //OriginalSourceMedium_ID

        /// <summary>
        /// Identification for this stream in the original medium of the material, taken from Tag metadata (String format)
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
        /// Total number of General streams in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? GeneralCount { get; init; } //GeneralCount

        /// <summary>
        /// Total number of Video streams in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? VideoCount { get; init; } //VideoCount

        /// <summary>
        /// Total number of Audio streams in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? AudioCount { get; init; } //AudioCount

        /// <summary>
        /// Total number of Text streams in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? TextCount { get; init; } //TextCount

        /// <summary>
        /// Total number of Other streams in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? OtherCount { get; init; } //OtherCount

        /// <summary>
        /// Total number of Image streams in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? ImageCount { get; init; } //ImageCount

        /// <summary>
        /// Total number of Menu streams in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? MenuCount { get; init; } //MenuCount

        /// <summary>
        /// Video codecs found in this file, separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoFormatList { get; init; } //Video_Format_List

        /// <summary>
        /// Video codecs found in this file, separated by forward slash ("/") and including common alternative codec names
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoFormatWithHintList { get; init; } //Video_Format_WithHint_List

        /// <summary>
        /// List of video stream languages in this file separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoLanguageList { get; init; } //Video_Language_List

        /// <summary>
        /// Audio codecs found in this file, separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AudioFormatList { get; init; } //Audio_Format_List

        /// <summary>
        /// Audio codecs found in this file, separated by forward slash ("/") and including common alternative codec names
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AudioFormatWithHintList { get; init; } //Audio_Format_WithHint_List

        /// <summary>
        /// List of audio stream languages in this file separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AudioLanguageList { get; init; } //Audio_Language_List

        /// <summary>
        /// Total count of channels in all audio streams
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? AudioChannelsTotal { get; init; } //Audio_Channels_Total

        /// <summary>
        /// Text codecs found in this file, separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TextFormatList { get; init; } //Text_Format_List

        /// <summary>
        /// Text codecs found in this file, separated by forward slash ("/") and including common alternative codec names
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TextFormatWithHintList { get; init; } //Text_Format_WithHint_List

        /// <summary>
        /// List of text stream languages in this file separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TextLanguageList { get; init; } //Text_Language_List

        /// <summary>
        /// Other data formats found in this file, separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OtherFormatList { get; init; } //Other_Format_List

        /// <summary>
        /// Other data formats found in this file, separated by forward slash ("/") and including common alternative codec names
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OtherFormatWithHintList { get; init; } //Other_Format_WithHint_List

        /// <summary>
        /// List of other stream languages (typically Chapters) in this file separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OtherLanguageList { get; init; } //Other_Language_List

        /// <summary>
        /// Image codecs found in this file, separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ImageFormatList { get; init; } //Image_Format_List

        /// <summary>
        /// Image codecs found in this file, separated by forward slash ("/") and including common alternative codec names
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ImageFormatWithHintList { get; init; } //Image_Format_WithHint_List

        /// <summary>
        /// List of image stream languages in this file separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ImageLanguageList { get; init; } //Image_Language_List

        /// <summary>
        /// Menu formats found in this file, separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MenuFormatList { get; init; } //Menu_Format_List

        /// <summary>
        /// Menu formats found in this file, separated by forward slash ("/") and including common alternative codec names
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MenuFormatWithHintList { get; init; } //Menu_Format_WithHint_List

        /// <summary>
        /// List of menu stream languages in this file separated by forward slash ("/")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MenuLanguageList { get; init; } //Menu_Language_List

        /// <summary>
        /// Full path for this file (Folder+Name+Extension)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CompleteName { get; init; } //CompleteName

        /// <summary>
        /// Folder name for this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FolderName { get; init; } //FolderName

        /// <summary>
        /// File name and extension
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileNameExtension { get; init; } //FileNameExtension

        /// <summary>
        /// File name only
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileName { get; init; } //FileName

        /// <summary>
        /// File extension only
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileExtension { get; init; } //FileExtension

        /// <summary>
        /// Complete name (Folder+Name+Extension) of the last file (in the case of a sequence of files)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CompleteNameLast { get; init; } //CompleteName_Last

        /// <summary>
        /// Folder name only of the last file (in the case of a sequence of files)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FolderNameLast { get; init; } //FolderName_Last

        /// <summary>
        /// File name and extension of the last file (in the case of a sequence of files)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileNameExtensionLast { get; init; } //FileNameExtension_Last

        /// <summary>
        /// File name only of the last file (in the case of a sequence of files)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileNameLast { get; init; } //FileName_Last

        /// <summary>
        /// File extension only of the last file (in the case of a sequence of files)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileExtensionLast { get; init; } //FileExtension_Last

        /// <summary>
        /// Format used
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Format { get; init; } //Format

        /// <summary>
        /// Format used + additional features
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
        /// Known extensions for the identified format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatExtensions { get; init; } //Format/Extensions

        /// <summary>
        /// Commercial name used by vendor for these settings or Format field if there is no difference
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatCommercial { get; init; } //Format_Commercial

        /// <summary>
        /// Commercial name used by vendor for these settings if there is one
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
        /// Level of the Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatLevel { get; init; } //Format_Level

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
        /// Features required to fully support the file content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatAdditionalFeatures { get; init; } //Format_AdditionalFeatures

        /// <summary>
        /// Internet Media Type (aka MIME Type, Content-Type)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string InternetMediaType { get; init; } //InternetMediaType

        /// <summary>
        /// Codec ID, if defined by the container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecID { get; init; } //CodecID

        /// <summary>
        /// Codec ID, if defined by the container (String format)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDString { get; init; } //CodecID/String

        /// <summary>
        /// More information about this codec
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDInfo { get; init; } //CodecID/Info

        /// <summary>
        /// Common alternative names for this codec
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDHint { get; init; } //CodecID/Hint

        /// <summary>
        /// A link to more details about this codec
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDUrl { get; init; } //CodecID/Url

        /// <summary>
        /// Codec description, as defined by the container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDDescription { get; init; } //CodecID_Description

        /// <summary>
        /// Version of the CodecID
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDVersion { get; init; } //CodecID_Version

        /// <summary>
        /// List of codecs that are compatible with the identified container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDCompatible { get; init; } //CodecID_Compatible

        /// <summary>
        /// If Audio and video are muxed
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Interleaved { get; init; } //Interleaved

        /// <summary>
        /// File size, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileSize { get; init; } //FileSize

        /// <summary>
        /// File size with measurement (measured in powers of 1024)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileSizeString { get; init; } //FileSize/String

        /// <summary>
        /// File size with measurement (measured in powers of 1024) rounded to the nearest integer
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileSizeString1 { get; init; } //FileSize/String1

        /// <summary>
        /// File size with measurement (measured in powers of 1024) rounded to the two most significant digits
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileSizeString2 { get; init; } //FileSize/String2

        /// <summary>
        /// File size with measurement (measured in powers of 1024) rounded to the three most significant digits
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileSizeString3 { get; init; } //FileSize/String3

        /// <summary>
        /// File size with measurement (measured in powers of 1024) rounded to the four most significant digits
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileSizeString4 { get; init; } //FileSize/String4

        /// <summary>
        /// Play time of the content, in s (ms for text output)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? Duration { get; init; } //Duration

        /// <summary>
        /// Play time in format XXx YYy, with YYy value omitted if zero (e.g. 1 h 40 min)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString { get; init; } //Duration/String

        /// <summary>
        /// Play time in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString1 { get; init; } //Duration/String1

        /// <summary>
        /// Play time in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString2 { get; init; } //Duration/String2

        /// <summary>
        /// Play time in format HH:MM:SS.mmm (e.g. 01:40:00.000)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString3 { get; init; } //Duration/String3

        /// <summary>
        /// Play time in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString4 { get; init; } //Duration/String4

        /// <summary>
        /// Play time in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString5 { get; init; } //Duration/String5

        /// <summary>
        /// Start time of stream, in UTC
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationStart { get; init; } //Duration_Start

        /// <summary>
        /// End time of stream, in UTC
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationEnd { get; init; } //Duration_End

        /// <summary>
        /// Bit rate mode of all streams (CBR, VBR)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OverallBitRateMode { get; init; } //OverallBitRate_Mode

        /// <summary>
        /// Bit rate mode of all streams, as word (Variable, Constant)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OverallBitRateModeString { get; init; } //OverallBitRate_Mode/String

        /// <summary>
        /// Bit rate of all streams, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? OverallBitRate { get; init; } //OverallBitRate

        /// <summary>
        /// Bit rate of all streams, with measurement (e.g. 14.2 kb/s)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OverallBitRateString { get; init; } //OverallBitRate/String

        /// <summary>
        /// Minimum total bit rate of all streams, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? OverallBitRateMinimum { get; init; } //OverallBitRate_Minimum

        /// <summary>
        /// Minimum bit rate of all streams, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OverallBitRateMinimumString { get; init; } //OverallBitRate_Minimum/String

        /// <summary>
        /// Nominal bit rate of all streams, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? OverallBitRateNominal { get; init; } //OverallBitRate_Nominal

        /// <summary>
        /// Nominal bit rate of all streams, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OverallBitRateNominalString { get; init; } //OverallBitRate_Nominal/String

        /// <summary>
        /// Maximum bit rate of all streams, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? OverallBitRateMaximum { get; init; } //OverallBitRate_Maximum

        /// <summary>
        /// Maximum bit rate of all streams, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OverallBitRateMaximumString { get; init; } //OverallBitRate_Maximum/String

        /// <summary>
        /// Frames per second
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRate { get; init; } //FrameRate

        /// <summary>
        /// Frames per second, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateString { get; init; } //FrameRate/String

        /// <summary>
        /// Frames per second, numerator
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameRateNum { get; init; } //FrameRate_Num

        /// <summary>
        /// Frames per second, denominator
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameRateDen { get; init; } //FrameRate_Den

        /// <summary>
        /// Frame count, if a stream has the same frame rate everywhere
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameCount { get; init; } //FrameCount

        /// <summary>
        /// Delay fixed in the stream (relative), is s (ms for text output)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Delay { get; init; } //Delay

        /// <summary>
        /// Delay with measurement and rounded to integer (e.g. 213 ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString { get; init; } //Delay/String

        /// <summary>
        /// Delay with measurement and rounded to integer (e.g. 213 ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString1 { get; init; } //Delay/String1

        /// <summary>
        /// Delay with measurement and rounded to integer (e.g. 213 ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString2 { get; init; } //Delay/String2

        /// <summary>
        /// Delay in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString3 { get; init; } //Delay/String3

        /// <summary>
        /// Delay in format HH:MM:SS:FF, with the last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString4 { get; init; } //Delay/String4

        /// <summary>
        /// Delay in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString5 { get; init; } //Delay/String5

        /// <summary>
        /// Delay settings (in case of timecode, for example)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySettings { get; init; } //Delay_Settings

        /// <summary>
        /// Delay drop frame
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayDropFrame { get; init; } //Delay_DropFrame

        /// <summary>
        /// Delay source (Container, Stream, or empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySource { get; init; } //Delay_Source

        /// <summary>
        /// Delay source (Container, Stream, or empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySourceString { get; init; } //Delay_Source/String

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
        /// Header field size, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? HeaderSize { get; init; } //HeaderSize

        /// <summary>
        /// Data field size, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? DataSize { get; init; } //DataSize

        /// <summary>
        /// Footer field size, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FooterSize { get; init; } //FooterSize

        /// <summary>
        /// Set if this file is streamable or not (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string IsStreamable { get; init; } //IsStreamable

        /// <summary>
        /// The gain to apply to reach 89dB SPL on playback
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlbumReplayGainGain { get; init; } //Album_ReplayGain_Gain

        /// <summary>
        /// The gain to apply to reach 89dB SPL on playback
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlbumReplayGainGainString { get; init; } //Album_ReplayGain_Gain/String

        /// <summary>
        /// The maximum absolute peak value of the item
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlbumReplayGainPeak { get; init; } //Album_ReplayGain_Peak

        /// <summary>
        /// Encryption
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Encryption { get; init; } //Encryption

        /// <summary>
        /// Encryption format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncryptionFormat { get; init; } //Encryption_Format

        /// <summary>
        /// Encryption length (128, 192 or 256 bits)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncryptionLength { get; init; } //Encryption_Length

        /// <summary>
        /// Encryption method
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncryptionMethod { get; init; } //Encryption_Method

        /// <summary>
        /// Encryption mode
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncryptionMode { get; init; } //Encryption_Mode

        /// <summary>
        /// Encryption padding
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncryptionPadding { get; init; } //Encryption_Padding

        /// <summary>
        /// Encryption initialization vector
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncryptionInitializationVector { get; init; } //Encryption_InitializationVector

        /// <summary>
        /// Universal Ad-ID, see https://ad-id.org for more information
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string UniversalAdIDString { get; init; } //UniversalAdID/String

        /// <summary>
        /// Universal Ad-ID registry
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string UniversalAdIDRegistry { get; init; } //UniversalAdID_Registry

        /// <summary>
        /// Universal Ad-ID value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string UniversalAdIDValue { get; init; } //UniversalAdID_Value

        /// <summary>
        /// Title of file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Title { get; init; } //Title

        /// <summary>
        /// More title information
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TitleMore { get; init; } //Title_More

        /// <summary>
        /// URL
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TitleUrl { get; init; } //Title/Url

        /// <summary>
        /// Universe that the file's contents belong to (e.g. Star Wars, Stargate, Buffy, Dragonball)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Domain { get; init; } //Domain

        /// <summary>
        /// Name of the series (e.g. Star Wars movies, Stargate SG-1, Angel)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Collection { get; init; } //Collection

        /// <summary>
        /// Name of the season (e.g. first Star Wars Trilogy, Season 1)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Season { get; init; } //Season

        /// <summary>
        /// Number of the Season
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long SeasonPosition { get; init; } //Season_Position

        /// <summary>
        /// Total number of seasons
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long SeasonPositionTotal { get; init; } //Season_Position_Total

        /// <summary>
        /// Name of the movie (e.g. Star Wars: A New Hope)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Movie { get; init; } //Movie

        /// <summary>
        /// More information about the Movie
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MovieMore { get; init; } //Movie_More

        /// <summary>
        /// Homepage for the movie
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MovieUrl { get; init; } //Movie/Url

        /// <summary>
        /// Name of the album (e.g. The Joshua Tree)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Album { get; init; } //Album

        /// <summary>
        /// More information about the Album
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlbumMore { get; init; } //Album_More

        /// <summary>
        /// Alternate name of the album, optimized for sorting purposes (e.g. Joshua Tree, The)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlbumSort { get; init; } //Album/Sort

        /// <summary>
        /// Album performer/artist of this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlbumPerformer { get; init; } //Album/Performer

        /// <summary>
        /// Alternate name for the performer, optimized for sorting purposes (e.g. Beatles, The)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlbumPerformerSort { get; init; } //Album/Performer/Sort

        /// <summary>
        /// Homepage of the album performer/artist
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlbumPerformerUrl { get; init; } //Album/Performer/Url

        /// <summary>
        /// Name of the comic book series
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Comic { get; init; } //Comic

        /// <summary>
        /// More information about the comic book series
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ComicMore { get; init; } //Comic_More

        /// <summary>
        /// Total number of comics
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long ComicPositionTotal { get; init; } //Comic/Position_Total

        /// <summary>
        /// Name of the part (e.g. CD1, CD2)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Part { get; init; } //Part

        /// <summary>
        /// Number of the part
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long PartPosition { get; init; } //Part/Position

        /// <summary>
        /// Total number of parts
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long PartPositionTotal { get; init; } //Part/Position_Total

        /// <summary>
        /// Name of the reel
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Reel { get; init; } //Reel

        /// <summary>
        /// Number of the reel
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long ReelPosition { get; init; } //Reel/Position

        /// <summary>
        /// Total number of reel
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long ReelPositionTotal { get; init; } //Reel/Position_Total

        /// <summary>
        /// Name of the track (e.g. track 1, track 2)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Track { get; init; } //Track

        /// <summary>
        /// More information about the Track
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TrackMore { get; init; } //Track_More

        /// <summary>
        /// Link to a site about this Track
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TrackUrl { get; init; } //Track/Url

        /// <summary>
        /// Alternate name for the track, optimized for sorting purposes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TrackSort { get; init; } //Track/Sort

        /// <summary>
        /// Number of this Track
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long TrackPosition { get; init; } //Track/Position

        /// <summary>
        /// Total number of tracks
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long TrackPositionTotal { get; init; } //Track/Position_Total

        /// <summary>
        /// MXF package name
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PackageName { get; init; } //PackageName

        /// <summary>
        /// iTunes grouping
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Grouping { get; init; } //Grouping

        /// <summary>
        /// Name of the Chapter
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Chapter { get; init; } //Chapter

        /// <summary>
        /// Name of the Subtrack
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SubTrack { get; init; } //SubTrack

        /// <summary>
        /// Original name of the Album
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalAlbum { get; init; } //Original/Album

        /// <summary>
        /// Original name of the Movie
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalMovie { get; init; } //Original/Movie

        /// <summary>
        /// Original name of the Part
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalPart { get; init; } //Original/Part

        /// <summary>
        /// Original name of the Track
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalTrack { get; init; } //Original/Track

        /// <summary>
        /// iTunes compilation
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Compilation { get; init; } //Compilation

        /// <summary>
        /// iTunes compilation
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CompilationString { get; init; } //Compilation/String

        /// <summary>
        /// Main performer(s)/artist(s)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Performer { get; init; } //Performer

        /// <summary>
        /// Alternate name for the performer, optimized for sorting purposes (e.g. Beatles, The)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PerformerSort { get; init; } //Performer/Sort

        /// <summary>
        /// Homepage of the performer/artist
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PerformerUrl { get; init; } //Performer/Url

        /// <summary>
        /// Original artist(s)/performer(s)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalPerformer { get; init; } //Original/Performer

        /// <summary>
        /// Band/orchestra/accompaniment/musician
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Accompaniment { get; init; } //Accompaniment

        /// <summary>
        /// Name of the original composer
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Composer { get; init; } //Composer

        /// <summary>
        /// Nationality of the primary composer of the piece
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ComposerNationality { get; init; } //Composer/Nationality

        /// <summary>
        /// Nationality of the primary composer of the piece (e.g. Mozart, Wolfgang Amadeus)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ComposerSort { get; init; } //Composer/Sort

        /// <summary>
        /// The person who arranged the piece (e.g. Ravel)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Arranger { get; init; } //Arranger

        /// <summary>
        /// The person who wrote the lyrics for the piece
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Lyricist { get; init; } //Lyricist

        /// <summary>
        /// Original lyricist(s)/text writer(s)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalLyricist { get; init; } //Original/Lyricist

        /// <summary>
        /// The artist(s) who performed the work. In classical music this would be the conductor, orchestra, soloists, etc
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Conductor { get; init; } //Conductor

        /// <summary>
        /// Name of the director
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Director { get; init; } //Director

        /// <summary>
        /// Name of the codirector
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CoDirector { get; init; } //CoDirector

        /// <summary>
        /// Name of the assistant director
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AssistantDirector { get; init; } //AssistantDirector

        /// <summary>
        /// Name of the director of photography, also known as cinematographer
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DirectorOfPhotography { get; init; } //DirectorOfPhotography

        /// <summary>
        /// Name of the sound engineer or sound recordist
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SoundEngineer { get; init; } //SoundEngineer

        /// <summary>
        /// Name of the person who oversees the artists and craftspeople who build the sets
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ArtDirector { get; init; } //ArtDirector

        /// <summary>
        /// Name of the person responsible for designing the overall visual appearance of a movie
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ProductionDesigner { get; init; } //ProductionDesigner

        /// <summary>
        /// Name of the choreographer
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Choreographer { get; init; } //Choreographer

        /// <summary>
        /// Name of the costume designer
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CostumeDesigner { get; init; } //CostumeDesigner

        /// <summary>
        /// Real name of an actor/actress playing a role in the movie
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Actor { get; init; } //Actor

        /// <summary>
        /// Name of the character an actor or actress plays in this movie
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ActorCharacter { get; init; } //Actor_Character

        /// <summary>
        /// Author of the story or script
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string WrittenBy { get; init; } //WrittenBy

        /// <summary>
        /// Author of the screenplay or scenario (used for movies and TV shows)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScreenplayBy { get; init; } //ScreenplayBy

        /// <summary>
        /// Editors name
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EditedBy { get; init; } //EditedBy

        /// <summary>
        /// Name of the person or organization that commissioned the subject of the file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CommissionedBy { get; init; } //CommissionedBy

        /// <summary>
        /// Name of the producer of the media
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Producer { get; init; } //Producer

        /// <summary>
        /// Name of a co-producer of the media
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CoProducer { get; init; } //CoProducer

        /// <summary>
        /// Name of an executive producer of the media
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ExecutiveProducer { get; init; } //ExecutiveProducer

        /// <summary>
        /// Main musical artist for the media
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MusicBy { get; init; } //MusicBy

        /// <summary>
        /// Company responsible for distribution of the content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DistributedBy { get; init; } //DistributedBy

        /// <summary>
        /// Name of the person or organization who supplied the original subject
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceFormDistributedBy { get; init; } //OriginalSourceForm/DistributedBy

        /// <summary>
        /// The engineer who mastered the content for a physical medium or for digital distribution
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteredBy { get; init; } //MasteredBy

        /// <summary>
        /// Name of the person/organisation that encoded/ripped the audio file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedBy { get; init; } //EncodedBy

        /// <summary>
        /// Name of the artist(s) that interpreted, remixed, or otherwise modified the content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string RemixedBy { get; init; } //RemixedBy

        /// <summary>
        /// Main production studio of the media
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ProductionStudio { get; init; } //ProductionStudio

        /// <summary>
        /// A very general metadata tag for everyone else that wants to be listed
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ThanksTo { get; init; } //ThanksTo

        /// <summary>
        /// Name of the organization publishing the media (i.e. the record label)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Publisher { get; init; } //Publisher

        /// <summary>
        /// Publisher's official webpage
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PublisherURL { get; init; } //Publisher/URL

        /// <summary>
        /// Brand or trademark associated with the marketing of music recordings and music videos
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Label { get; init; } //Label

        /// <summary>
        /// Main genre of the media (e.g. classical, ambient-house, synthpop, sci-fi, drama, etc.)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Genre { get; init; } //Genre

        /// <summary>
        /// Podcast category
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PodcastCategory { get; init; } //PodcastCategory

        /// <summary>
        /// Intended to reflect the mood of the item with a few keywords (e.g. Romantic, Sad, Uplifting, etc.)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Mood { get; init; } //Mood

        /// <summary>
        /// The type or genre of the content (e.g. Documentary, Feature Film, Cartoon, Music Video, Music, Sound FX, etc.)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ContentType { get; init; } //ContentType

        /// <summary>
        /// Describes the topic of the file (e.g. "Aerial view of Seattle.")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Subject { get; init; } //Subject

        /// <summary>
        /// A short description of the contents (e.g. "Two birds flying.")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Description { get; init; } //Description

        /// <summary>
        /// Keywords for the content separated by a comma, used for searching
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Keywords { get; init; } //Keywords

        /// <summary>
        /// Plot outline or a summary of the story
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Summary { get; init; } //Summary

        /// <summary>
        /// Description of the story line of the item
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Synopsis { get; init; } //Synopsis

        /// <summary>
        /// Describes the period that the piece is from or about (e.g. Renaissance)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Period { get; init; } //Period

        /// <summary>
        /// Legal rating of a movie. Format depends on country of origin (e.g. PG, 16)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LawRating { get; init; } //LawRating

        /// <summary>
        /// Reason for the law rating
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LawRatingReason { get; init; } //LawRating_Reason

        /// <summary>
        /// The ICRA rating (previously RSACi)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ICRA { get; init; } //ICRA

        /// <summary>
        /// Date/year that the content was released
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ReleasedDate { get; init; } //Released_Date

        /// <summary>
        /// Date/year that the content was originally released
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalReleasedDate { get; init; } //Original/Released_Date

        /// <summary>
        /// Time/date/year that the recording began
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string RecordedDate { get; init; } //Recorded_Date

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
        /// Time/date/year that the composition of the music/script began
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string WrittenDate { get; init; } //Written_Date

        /// <summary>
        /// Time/date/year that the content was digitally mastered
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MasteredDate { get; init; } //Mastered_Date

        /// <summary>
        /// Time that the file was created on the file system
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileCreatedDate { get; init; } //File_Created_Date

        /// <summary>
        /// Local time that the file was created on the file system (not to be used in an international database)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileCreatedDateLocal { get; init; } //File_Created_Date_Local

        /// <summary>
        /// Time that the file was last modified on the file system
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileModifiedDate { get; init; } //File_Modified_Date

        /// <summary>
        /// Local time that the file was last modified on the file system (not to be used in an international database)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FileModifiedDateLocal { get; init; } //File_Modified_Date_Local

        /// <summary>
        /// Location where track was recorded, as Longitude+Latitude
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string RecordedLocation { get; init; } //Recorded_Location

        /// <summary>
        /// Location that the item was originally designed/written
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string WrittenLocation { get; init; } //Written_Location

        /// <summary>
        /// Location where an item is archived (e.g. Louvre, Paris, France)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ArchivalLocation { get; init; } //Archival_Location

        /// <summary>
        /// Name of the software package used to create the file (e.g. Microsoft WaveEdiTY)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedApplication { get; init; } //Encoded_Application

        /// <summary>
        /// Name of the software package used to create the file, in the format "CompanyName ProductName (OperatingSystem) Version (Date)"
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
        /// Software used to create the file, in the format "CompanyName ProductName (OperatingSystem) Version (Date)"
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
        /// Operating system of the encoding software
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedOperatingSystem { get; init; } //Encoded_OperatingSystem

        /// <summary>
        /// Operating system used to create the file, in the format "CompanyName ProductName (OperatingSystem) Version (Date)"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedOperatingSystemString { get; init; } //Encoded_OperatingSystem/String

        /// <summary>
        /// Name of the operating system company
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedOperatingSystemCompanyName { get; init; } //Encoded_OperatingSystem_CompanyName

        /// <summary>
        /// Name of the operating system
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedOperatingSystemName { get; init; } //Encoded_OperatingSystem_Name

        /// <summary>
        /// Version of the operating system
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedOperatingSystemVersion { get; init; } //Encoded_OperatingSystem_Version

        /// <summary>
        /// Hardware of the encoding software
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedHardware { get; init; } //Encoded_Hardware

        /// <summary>
        /// Hardware used to create the file, in the format "CompanyName ProductName (ModelName) Version"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedHardwareString { get; init; } //Encoded_Hardware/String

        /// <summary>
        /// Name of the hardware company
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedHardwareCompanyName { get; init; } //Encoded_Hardware_CompanyName

        /// <summary>
        /// Name of the hardware
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedHardwareName { get; init; } //Encoded_Hardware_Name

        /// <summary>
        /// Model of the hardware
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedHardwareModel { get; init; } //Encoded_Hardware_Model

        /// <summary>
        /// Version of the hardware
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EncodedHardwareVersion { get; init; } //Encoded_Hardware_Version

        /// <summary>
        /// Describes whether an image has been cropped and, if so, how it was cropped
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Cropped { get; init; } //Cropped

        /// <summary>
        /// Specifies the size of the original subject of the file (e.g. 8.5 in h, 11 in w)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Dimensions { get; init; } //Dimensions

        /// <summary>
        /// Stores dots per inch setting of the digitization mechanism used to produce the file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DotsPerInch { get; init; } //DotsPerInch

        /// <summary>
        /// Describes the changes in lightness settings on the digitization mechanism made during the production of the file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Lightness { get; init; } //Lightness

        /// <summary>
        /// Original medium of the material (e.g. vinyl, Audio-CD, Super8 or BetaMax)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceMedium { get; init; } //OriginalSourceMedium

        /// <summary>
        /// Original form of the material (e.g. slide, paper, map)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceForm { get; init; } //OriginalSourceForm

        /// <summary>
        /// Number of colors requested when digitizing (e.g. 256 for images or 32 bit RGB for video)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceFormNumColors { get; init; } //OriginalSourceForm/NumColors

        /// <summary>
        /// Name of the product the file was originally intended for
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceFormName { get; init; } //OriginalSourceForm/Name

        /// <summary>
        /// Describes whether the original image has been cropped and, if so, how it was cropped (e.g. 16:9 to 4:3, top and bottom)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceFormCropped { get; init; } //OriginalSourceForm/Cropped

        /// <summary>
        /// Identifies changes in sharpness the digitization mechanism made during the production of the file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceFormSharpness { get; init; } //OriginalSourceForm/Sharpness

        /// <summary>
        /// Software used to tag the file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TaggedApplication { get; init; } //Tagged_Application

        /// <summary>
        /// Average number of beats per minute
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BPM { get; init; } //BPM

        /// <summary>
        /// International Standard Recording Code, excluding the ISRC prefix and including hyphens
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ISRC { get; init; } //ISRC

        /// <summary>
        /// International Standard Book Number
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ISBN { get; init; } //ISBN

        /// <summary>
        /// International Standard Audiovisual Number
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ISAN { get; init; } //ISAN

        /// <summary>
        /// EAN-13 (13-digit European Article Numbering) or UPC-A (12-digit Universal Product Code) bar code identifier
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BarCode { get; init; } //BarCode

        /// <summary>
        /// Library of Congress Control Number
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LCCN { get; init; } //LCCN

        /// <summary>
        /// Universal Media Identifier
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string UMID { get; init; } //UMID

        /// <summary>
        /// A label-specific catalogue number used to identify the release (e.g. TIC 01)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CatalogNumber { get; init; } //CatalogNumber

        /// <summary>
        /// Label code (e.g. 12345, meaning LC-12345)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LabelCode { get; init; } //LabelCode

        /// <summary>
        /// Owner of the file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Owner { get; init; } //Owner

        /// <summary>
        /// Copyright attribution
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Copyright { get; init; } //Copyright

        /// <summary>
        /// Link to a site with copyright/legal information
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CopyrightUrl { get; init; } //Copyright/Url

        /// <summary>
        /// Copyright information as per the production copyright holder
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ProducerCopyright { get; init; } //Producer_Copyright

        /// <summary>
        /// License information (e.g. All Rights Reserved, Any Use Permitted)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TermsOfUse { get; init; } //TermsOfUse

        /// <summary>
        /// Name of assisted service
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceName { get; init; } //ServiceName

        /// <summary>
        /// Channel of assisted service
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceChannel { get; init; } //ServiceChannel

        /// <summary>
        /// URL of of assisted service
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceUrl { get; init; } //Service/Url

        /// <summary>
        /// Provider of assisted service
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceProvider { get; init; } //ServiceProvider

        /// <summary>
        /// URL of provider of assisted service
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceProviderUrl { get; init; } //ServiceProvider/Url

        /// <summary>
        /// Type of assisted service
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceType { get; init; } //ServiceType

        /// <summary>
        /// Television network name
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string NetworkName { get; init; } //NetworkName

        /// <summary>
        /// Television network name of original broadcast
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalNetworkName { get; init; } //OriginalNetworkName

        /// <summary>
        /// Country information of the content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Country { get; init; } //Country

        /// <summary>
        /// Time zone information of the content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeZone { get; init; } //TimeZone

        /// <summary>
        /// Is there a cover? Result will be "Yes" if present, empty if not
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Cover { get; init; } //Cover

        /// <summary>
        /// Short description of cover image file (e.g. Earth in space)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CoverDescription { get; init; } //Cover_Description

        /// <summary>
        /// Cover type (e.g. "Cover (front)")
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CoverType { get; init; } //Cover_Type

        /// <summary>
        /// MIME type of cover file (e.g. image/png)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CoverMime { get; init; } //Cover_Mime

        /// <summary>
        /// Cover, in binary format, encoded as Base64
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CoverData { get; init; } //Cover_Data

        /// <summary>
        /// Text of a song
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Lyrics { get; init; } //Lyrics

        /// <summary>
        /// Any comment related to the content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Comment { get; init; } //Comment

        /// <summary>
        /// A numeric value defining how much a person likes the song/movie, 1 to 5 (e.g. 2, 5.0)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Rating { get; init; } //Rating

        /// <summary>
        /// Date/year the item was added to the owners collection
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AddedDate { get; init; } //Added_Date

        /// <summary>
        /// Date the owner first played an item
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PlayedFirstDate { get; init; } //Played_First_Date

        /// <summary>
        /// Date the owner last played an item
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string PlayedLastDate { get; init; } //Played_Last_Date

        /// <summary>
        /// Number of times an item was played
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long PlayedCount { get; init; } //Played_Count

        /// <summary>
        /// Beginning position for Electronic Program Guide
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? EPGPositionsBegin { get; init; } //EPG_Positions_Begin

        /// <summary>
        /// Ending position for Electronic Program Guide
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? EPGPositionsEnd { get; init; } //EPG_Positions_End

    }
}

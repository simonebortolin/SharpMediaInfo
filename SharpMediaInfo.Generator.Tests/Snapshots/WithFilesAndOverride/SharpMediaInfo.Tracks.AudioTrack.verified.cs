using System;
using System.Numerics;
using SharpMediaInfo.Types;

namespace SharpMediaInfo.Tracks
{
    public partial class AudioTrack
    {
        /// <summary>
        /// Total number of streams available for this StreamKind. Counting starts at 1
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamCount { get; init; } //StreamCount

        /// <summary>
        /// Name of stream type. Options are: General, Video, Audio, Text, Image, Menu, or Other
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamKind { get; init; } //StreamKind

        /// <summary>
        /// Name of stream type. Options are: General, Video, Audio, Text, Image, Menu, or Other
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
        /// Whether Spectral band replication settings used in encoding. Options are Yes (NBC)/No (Explicit). Note: NBC stands for "Not Backwards Compatable"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsSBR { get; init; } //Format_Settings_SBR

        /// <summary>
        /// Whether Spectral band replication settings used in encoding. Options are Yes (NBC)/No (Explicit). Note: NBC stands for "Not Backwards Compatable"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsSBRString { get; init; } //Format_Settings_SBR/String

        /// <summary>
        /// Whether Parametric Stereo settings used in encoding. Options are Yes (NBC)/No (Explicit). Note: NBC stands for "Not Backwards Compatable"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsPS { get; init; } //Format_Settings_PS

        /// <summary>
        /// Whether Parametric Stereo settings used in encoding. Options are Yes (NBC)/No (Explicit). Note: NBC stands for "Not Backwards Compatable"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsPSString { get; init; } //Format_Settings_PS/String

        /// <summary>
        /// Profile for format settings used in encoding (e.g. Joint Stereo)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsMode { get; init; } //Format_Settings_Mode

        /// <summary>
        /// Extended format settings profile for Joint Stereo, derived from header data (e.g. Intensity Stereo + MS Stereo)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsModeExtension { get; init; } //Format_Settings_ModeExtension

        /// <summary>
        /// Emphasis format settings for MPEG audio, derived from header data (e.g. 50/15ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsEmphasis { get; init; } //Format_Settings_Emphasis

        /// <summary>
        /// Settings for Vorbis spectral "floor" (a low-resolution representation of the audio spectrum for the given channel in the current frame) vector (e.g. Floor0)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsFloor { get; init; } //Format_Settings_Floor

        /// <summary>
        /// Agency or company responsible for format settings used in encoding (e.g. Microsoft)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsFirm { get; init; } //Format_Settings_Firm

        /// <summary>
        /// Order of bytes required for decoding. Options are Big/Little
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsEndianness { get; init; } //Format_Settings_Endianness

        /// <summary>
        /// How numbers are stored in stream's encoding. Options are Signed/Unsigned
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsSign { get; init; } //Format_Settings_Sign

        /// <summary>
        /// U-law or A-law
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsLaw { get; init; } //Format_Settings_Law

        /// <summary>
        /// ITU Telecommunication Standardization Sector compression standard used in encoding (e.g. G.726)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsITU { get; init; } //Format_Settings_ITU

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
        /// Matrix format used in encoding (e.g. DTS Neural Audio)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MatrixFormat { get; init; } //Matrix_Format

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
        /// Codec description indicated by the container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDDescription { get; init; } //CodecID_Description

        /// <summary>
        /// Play time of the stream, in s (ms for text output)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan? DurationInternal { get; init; } //Duration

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
        /// Duration of content stored in the file, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan SourceDuration { get; init; } //Source_Duration

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SourceDurationFirstFrame { get; init; } //Source_Duration_FirstFrame

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames), in format XXx YYy, with YYy value omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString { get; init; } //Source_Duration_FirstFrame/String

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames), in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString1 { get; init; } //Source_Duration_FirstFrame/String1

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames), in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString2 { get; init; } //Source_Duration_FirstFrame/String2

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames), in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString3 { get; init; } //Source_Duration_FirstFrame/String3

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames), in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString4 { get; init; } //Source_Duration_FirstFrame/String4

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames), in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString5 { get; init; } //Source_Duration_FirstFrame/String5

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SourceDurationLastFrame { get; init; } //Source_Duration_LastFrame

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames), in format XXx YYy, with YYy value omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString { get; init; } //Source_Duration_LastFrame/String

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames), in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString1 { get; init; } //Source_Duration_LastFrame/String1

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames), in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString2 { get; init; } //Source_Duration_LastFrame/String2

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames), in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString3 { get; init; } //Source_Duration_LastFrame/String3

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames), in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString4 { get; init; } //Source_Duration_LastFrame/String4

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames), in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString5 { get; init; } //Source_Duration_LastFrame/String5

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
        /// ID of layout of channels (e.g. MXF descriptor channel assignment). Warning, sometimes this is not enough for uniquely identifying a layout (e.g. MXF descriptor channel assignment is SMPTE 377-4). For AC-3, the form is x,y with x=acmod and y=lfeon
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ChannelLayoutID { get; init; } //ChannelLayoutID

        /// <summary>
        /// Samples per frame (e.g. 1536)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SamplesPerFrame { get; init; } //SamplesPerFrame

        /// <summary>
        /// Sampling rate, in Hertz (e.g. 48000)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SamplingRate { get; init; } //SamplingRate

        /// <summary>
        /// Sampling rate, in Hertz, with measurement (e.g. 48.0 KHz)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SamplingRateString { get; init; } //SamplingRate/String

        /// <summary>
        /// Sample count (based on sampling rate)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SamplingCount { get; init; } //SamplingCount

        /// <summary>
        /// Source Sample count (based on sampling rate), with information derived from header metadata
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceSamplingCount { get; init; } //Source_SamplingCount

        /// <summary>
        /// Frame count
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameCount { get; init; } //FrameCount

        /// <summary>
        /// Source frame count
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceFrameCount { get; init; } //Source_FrameCount

        /// <summary>
        /// Number of bits in each sample (resolution) of stream (e.g. 16). This field will show the significant bits if the stored bit depth is different
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? BitDepth { get; init; } //BitDepth

        /// <summary>
        /// Number of bits in each sample (resolution) of stream (e.g. 16). This field will show the significant bits if the stored bit depth is different
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitDepthString { get; init; } //BitDepth/String

        /// <summary>
        /// Number of bits in each sample (resolution), as detected during scan of the input by the muxer, in bits (e.g. 24)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? BitDepthDetected { get; init; } //BitDepth_Detected

        /// <summary>
        /// Number of bits in each sample (resolution), as detected during scan of the input by the muxer, in bits (e.g. 24)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitDepthDetectedString { get; init; } //BitDepth_Detected/String

        /// <summary>
        /// Stored number of bits in each sample (resolution), in bits (e.g. 24)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? BitDepthStored { get; init; } //BitDepth_Stored

        /// <summary>
        /// Stored number of bits in each sample (resolution), in bits (e.g. 24)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitDepthStoredString { get; init; } //BitDepth_Stored/String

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
        /// Delay settings, (e.g. in case of timecode)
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
        public long? DelayOriginal { get; init; } //Delay_Original

        /// <summary>
        /// Delay, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString { get; init; } //Delay_Original/String

        /// <summary>
        /// Delay, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString1 { get; init; } //Delay_Original/String1

        /// <summary>
        /// Delay, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString2 { get; init; } //Delay_Original/String2

        /// <summary>
        /// Delay, in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString3 { get; init; } //Delay_Original/String3

        /// <summary>
        /// Delay, in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString4 { get; init; } //Delay_Original/String4

        /// <summary>
        /// Delay, in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString5 { get; init; } //Delay_Original/String5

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
        public double? VideoDelay { get; init; } //Video_Delay

        /// <summary>
        /// Delay fixed in the stream relative to video, in ms, with measurement (e.g. -80 ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString { get; init; } //Video_Delay/String

        /// <summary>
        /// Delay fixed in the stream relative to video, in ms, with measurement (e.g. -80 ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString1 { get; init; } //Video_Delay/String1

        /// <summary>
        /// Delay fixed in the stream relative to video, in ms, with measurement (e.g. -80 ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString2 { get; init; } //Video_Delay/String2

        /// <summary>
        /// Delay fixed in the stream relative to video, in format HH:MM:SS.mmm (e.g. -00:00:00.080)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString3 { get; init; } //Video_Delay/String3

        /// <summary>
        /// Delay in format HH:MM:SS:FF, with the last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString4 { get; init; } //Video_Delay/String4

        /// <summary>
        /// Delay fixed in the stream relative to video, in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString5 { get; init; } //Video_Delay/String5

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
        /// The gain to apply to reach 89dB SPL on playback
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ReplayGainGain { get; init; } //ReplayGain_Gain

        /// <summary>
        /// The gain to apply to reach 89dB SPL on playback
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ReplayGainGainString { get; init; } //ReplayGain_Gain/String

        /// <summary>
        /// The maximum absolute peak value of the item
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ReplayGainPeak { get; init; } //ReplayGain_Peak

        /// <summary>
        /// Size of this stream after demuxing, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize StreamSizeDemuxed { get; init; } //StreamSize_Demuxed

        /// <summary>
        /// How this stream is aligned in the container (e.g. Aligned, Split)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Alignment { get; init; } //Alignment

        /// <summary>
        /// How this stream is aligned in the container (e.g. Aligned, Split)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string AlignmentString { get; init; } //Alignment/String

        /// <summary>
        /// For interleaved video, between how many video frames this stream is inserted (e.g. 0.51 video frame)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? InterleaveVideoFrames { get; init; } //Interleave_VideoFrames

        /// <summary>
        /// For interleaved video, between how much time, in ms, this stream is inserted (e.g. 21 ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? InterleaveDuration { get; init; } //Interleave_Duration

        /// <summary>
        /// For interleaved video, between how many video frames this stream is inserted, as duration with measurement and amount of frame (s) in parenthesis (e.g. 21 ms (0.51 video frame))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string InterleaveDurationString { get; init; } //Interleave_Duration/String

        /// <summary>
        /// How much time is buffered before the first video frame, in ms (e.g. 500)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? InterleavePreload { get; init; } //Interleave_Preload

        /// <summary>
        /// How much time is buffered before the first video frame, in ms with measurement (e.g. 500 ms)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string InterleavePreloadString { get; init; } //Interleave_Preload/String

        /// <summary>
        /// Title of track
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Title { get; init; } //Title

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
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize StreamSize { get; init; } //StreamSize+StreamSize_Proportion

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize SourceStreamSize { get; init; } //Source_StreamSize+Source_StreamSize_Proportion

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize StreamSizeEncoded { get; init; } //StreamSize_Encoded+StreamSize_Encoded_Proportion

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ByteSize SourceStreamSizeEncoded { get; init; } //Source_StreamSize_Encoded+Source_StreamSize_Encoded_Proportion

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public FrameRate? FrameRate { get; init; } //FrameRate+FrameRate_Num+FrameRate_Den

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ChannelConfig Channels { get; init; } //Channel(s)+ChannelPositions+ChannelLayout

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ChannelConfig ChannelsOriginal { get; init; } //Channel(s)_Original+ChannelPositions_Original+ChannelLayout_Original

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ChannelConfig MatrixChannels { get; init; } //Matrix_Channel(s)+Matrix_ChannelPositions+ChannelLayout

    }
}

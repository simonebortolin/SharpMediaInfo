using System;
using System.Numerics;
using SharpMediaInfo.Types;

namespace SharpMediaInfo.Tracks
{
    public partial class OtherTrack
    {
        /// <summary>
        /// Count of objects available in this stream
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Count { get; init; } //Count

        /// <summary>
        /// bit field (0=IsAccepted, 1=IsFilled, 2=IsUpdated, 3=IsFinished)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Status { get; init; } //Status

        /// <summary>
        /// Count of streams of that kind available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamCount { get; init; } //StreamCount

        /// <summary>
        /// Stream type name
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamKind { get; init; } //StreamKind

        /// <summary>
        /// Stream type name
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamKindString { get; init; } //StreamKind/String

        /// <summary>
        /// Number of the stream (base=0)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamKindID { get; init; } //StreamKindID

        /// <summary>
        /// When multiple streams, number of the stream (base=1)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamKindPos { get; init; } //StreamKindPos

        /// <summary>
        /// Stream order in the file, whatever is the kind of stream (base=0)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamOrder { get; init; } //StreamOrder

        /// <summary>
        /// Order of the first fully decodable packet met in the file, whatever is the kind of stream (base=0)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FirstPacketOrder { get; init; } //FirstPacketOrder

        /// <summary>
        /// Last **Inform** call
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Inform { get; init; } //Inform

        /// <summary>
        /// The ID for this stream in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ID { get; init; } //ID

        /// <summary>
        /// The ID for this stream in this file
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string IDString { get; init; } //ID/String

        /// <summary>
        /// The ID for this stream in the original medium of the material
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OriginalSourceMediumID { get; init; } //OriginalSourceMedium_ID

        /// <summary>
        /// The ID for this stream in the original medium of the material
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
        /// Info about Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatInfo { get; init; } //Format/Info

        /// <summary>
        /// Link
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatUrl { get; init; } //Format/Url

        /// <summary>
        /// Commercial name used by vendor for theses setings or Format field if there is no difference
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatCommercial { get; init; } //Format_Commercial

        /// <summary>
        /// Commercial name used by vendor for theses setings if there is one
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatCommercialIfAny { get; init; } //Format_Commercial_IfAny

        /// <summary>
        /// Version of this format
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
        /// Settings needed for decoder used
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettings { get; init; } //Format_Settings

        /// <summary>
        /// Wrapping mode set for format (e.g. Frame, Clip)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsWrapping { get; init; } //Format_Settings_Wrapping

        /// <summary>
        /// Format features needed for fully supporting the content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatAdditionalFeatures { get; init; } //Format_AdditionalFeatures

        /// <summary>
        /// How this file is muxed in the container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MuxingMode { get; init; } //MuxingMode

        /// <summary>
        /// More information about MuxingMode
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MuxingModeMoreInfo { get; init; } //MuxingMode_MoreInfo

        /// <summary>
        /// Codec ID (found in some containers)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecID { get; init; } //CodecID

        /// <summary>
        /// Codec ID (found in some containers)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDString { get; init; } //CodecID/String

        /// <summary>
        /// Info about this codec
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDInfo { get; init; } //CodecID/Info

        /// <summary>
        /// A hint/popular name for this codec
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDHint { get; init; } //CodecID/Hint

        /// <summary>
        /// A link to more details about this codec ID
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDUrl { get; init; } //CodecID/Url

        /// <summary>
        /// Manual description given by the container
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string CodecIDDescription { get; init; } //CodecID_Description

        /// <summary>
        /// Play time of the stream in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? Duration { get; init; } //Duration

        /// <summary>
        /// Play time in format : XXx YYy only, YYy omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString { get; init; } //Duration/String

        /// <summary>
        /// Play time in format : HHh MMmn SSs MMMms, XX omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString1 { get; init; } //Duration/String1

        /// <summary>
        /// Play time in format : XXx YYy only, YYy omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString2 { get; init; } //Duration/String2

        /// <summary>
        /// Play time in format : HH:MM:SS.MMM
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString3 { get; init; } //Duration/String3

        /// <summary>
        /// Play time in format : HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString4 { get; init; } //Duration/String4

        /// <summary>
        /// Play time in format : HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString5 { get; init; } //Duration/String5

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStart { get; init; } //Duration_Start

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEnd { get; init; } //Duration_End

        /// <summary>
        /// Source Play time of the stream, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SourceDuration { get; init; } //Source_Duration

        /// <summary>
        /// Source Play time in format : XXx YYy only, YYy omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString { get; init; } //Source_Duration/String

        /// <summary>
        /// Source Play time in format : HHh MMmn SSs MMMms, XX omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString1 { get; init; } //Source_Duration/String1

        /// <summary>
        /// Source Play time in format : XXx YYy only, YYy omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString2 { get; init; } //Source_Duration/String2

        /// <summary>
        /// Source Play time in format : HH:MM:SS.MMM
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString3 { get; init; } //Source_Duration/String3

        /// <summary>
        /// Play time in format : HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString4 { get; init; } //Source_Duration/String4

        /// <summary>
        /// Play time in format : HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString5 { get; init; } //Source_Duration/String5

        /// <summary>
        /// Source Duration of the first frame if it is longer than others, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SourceDurationFirstFrame { get; init; } //Source_Duration_FirstFrame

        /// <summary>
        /// Source Duration of the first frame if it is longer than others, in format : XXx YYy only, YYy omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString { get; init; } //Source_Duration_FirstFrame/String

        /// <summary>
        /// Source Duration of the first frame if it is longer than others, in format : HHh MMmn SSs MMMms, XX omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString1 { get; init; } //Source_Duration_FirstFrame/String1

        /// <summary>
        /// Source Duration of the first frame if it is longer than others, in format : XXx YYy only, YYy omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString2 { get; init; } //Source_Duration_FirstFrame/String2

        /// <summary>
        /// Source Duration of the first frame if it is longer than others, in format : HH:MM:SS.MMM
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString3 { get; init; } //Source_Duration_FirstFrame/String3

        /// <summary>
        /// Play time in format : HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString4 { get; init; } //Source_Duration_FirstFrame/String4

        /// <summary>
        /// Play time in format : HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString5 { get; init; } //Source_Duration_FirstFrame/String5

        /// <summary>
        /// Source Duration of the last frame if it is longer than others, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SourceDurationLastFrame { get; init; } //Source_Duration_LastFrame

        /// <summary>
        /// Source Duration of the last frame if it is longer than others, in format : XXx YYy only, YYy omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString { get; init; } //Source_Duration_LastFrame/String

        /// <summary>
        /// Source Duration of the last frame if it is longer than others, in format : HHh MMmn SSs MMMms, XX omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString1 { get; init; } //Source_Duration_LastFrame/String1

        /// <summary>
        /// Source Duration of the last frame if it is longer than others, in format : XXx YYy only, YYy omited if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString2 { get; init; } //Source_Duration_LastFrame/String2

        /// <summary>
        /// Source Duration of the last frame if it is longer than others, in format : HH:MM:SS.MMM
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString3 { get; init; } //Source_Duration_LastFrame/String3

        /// <summary>
        /// Play time in format : HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString4 { get; init; } //Source_Duration_LastFrame/String4

        /// <summary>
        /// Play time in format : HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationLastFrameString5 { get; init; } //Source_Duration_LastFrame/String5

        /// <summary>
        /// Bit rate mode (VBR, CBR)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateMode { get; init; } //BitRate_Mode

        /// <summary>
        /// Bit rate mode (Variable, Cconstant)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateModeString { get; init; } //BitRate_Mode/String

        /// <summary>
        /// Bit rate in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRate { get; init; } //BitRate

        /// <summary>
        /// Bit rate (with measurement)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateString { get; init; } //BitRate/String

        /// <summary>
        /// Minimum Bit rate in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRateMinimum { get; init; } //BitRate_Minimum

        /// <summary>
        /// Minimum Bit rate (with measurement)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateMinimumString { get; init; } //BitRate_Minimum/String

        /// <summary>
        /// Nominal Bit rate in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRateNominal { get; init; } //BitRate_Nominal

        /// <summary>
        /// Nominal Bit rate (with measurement)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateNominalString { get; init; } //BitRate_Nominal/String

        /// <summary>
        /// Maximum Bit rate in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRateMaximum { get; init; } //BitRate_Maximum

        /// <summary>
        /// Maximum Bit rate (with measurement)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateMaximumString { get; init; } //BitRate_Maximum/String

        /// <summary>
        /// Encoded (with forced padding) bit rate in bps, if some container padding is present
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRateEncoded { get; init; } //BitRate_Encoded

        /// <summary>
        /// Encoded (with forced padding) bit rate (with measurement), if some container padding is present
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateEncodedString { get; init; } //BitRate_Encoded/String

        /// <summary>
        /// Frames per second
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRate { get; init; } //FrameRate

        /// <summary>
        /// Frames per second (with measurement)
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
        /// Number of frames
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameCount { get; init; } //FrameCount

        /// <summary>
        /// Source Number of frames
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceFrameCount { get; init; } //Source_FrameCount

        /// <summary>
        /// Delay fixed in the stream (relative) IN MS
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? Delay { get; init; } //Delay

        /// <summary>
        /// Delay with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString { get; init; } //Delay/String

        /// <summary>
        /// Delay with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString1 { get; init; } //Delay/String1

        /// <summary>
        /// Delay with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString2 { get; init; } //Delay/String2

        /// <summary>
        /// Delay in format : HH:MM:SS.MMM
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString3 { get; init; } //Delay/String3

        /// <summary>
        /// Delay in format : HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString4 { get; init; } //Delay/String4

        /// <summary>
        /// Delay in format : HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString5 { get; init; } //Delay/String5

        /// <summary>
        /// Delay settings (in case of timecode for example)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySettings { get; init; } //Delay_Settings

        /// <summary>
        /// Delay drop frame
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayDropFrame { get; init; } //Delay_DropFrame

        /// <summary>
        /// Delay source (Container or Stream or empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySource { get; init; } //Delay_Source

        /// <summary>
        /// Delay source (Container or Stream or empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelaySourceString { get; init; } //Delay_Source/String

        /// <summary>
        /// Delay fixed in the raw stream (relative) IN MS
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? DelayOriginal { get; init; } //Delay_Original

        /// <summary>
        /// Delay with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString { get; init; } //Delay_Original/String

        /// <summary>
        /// Delay with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString1 { get; init; } //Delay_Original/String1

        /// <summary>
        /// Delay with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString2 { get; init; } //Delay_Original/String2

        /// <summary>
        /// Delay in format: HH:MM:SS.MMM
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString3 { get; init; } //Delay_Original/String3

        /// <summary>
        /// Delay in format: HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString4 { get; init; } //Delay_Original/String4

        /// <summary>
        /// Delay in format : HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalString5 { get; init; } //Delay_Original/String5

        /// <summary>
        /// Delay settings (in case of timecode for example)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalSettings { get; init; } //Delay_Original_Settings

        /// <summary>
        /// Delay drop frame info
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalDropFrame { get; init; } //Delay_Original_DropFrame

        /// <summary>
        /// Delay source (Stream or empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayOriginalSource { get; init; } //Delay_Original_Source

        /// <summary>
        /// Delay fixed in the stream (absolute / video)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? VideoDelay { get; init; } //Video_Delay

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString { get; init; } //Video_Delay/String

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString1 { get; init; } //Video_Delay/String1

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString2 { get; init; } //Video_Delay/String2

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString3 { get; init; } //Video_Delay/String3

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString4 { get; init; } //Video_Delay/String4

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string VideoDelayString5 { get; init; } //Video_Delay/String5

        /// <summary>
        /// TimeStamp fixed in the stream (relative) IN MS
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? TimeStampFirstFrame { get; init; } //TimeStamp_FirstFrame

        /// <summary>
        /// TimeStamp with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeStampFirstFrameString { get; init; } //TimeStamp_FirstFrame/String

        /// <summary>
        /// TimeStamp with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeStampFirstFrameString1 { get; init; } //TimeStamp_FirstFrame/String1

        /// <summary>
        /// TimeStamp with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeStampFirstFrameString2 { get; init; } //TimeStamp_FirstFrame/String2

        /// <summary>
        /// TimeStamp in format : HH:MM:SS.MMM
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeStampFirstFrameString3 { get; init; } //TimeStamp_FirstFrame/String3

        /// <summary>
        /// TimeStamp in format : HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeStampFirstFrameString4 { get; init; } //TimeStamp_FirstFrame/String4

        /// <summary>
        /// TimeStamp in format : HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeStampFirstFrameString5 { get; init; } //TimeStamp_FirstFrame/String5

        /// <summary>
        /// Time code in HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan TimeCodeFirstFrame { get; init; } //TimeCode_FirstFrame

        /// <summary>
        /// Time code of the last frame (excluding the duration of the last frame) in HH:MM:SS:FF, last colon replaced by semicolon for drop frame if available format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan TimeCodeLastFrame { get; init; } //TimeCode_LastFrame

        /// <summary>
        /// Delay drop frame
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeDropFrame { get; init; } //TimeCode_DropFrame

        /// <summary>
        /// Time code settings
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeSettings { get; init; } //TimeCode_Settings

        /// <summary>
        /// Time code is Stripped (only 1st time code, no discontinuity)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeStripped { get; init; } //TimeCode_Stripped

        /// <summary>
        /// Time code is Stripped (only 1st time code, no discontinuity)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeStrippedString { get; init; } //TimeCode_Stripped/String

        /// <summary>
        /// Time code source (Container, Stream, SystemScheme1, SDTI, ANC...)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TimeCodeSource { get; init; } //TimeCode_Source

        /// <summary>
        /// Streamsize in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamSize { get; init; } //StreamSize

        /// <summary>
        /// Streamsize in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString { get; init; } //StreamSize/String

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString1 { get; init; } //StreamSize/String1

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString2 { get; init; } //StreamSize/String2

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString3 { get; init; } //StreamSize/String3

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString4 { get; init; } //StreamSize/String4

        /// <summary>
        /// Streamsize in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeString5 { get; init; } //StreamSize/String5

        /// <summary>
        /// Stream size divided by file size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeProportion { get; init; } //StreamSize_Proportion

        /// <summary>
        /// StreamSize in bytes of hte stream after demux
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamSizeDemuxed { get; init; } //StreamSize_Demuxed

        /// <summary>
        /// StreamSize_Demuxed in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString { get; init; } //StreamSize_Demuxed/String

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString1 { get; init; } //StreamSize_Demuxed/String1

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString2 { get; init; } //StreamSize_Demuxed/String2

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString3 { get; init; } //StreamSize_Demuxed/String3

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString4 { get; init; } //StreamSize_Demuxed/String4

        /// <summary>
        /// StreamSize_Demuxed in with percentage value (note: theoritical value, not for real use)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeDemuxedString5 { get; init; } //StreamSize_Demuxed/String5

        /// <summary>
        /// Source Streamsize in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceStreamSize { get; init; } //Source_StreamSize

        /// <summary>
        /// Source Streamsize in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString { get; init; } //Source_StreamSize/String

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString1 { get; init; } //Source_StreamSize/String1

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString2 { get; init; } //Source_StreamSize/String2

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString3 { get; init; } //Source_StreamSize/String3

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString4 { get; init; } //Source_StreamSize/String4

        /// <summary>
        /// Source Streamsize in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString5 { get; init; } //Source_StreamSize/String5

        /// <summary>
        /// Source Stream size divided by file size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeProportion { get; init; } //Source_StreamSize_Proportion

        /// <summary>
        /// Encoded Streamsize in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamSizeEncoded { get; init; } //StreamSize_Encoded

        /// <summary>
        /// Encoded Streamsize in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString { get; init; } //StreamSize_Encoded/String

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString1 { get; init; } //StreamSize_Encoded/String1

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString2 { get; init; } //StreamSize_Encoded/String2

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString3 { get; init; } //StreamSize_Encoded/String3

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString4 { get; init; } //StreamSize_Encoded/String4

        /// <summary>
        /// Encoded Streamsize in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString5 { get; init; } //StreamSize_Encoded/String5

        /// <summary>
        /// Encoded Stream size divided by file size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedProportion { get; init; } //StreamSize_Encoded_Proportion

        /// <summary>
        /// Source Encoded Streamsize in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceStreamSizeEncoded { get; init; } //Source_StreamSize_Encoded

        /// <summary>
        /// Source Encoded Streamsize in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString { get; init; } //Source_StreamSize_Encoded/String

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString1 { get; init; } //Source_StreamSize_Encoded/String1

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString2 { get; init; } //Source_StreamSize_Encoded/String2

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString3 { get; init; } //Source_StreamSize_Encoded/String3

        /// <summary>
        /// 
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString4 { get; init; } //Source_StreamSize_Encoded/String4

        /// <summary>
        /// Source Encoded Streamsize in with percentage value
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString5 { get; init; } //Source_StreamSize_Encoded/String5

        /// <summary>
        /// Source Encoded Stream size divided by file size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedProportion { get; init; } //Source_StreamSize_Encoded_Proportion

        /// <summary>
        /// Name of this menu
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Title { get; init; } //Title

        /// <summary>
        /// Language (2-letter ISO 639-1 if exists, else 3-letter ISO 639-2, and with optional ISO 3166-1 country separated by a dash if available, e.g. en, en-us, zh-cn)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Language { get; init; } //Language

        /// <summary>
        /// Language (full)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString { get; init; } //Language/String

        /// <summary>
        /// Language (full)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString1 { get; init; } //Language/String1

        /// <summary>
        /// Language (2-letter ISO 639-1 if exists, else empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString2 { get; init; } //Language/String2

        /// <summary>
        /// Language (3-letter ISO 639-2 if exists, else empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString3 { get; init; } //Language/String3

        /// <summary>
        /// Language (2-letter ISO 639-1 if exists with optional ISO 3166-1 country separated by a dash if available, e.g. en, en-us, zh-cn, else empty)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageString4 { get; init; } //Language/String4

        /// <summary>
        /// More info about Language (e.g. Director's Comment)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string LanguageMore { get; init; } //Language_More

        /// <summary>
        /// Service kind, e.g. visually impaired, commentary, voice over
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceKind { get; init; } //ServiceKind

        /// <summary>
        /// Service kind (full)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ServiceKindString { get; init; } //ServiceKind/String

        /// <summary>
        /// Set if that track should not be used
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Disabled { get; init; } //Disabled

        /// <summary>
        /// Set if that track should not be used
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DisabledString { get; init; } //Disabled/String

        /// <summary>
        /// Set if that track should be used if no language found matches the user preference.
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Default { get; init; } //Default

        /// <summary>
        /// Set if that track should be used if no language found matches the user preference.
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DefaultString { get; init; } //Default/String

        /// <summary>
        /// Set if that track should be used if no language found matches the user preference.
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Forced { get; init; } //Forced

        /// <summary>
        /// Set if that track should be used if no language found matches the user preference.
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

    }
}

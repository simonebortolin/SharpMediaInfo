using System;
using System.Numerics;
using SharpMediaInfo.Types;

namespace SharpMediaInfo.Tracks
{
    public partial class TextTrack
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
        public double? Duration { get; init; } //Duration

        /// <summary>
        /// Play time of the stream in format XXx YYy, with YYy value omitted if zero (e.g. 1 h 40 min)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString { get; init; } //Duration/String

        /// <summary>
        /// Play time of the stream in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString1 { get; init; } //Duration/String1

        /// <summary>
        /// Play time of the stream in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString2 { get; init; } //Duration/String2

        /// <summary>
        /// Play time of the stream in format HH:MM:SS.mmm (e.g. 01:40:00.000)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString3 { get; init; } //Duration/String3

        /// <summary>
        /// Play time of the stream in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString4 { get; init; } //Duration/String4

        /// <summary>
        /// Play time  of the streamin format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationString5 { get; init; } //Duration/String5

        /// <summary>
        /// Play time from first display to last display, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationStart2end { get; init; } //Duration_Start2End

        /// <summary>
        /// Play time from first display to last display in format XXx YYy, with YYy value omitted if zero (e.g. 1 h 40 min)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStart2endString { get; init; } //Duration_Start2End/String

        /// <summary>
        /// Play time from first display to last display in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStart2endString1 { get; init; } //Duration_Start2End/String1

        /// <summary>
        /// Play time from first display to last display in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStart2endString2 { get; init; } //Duration_Start2End/String2

        /// <summary>
        /// Play time from first display to last display in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStart2endString3 { get; init; } //Duration_Start2End/String3

        /// <summary>
        /// Play time from first display to last display in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStart2endString4 { get; init; } //Duration_Start2End/String4

        /// <summary>
        /// Play time from first display to last display in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStart2endString5 { get; init; } //Duration_Start2End/String5

        /// <summary>
        /// Timestamp of first command, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationStartCommand { get; init; } //Duration_Start_Command

        /// <summary>
        /// Timestamp of first command in format XXx YYy, with YYy value omitted if zero (e.g. 1 h 40 min)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartCommandString { get; init; } //Duration_Start_Command/String

        /// <summary>
        /// Timestamp of first command in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartCommandString1 { get; init; } //Duration_Start_Command/String1

        /// <summary>
        /// Timestamp of first command in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartCommandString2 { get; init; } //Duration_Start_Command/String2

        /// <summary>
        /// Timestamp of first command in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartCommandString3 { get; init; } //Duration_Start_Command/String3

        /// <summary>
        /// Timestamp of first command in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartCommandString4 { get; init; } //Duration_Start_Command/String4

        /// <summary>
        /// Timestamp of first command in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartCommandString5 { get; init; } //Duration_Start_Command/String5

        /// <summary>
        /// Timestamp of first display, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationStart { get; init; } //Duration_Start

        /// <summary>
        /// Timestamp of first display in format XXx YYy, with YYy value omitted if zero (e.g. 1 h 40 min)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartString { get; init; } //Duration_Start/String

        /// <summary>
        /// Timestamp of first display in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartString1 { get; init; } //Duration_Start/String1

        /// <summary>
        /// Timestamp of first display in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartString2 { get; init; } //Duration_Start/String2

        /// <summary>
        /// Timestamp of first display in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartString3 { get; init; } //Duration_Start/String3

        /// <summary>
        /// Timestamp of first display in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartString4 { get; init; } //Duration_Start/String4

        /// <summary>
        /// Timestamp of first display in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationStartString5 { get; init; } //Duration_Start/String5

        /// <summary>
        /// Timestamp of after the last display, in s (ms for text output)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationEnd { get; init; } //Duration_End

        /// <summary>
        /// Timestamp of after the last display in format XXx YYy, with YYy value omitted if zero (e.g. 1 h 40 min)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndString { get; init; } //Duration_End/String

        /// <summary>
        /// Timestamp of after the last display in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndString1 { get; init; } //Duration_End/String1

        /// <summary>
        /// Timestamp of after the last display in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndString2 { get; init; } //Duration_End/String2

        /// <summary>
        /// Timestamp of after the last display in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndString3 { get; init; } //Duration_End/String3

        /// <summary>
        /// Timestamp of after the last display in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndString4 { get; init; } //Duration_End/String4

        /// <summary>
        /// Timestamp of after the last display in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndString5 { get; init; } //Duration_End/String5

        /// <summary>
        /// Timestamp of the last command, in s (ms for text output)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationEndCommand { get; init; } //Duration_End_Command

        /// <summary>
        /// Timestamp of the last command in format XXx YYy, with YYy value omitted if zero (e.g. 1 h 40 min)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndCommandString { get; init; } //Duration_End_Command/String

        /// <summary>
        /// Timestamp of the last command in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndCommandString1 { get; init; } //Duration_End_Command/String1

        /// <summary>
        /// Timestamp of the last command in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndCommandString2 { get; init; } //Duration_End_Command/String2

        /// <summary>
        /// PTimestamp of the last command in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndCommandString3 { get; init; } //Duration_End_Command/String3

        /// <summary>
        /// Timestamp of the last command in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndCommandString4 { get; init; } //Duration_End_Command/String4

        /// <summary>
        /// Timestamp of the last command in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationEndCommandString5 { get; init; } //Duration_End_Command/String5

        /// <summary>
        /// Duration of the first frame (if different than other frames), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationFirstFrame { get; init; } //Duration_FirstFrame

        /// <summary>
        /// Duration of the first frame (if different than other frames), in format XXx YYy, with YYy value omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationFirstFrameString { get; init; } //Duration_FirstFrame/String

        /// <summary>
        /// Duration of the first frame (if different than other frames), in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationFirstFrameString1 { get; init; } //Duration_FirstFrame/String1

        /// <summary>
        /// Duration of the first frame (if different than other frames), in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationFirstFrameString2 { get; init; } //Duration_FirstFrame/String2

        /// <summary>
        /// Duration of the first frame (if different than other frames), in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationFirstFrameString3 { get; init; } //Duration_FirstFrame/String3

        /// <summary>
        /// Duration of the first frame (if different than other frames), in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationFirstFrameString4 { get; init; } //Duration_FirstFrame/String4

        /// <summary>
        /// Duration of the first frame (if different than other frames), in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationFirstFrameString5 { get; init; } //Duration_FirstFrame/String5

        /// <summary>
        /// Duration of the last frame (if different than other frames), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? DurationLastFrame { get; init; } //Duration_LastFrame

        /// <summary>
        /// Duration of the last frame (if different than other frames), in format XXx YYy, with YYy value omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationLastFrameString { get; init; } //Duration_LastFrame/String

        /// <summary>
        /// Duration of the last frame (if different than other frames), in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationLastFrameString1 { get; init; } //Duration_LastFrame/String1

        /// <summary>
        /// Duration of the last frame (if different than other frames), in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationLastFrameString2 { get; init; } //Duration_LastFrame/String2

        /// <summary>
        /// Duration of the last frame (if different than other frames), in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationLastFrameString3 { get; init; } //Duration_LastFrame/String3

        /// <summary>
        /// Duration of the last frame (if different than other frames), in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationLastFrameString4 { get; init; } //Duration_LastFrame/String4

        /// <summary>
        /// Duration of the last frame (if different than other frames), in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationLastFrameString5 { get; init; } //Duration_LastFrame/String5

        /// <summary>
        /// Temporal coordinate system used for timestamps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DurationBase { get; init; } //Duration_Base

        /// <summary>
        /// Duration of content stored in the file (if different than duration), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SourceDuration { get; init; } //Source_Duration

        /// <summary>
        /// Duration of content stored in the file (if different than duration), in format XXx YYy, with YYy value omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString { get; init; } //Source_Duration/String

        /// <summary>
        /// Duration of content stored in the file (if different than duration), in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString1 { get; init; } //Source_Duration/String1

        /// <summary>
        /// Duration of content stored in the file (if different than duration), in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString2 { get; init; } //Source_Duration/String2

        /// <summary>
        /// Duration of content stored in the file (if different than duration), in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString3 { get; init; } //Source_Duration/String3

        /// <summary>
        /// Duration of content stored in the file (if different than duration), in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString4 { get; init; } //Source_Duration/String4

        /// <summary>
        /// Duration of content stored in the file (if different than duration), in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationString5 { get; init; } //Source_Duration/String5

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames),in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SourceDurationFirstFrame { get; init; } //Source_Duration_FirstFrame

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames),in format XXx YYy, with YYy value omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString { get; init; } //Source_Duration_FirstFrame/String

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames),in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString1 { get; init; } //Source_Duration_FirstFrame/String1

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames),in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString2 { get; init; } //Source_Duration_FirstFrame/String2

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames),in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString3 { get; init; } //Source_Duration_FirstFrame/String3

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames),in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString4 { get; init; } //Source_Duration_FirstFrame/String4

        /// <summary>
        /// Duration of the first frame of content stored in the file (if different than other frames),in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceDurationFirstFrameString5 { get; init; } //Source_Duration_FirstFrame/String5

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames),in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? SourceDurationLastFrame { get; init; } //Source_Duration_LastFrame

        /// <summary>
        /// Duration of the last frame of content stored in the file (if different than other frames),in format XXx YYy, with YYy value omitted if zero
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
        public double? BitRate { get; init; } //BitRate

        /// <summary>
        /// Bit rate of this stream, with measurement (e.g. 128 kb/s)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateString { get; init; } //BitRate/String

        /// <summary>
        /// Minimum bit rate of this stream, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRateMinimum { get; init; } //BitRate_Minimum

        /// <summary>
        /// Minimum bit rate of this stream, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateMinimumString { get; init; } //BitRate_Minimum/String

        /// <summary>
        /// Nominal bit rate of this stream, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRateNominal { get; init; } //BitRate_Nominal

        /// <summary>
        /// Nominal bit rate of this stream, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateNominalString { get; init; } //BitRate_Nominal/String

        /// <summary>
        /// Maximum bit rate of this stream, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRateMaximum { get; init; } //BitRate_Maximum

        /// <summary>
        /// Maximum bit rate of this stream, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateMaximumString { get; init; } //BitRate_Maximum/String

        /// <summary>
        /// Encoded bit rate (with forced padding), if container padding is present, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? BitRateEncoded { get; init; } //BitRate_Encoded

        /// <summary>
        /// Encoded bit rate (with forced padding), if container padding is present, in bps
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BitRateEncodedString { get; init; } //BitRate_Encoded/String

        /// <summary>
        /// "Width of frame (trimmed to ""clean aperture"" size if present) in characters"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Width { get; init; } //Width

        /// <summary>
        /// "Width of frame (trimmed to ""clean aperture"" size if present) in characters, presented in SI unit digit spacing style, with measurement"
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string WidthString { get; init; } //Width/String

        /// <summary>
        /// Height of frame (including aperture size if present) in characters
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? Height { get; init; } //Height

        /// <summary>
        /// Height of frame (including aperture size if present) in characters, present in SI unit digit spacing style, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HeightString { get; init; } //Height/String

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
        /// Frames per second, as float (e.g. 29.970)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRate { get; init; } //FrameRate

        /// <summary>
        /// Frames per second, with measurement (e.g. 29.970 (29970/1000) FPS)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateString { get; init; } //FrameRate/String

        /// <summary>
        /// Numerator for determined frames per second (e.g. 29970)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameRateNum { get; init; } //FrameRate_Num

        /// <summary>
        /// Denominator for determined frames per second (e.g. 1000)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameRateDen { get; init; } //FrameRate_Den

        /// <summary>
        /// Minimum frames per second (e.g. 25.000)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateMinimum { get; init; } //FrameRate_Minimum

        /// <summary>
        /// Minimum frames per second, with measurement (e.g. 25.000 FPS)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateMinimumString { get; init; } //FrameRate_Minimum/String

        /// <summary>
        /// Frames per second rounded to closest standard (e.g. 29.97)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateNominal { get; init; } //FrameRate_Nominal

        /// <summary>
        /// Frames per second rounded to closest standard, with measurement (e.g. 29.97 fps)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateNominalString { get; init; } //FrameRate_Nominal/String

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
        /// Frames per second
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateOriginal { get; init; } //FrameRate_Original

        /// <summary>
        /// Frames per second, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateOriginalString { get; init; } //FrameRate_Original/String

        /// <summary>
        /// Frames per second, numerator
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateOriginalNum { get; init; } //FrameRate_Original_Num

        /// <summary>
        /// Frames per second, denominator
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateOriginalDen { get; init; } //FrameRate_Original_Den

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
        public double? Delay { get; init; } //Delay

        /// <summary>
        /// Delay fixed in the stream (relative), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString { get; init; } //Delay/String

        /// <summary>
        /// Delay fixed in the stream (relative), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString1 { get; init; } //Delay/String1

        /// <summary>
        /// Delay fixed in the stream (relative), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString2 { get; init; } //Delay/String2

        /// <summary>
        /// Delay fixed in the stream (relative) in format HH:MM:SS.mmm, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString3 { get; init; } //Delay/String3

        /// <summary>
        /// Delay in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString4 { get; init; } //Delay/String4

        /// <summary>
        /// Delay in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string DelayString5 { get; init; } //Delay/String5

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
        /// Size of content stored in the file, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceStreamSize { get; init; } //Source_StreamSize

        /// <summary>
        /// Size of content stored in the file, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString { get; init; } //Source_StreamSize/String

        /// <summary>
        /// Size of content stored in the file, with measurement (measured in powers of 1024) rounded to the nearest integer (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString1 { get; init; } //Source_StreamSize/String1

        /// <summary>
        /// Size of content stored in the file, measurement (measured in powers of 1024) rounded to the two most significant digits (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString2 { get; init; } //Source_StreamSize/String2

        /// <summary>
        /// Size of content stored in the file, measurement (measured in powers of 1024) rounded to the three most significant digits (e.g. 10.5 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString3 { get; init; } //Source_StreamSize/String3

        /// <summary>
        /// Size of content stored in the file, measurement (measured in powers of 1024) rounded to the four most significant digits (e.g. 10.50 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString4 { get; init; } //Source_StreamSize/String4

        /// <summary>
        /// Size of content stored in the file, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeString5 { get; init; } //Source_StreamSize/String5

        /// <summary>
        /// Size of this stream divided by total file size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeProportion { get; init; } //Source_StreamSize_Proportion

        /// <summary>
        /// Size of this stream when encoded, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StreamSizeEncoded { get; init; } //StreamSize_Encoded

        /// <summary>
        /// Size of this stream when encoded, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString { get; init; } //StreamSize_Encoded/String

        /// <summary>
        /// Size of this stream when encoded, with measurement (measured in powers of 1024) rounded to the nearest integer (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString1 { get; init; } //StreamSize_Encoded/String1

        /// <summary>
        /// Size of this stream when encoded, measurement (measured in powers of 1024) rounded to the two most significant digits (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString2 { get; init; } //StreamSize_Encoded/String2

        /// <summary>
        /// Size of this stream when encoded, measurement (measured in powers of 1024) rounded to the three most significant digits (e.g. 10.5 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString3 { get; init; } //StreamSize_Encoded/String3

        /// <summary>
        /// Size of this stream when encoded, measurement (measured in powers of 1024) rounded to the four most significant digits (e.g. 10.50 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString4 { get; init; } //StreamSize_Encoded/String4

        /// <summary>
        /// Size of this stream when encoded, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedString5 { get; init; } //StreamSize_Encoded/String5

        /// <summary>
        /// Encoded Stream size divided by file size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string StreamSizeEncodedProportion { get; init; } //StreamSize_Encoded_Proportion

        /// <summary>
        /// Size of content stored in the file when encoded, in bytes
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceStreamSizeEncoded { get; init; } //Source_StreamSize_Encoded

        /// <summary>
        /// Size of content stored in the file when encoded, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString { get; init; } //Source_StreamSize_Encoded/String

        /// <summary>
        /// Size of content stored in the file when encoded, with measurement (measured in powers of 1024) rounded to the nearest integer (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString1 { get; init; } //Source_StreamSize_Encoded/String1

        /// <summary>
        /// Size of content stored in the file when encoded, measurement (measured in powers of 1024) rounded to the two most significant digits (e.g. 11 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString2 { get; init; } //Source_StreamSize_Encoded/String2

        /// <summary>
        /// Size of content stored in the file when encoded, measurement (measured in powers of 1024) rounded to the three most significant digits (e.g. 10.5 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString3 { get; init; } //Source_StreamSize_Encoded/String3

        /// <summary>
        /// Size of content stored in the file when encoded, measurement (measured in powers of 1024) rounded to the four most significant digits (e.g. 10.50 MiB)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString4 { get; init; } //Source_StreamSize_Encoded/String4

        /// <summary>
        /// Size of content stored in the file when encoded, with measurement (measured in powers of 1024) and percentage value (e.g. 10.5 MiB (98%))
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedString5 { get; init; } //Source_StreamSize_Encoded/String5

        /// <summary>
        /// Source Encoded Stream size divided by file size
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string SourceStreamSizeEncodedProportion { get; init; } //Source_StreamSize_Encoded_Proportion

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
        public double? EventsMinDuration { get; init; } //Events_MinDuration

        /// <summary>
        /// Minimum duration per event in format XXx YYy, with YYy value omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsMinDurationString { get; init; } //Events_MinDuration/String

        /// <summary>
        /// Minimum duration per event in format HHh MMmn SSs MMMms, with any fields omitted if zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsMinDurationString1 { get; init; } //Events_MinDuration/String1

        /// <summary>
        /// Minimum duration per event in format XXx YYy, with YYy omitted if value is zero
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsMinDurationString2 { get; init; } //Events_MinDuration/String2

        /// <summary>
        /// Minimum duration per event in format HH:MM:SS.mmm
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsMinDurationString3 { get; init; } //Events_MinDuration/String3

        /// <summary>
        /// Minimum duration per event in format HH:MM:SS:FF, with last colon replaced by semicolon for drop frame if available
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsMinDurationString4 { get; init; } //Events_MinDuration/String4

        /// <summary>
        /// Minimum duration per event in format HH:MM:SS.mmm (HH:MM:SS:FF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string EventsMinDurationString5 { get; init; } //Events_MinDuration/String5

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

    }
}

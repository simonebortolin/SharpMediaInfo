using System;
using System.Numerics;
using SharpMediaInfo.Tracks;
using SharpMediaInfo.Native;
using SharpMediaInfo.Native.Enum;
using SharpMediaInfo.Types;

namespace SharpMediaInfo
{
  partial class MediaInfoBuilder
  {
    [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    private OtherTrack PopulateOtherTrack(IMediaInfoNative mediaInfoNative, int index)
    {
      return new OtherTrack
      {
        StreamCount = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamCount")),
        StreamKind = mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamKind"),
        StreamKindString = mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamKind/String"),
        StreamKindID = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamKindID")),
        StreamKindPos = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamKindPos")),
        StreamOrder = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamOrder")),
        FirstPacketOrder = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "FirstPacketOrder")),
        ID = mediaInfoNative.GetParameter(StreamKind.Other,index, "ID"),
        IDString = mediaInfoNative.GetParameter(StreamKind.Other,index, "ID/String"),
        OriginalSourceMediumID = mediaInfoNative.GetParameter(StreamKind.Other,index, "OriginalSourceMedium_ID"),
        OriginalSourceMediumIDString = mediaInfoNative.GetParameter(StreamKind.Other,index, "OriginalSourceMedium_ID/String"),
        UniqueID = mediaInfoNative.GetParameter(StreamKind.Other,index, "UniqueID"),
        UniqueIDString = mediaInfoNative.GetParameter(StreamKind.Other,index, "UniqueID/String"),
        MenuID = mediaInfoNative.GetParameter(StreamKind.Other,index, "MenuID"),
        MenuIDString = mediaInfoNative.GetParameter(StreamKind.Other,index, "MenuID/String"),
        Type = mediaInfoNative.GetParameter(StreamKind.Other,index, "Type"),
        Format = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format"),
        FormatString = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format/String"),
        FormatInfo = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format/Info"),
        FormatUrl = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format/Url"),
        FormatCommercial = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format_Commercial"),
        FormatCommercialIfAny = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format_Commercial_IfAny"),
        FormatVersion = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format_Version"),
        FormatProfile = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format_Profile"),
        FormatCompression = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format_Compression"),
        FormatSettings = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format_Settings"),
        FormatSettingsWrapping = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format_Settings_Wrapping"),
        FormatAdditionalFeatures = mediaInfoNative.GetParameter(StreamKind.Other,index, "Format_AdditionalFeatures"),
        MuxingMode = mediaInfoNative.GetParameter(StreamKind.Other,index, "MuxingMode"),
        MuxingModeMoreInfo = mediaInfoNative.GetParameter(StreamKind.Other,index, "MuxingMode_MoreInfo"),
        CodecID = mediaInfoNative.GetParameter(StreamKind.Other,index, "CodecID"),
        CodecIDString = mediaInfoNative.GetParameter(StreamKind.Other,index, "CodecID/String"),
        CodecIDInfo = mediaInfoNative.GetParameter(StreamKind.Other,index, "CodecID/Info"),
        CodecIDHint = mediaInfoNative.GetParameter(StreamKind.Other,index, "CodecID/Hint"),
        CodecIDUrl = mediaInfoNative.GetParameter(StreamKind.Other,index, "CodecID/Url"),
        CodecIDDescription = mediaInfoNative.GetParameter(StreamKind.Other,index, "CodecID_Description"),
        Duration = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "Duration")),
        SourceDuration = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "Source_Duration")),
        SourceDurationFirstFrame = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "Source_Duration_FirstFrame")),
        SourceDurationLastFrame = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "Source_Duration_LastFrame")),
        BitRate = GetBitRateValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "BitRate")),
        BitRateMinimum = GetBitRateValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "BitRate_Minimum")),
        BitRateNominal = GetBitRateValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "BitRate_Nominal")),
        BitRateMaximum = GetBitRateValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "BitRate_Maximum")),
        BitRateEncoded = GetBitRateValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "BitRate_Encoded")),
        FrameCount = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "FrameCount")),
        SourceFrameCount = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "Source_FrameCount")),
        Delay = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "Delay")),
        DelayOriginal = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "Delay_Original")),
        VideoDelay = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "Video_Delay")),
        TimeStampFirstFrame = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "TimeStamp_FirstFrame")),
        StreamSizeDemuxed = GetByteSizeValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamSize_Demuxed")),
        Title = mediaInfoNative.GetParameter(StreamKind.Other,index, "Title"),
        Language = GetLanguageValue(mediaInfoNative.GetParameter(StreamKind.Other,index, "Language")),
        LanguageMore = mediaInfoNative.GetParameter(StreamKind.Other,index, "Language_More"),
        ServiceKind = mediaInfoNative.GetParameter(StreamKind.Other,index, "ServiceKind"),
        ServiceKindString = mediaInfoNative.GetParameter(StreamKind.Other,index, "ServiceKind/String"),
        Disabled = mediaInfoNative.GetParameter(StreamKind.Other,index, "Disabled"),
        DisabledString = mediaInfoNative.GetParameter(StreamKind.Other,index, "Disabled/String"),
        Default = mediaInfoNative.GetParameter(StreamKind.Other,index, "Default"),
        DefaultString = mediaInfoNative.GetParameter(StreamKind.Other,index, "Default/String"),
        Forced = mediaInfoNative.GetParameter(StreamKind.Other,index, "Forced"),
        ForcedString = mediaInfoNative.GetParameter(StreamKind.Other,index, "Forced/String"),
        AlternateGroup = mediaInfoNative.GetParameter(StreamKind.Other,index, "AlternateGroup"),
        AlternateGroupString = mediaInfoNative.GetParameter(StreamKind.Other,index, "AlternateGroup/String"),
        FrameRate = GetFrameRateValueNullable(
          GetDoubleValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "FrameRate")),
          GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "FrameRate_Num")),
          GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "FrameRate_Den"))
        ),
        StreamSize = GetByteSizeValue(
          GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamSize")),
          GetDoubleValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamSize_Proportion"))
        ),
        SourceStreamSize = GetByteSizeValue(
          GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "Source_StreamSize")),
          GetDoubleValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "Source_StreamSize_Proportion"))
        ),
        StreamSizeEncoded = GetByteSizeValue(
          GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamSize_Encoded")),
          GetDoubleValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "StreamSize_Encoded_Proportion"))
        ),
        SourceStreamSizeEncoded = GetByteSizeValue(
          GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "Source_StreamSize_Encoded")),
          GetDoubleValueNullable(mediaInfoNative.GetParameter(StreamKind.Other,index, "Source_StreamSize_Encoded_Proportion"))
        ),
      };
    }
  }
}

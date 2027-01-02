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
    private MenuTrack PopulateMenuTrack(IMediaInfoNative mediaInfoNative, int index)
    {
      return new MenuTrack
      {
        StreamCount = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "StreamCount")),
        StreamKind = mediaInfoNative.GetParameter(StreamKind.Menu,index, "StreamKind"),
        StreamKindString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "StreamKind/String"),
        StreamKindID = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "StreamKindID")),
        StreamKindPos = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "StreamKindPos")),
        StreamOrder = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "StreamOrder")),
        FirstPacketOrder = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "FirstPacketOrder")),
        ID = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ID"),
        IDString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ID/String"),
        OriginalSourceMediumID = mediaInfoNative.GetParameter(StreamKind.Menu,index, "OriginalSourceMedium_ID"),
        OriginalSourceMediumIDString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "OriginalSourceMedium_ID/String"),
        UniqueID = mediaInfoNative.GetParameter(StreamKind.Menu,index, "UniqueID"),
        UniqueIDString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "UniqueID/String"),
        MenuID = mediaInfoNative.GetParameter(StreamKind.Menu,index, "MenuID"),
        MenuIDString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "MenuID/String"),
        Format = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format"),
        FormatString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format/String"),
        FormatInfo = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format/Info"),
        FormatUrl = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format/Url"),
        FormatCommercial = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format_Commercial"),
        FormatCommercialIfAny = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format_Commercial_IfAny"),
        FormatVersion = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format_Version"),
        FormatProfile = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format_Profile"),
        FormatCompression = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format_Compression"),
        FormatSettings = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format_Settings"),
        FormatAdditionalFeatures = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Format_AdditionalFeatures"),
        CodecID = mediaInfoNative.GetParameter(StreamKind.Menu,index, "CodecID"),
        CodecIDString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "CodecID/String"),
        CodecIDInfo = mediaInfoNative.GetParameter(StreamKind.Menu,index, "CodecID/Info"),
        CodecIDHint = mediaInfoNative.GetParameter(StreamKind.Menu,index, "CodecID/Hint"),
        CodecIDUrl = mediaInfoNative.GetParameter(StreamKind.Menu,index, "CodecID/Url"),
        CodecIDDescription = mediaInfoNative.GetParameter(StreamKind.Menu,index, "CodecID_Description"),
        Duration = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Menu,index, "Duration")),
        DurationStart = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Duration_Start"),
        DurationEnd = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Duration_End"),
        Delay = GetTimeSpanValue(mediaInfoNative.GetParameter(StreamKind.Menu,index, "Delay")),
        DelaySettings = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Delay_Settings"),
        DelayDropFrame = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Delay_DropFrame"),
        DelaySource = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Delay_Source"),
        FrameRateMode = mediaInfoNative.GetParameter(StreamKind.Menu,index, "FrameRate_Mode"),
        FrameRateModeString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "FrameRate_Mode/String"),
        FrameCount = GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "FrameCount")),
        ListStreamKind = mediaInfoNative.GetParameter(StreamKind.Menu,index, "List_StreamKind"),
        ListStreamPos = mediaInfoNative.GetParameter(StreamKind.Menu,index, "List_StreamPos"),
        List = mediaInfoNative.GetParameter(StreamKind.Menu,index, "List"),
        Title = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Title"),
        Language = GetLanguageValue(mediaInfoNative.GetParameter(StreamKind.Menu,index, "Language")),
        LanguageMore = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Language_More"),
        ServiceKind = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ServiceKind"),
        ServiceKindString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ServiceKind/String"),
        ServiceName = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ServiceName"),
        ServiceChannel = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ServiceChannel"),
        ServiceUrl = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Service/Url"),
        ServiceProvider = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ServiceProvider"),
        ServiceProviderUrl = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ServiceProvider/Url"),
        ServiceType = mediaInfoNative.GetParameter(StreamKind.Menu,index, "ServiceType"),
        NetworkName = mediaInfoNative.GetParameter(StreamKind.Menu,index, "NetworkName"),
        OriginalNetworkName = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Original/NetworkName"),
        Countries = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Countries"),
        TimeZones = mediaInfoNative.GetParameter(StreamKind.Menu,index, "TimeZones"),
        LawRating = mediaInfoNative.GetParameter(StreamKind.Menu,index, "LawRating"),
        LawRatingReason = mediaInfoNative.GetParameter(StreamKind.Menu,index, "LawRating_Reason"),
        Disabled = GetBoolValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "Disabled")),
        DisabledString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Disabled/String"),
        Default = GetBoolValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "Default")),
        DefaultString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Default/String"),
        Forced = GetBoolValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "Forced")),
        ForcedString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "Forced/String"),
        AlternateGroup = mediaInfoNative.GetParameter(StreamKind.Menu,index, "AlternateGroup"),
        AlternateGroupString = mediaInfoNative.GetParameter(StreamKind.Menu,index, "AlternateGroup/String"),
        ChaptersPosBegin = GetIntValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "Chapters_Pos_Begin")),
        ChaptersPosEnd = GetIntValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "Chapters_Pos_End")),
        FrameRate = GetFrameRateValueNullable(
          GetDoubleValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "FrameRate")),
          GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "FrameRate_Num")),
          GetLongValueNullable(mediaInfoNative.GetParameter(StreamKind.Menu,index, "FrameRate_Den"))
        ),
      };
    }
  }
}

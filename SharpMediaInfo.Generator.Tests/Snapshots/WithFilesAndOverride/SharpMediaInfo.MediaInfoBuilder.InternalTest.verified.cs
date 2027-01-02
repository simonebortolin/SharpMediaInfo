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
    private InternalTestTrack PopulateInternalTestTrack(IMediaInfoNative mediaInfoNative, int index)
    {
      return new InternalTestTrack
      {
        MinusTwoD = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "-2D"),
        BitsPixelFrame = GetDoubleValue(mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "Bits-(Pixel*Frame)")),
         = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, ""),
        ThreeD = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "3D"),
        FourD = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "4D"),
        FiveD = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "5D"),
        TenBit = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "10bit"),
        OneHundredBit = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "100bit"),
        N1000Bit = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "1000bit"),
        NinetynineBit = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "99bit"),
        FiveDotOne = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "5.1"),
        TwoDotOne = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "2.1"),
        TwoDotOneDotThree = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "2.1.3"),
        MinusFiveDotOneMinus = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "-5.-1"),
        MinusTwoDotOneMinus = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "-2.-1"),
        MinusTwoDotOneMinusDotThreeMinus = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "-2.-1.-3"),
        DateTime = GetDateTimeOffsetValueNullable(mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "DateTime")),
        Base64 = mediaInfoNative.GetParameter(StreamKind.InternalTest,index, "BASE64"),
      };
    }
  }
}

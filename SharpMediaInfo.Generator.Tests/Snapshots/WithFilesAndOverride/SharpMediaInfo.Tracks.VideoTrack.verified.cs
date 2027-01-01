using System;
using System.Numerics;
using SharpMediaInfo.Types;

namespace SharpMediaInfo.Tracks
{
    public partial class VideoTrack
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
        /// Level of the Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatLevel { get; init; } //Format_Level

        /// <summary>
        /// Tier of the Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatTier { get; init; } //Format_Tier

        /// <summary>
        /// Compression method used
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatCompression { get; init; } //Format_Compression

        /// <summary>
        /// Features from the format that are required to fully support the file content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatAdditionalFeatures { get; init; } //Format_AdditionalFeatures

        /// <summary>
        /// Profile of the base stream for Multiview Video Coding
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MultiViewBaseProfile { get; init; } //MultiView_BaseProfile

        /// <summary>
        /// View count for Multiview Video Coding
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MultiViewCount { get; init; } //MultiView_Count

        /// <summary>
        /// How views are muxed in the container for Multiview Video Coding
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MultiViewLayout { get; init; } //MultiView_Layout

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
        /// Compression format of HDR Format
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string HDRFormatCompression { get; init; } //HDR_Format_Compression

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
        /// Whether BVOP settings are required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsBVOP { get; init; } //Format_Settings_BVOP

        /// <summary>
        /// Whether BVOP settings are required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsBVOPString { get; init; } //Format_Settings_BVOP/String

        /// <summary>
        /// Whether Quarter-pixel motion settings are required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsQpel { get; init; } //Format_Settings_QPel

        /// <summary>
        /// Whether Quarter-pixel motion settings are required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsQpelString { get; init; } //Format_Settings_QPel/String

        /// <summary>
        /// Whether Global Motion Compensation settings are required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FormatSettingsGMC { get; init; } //Format_Settings_GMC

        /// <summary>
        /// Whether Global Motion Compensation settings are required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsGMCString { get; init; } //Format_Settings_GMC/String

        /// <summary>
        /// Whether Matrix settings are required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsMatrix { get; init; } //Format_Settings_Matrix

        /// <summary>
        /// Whether Matrix settings are required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsMatrixString { get; init; } //Format_Settings_Matrix/String

        /// <summary>
        /// Matrix data, in base64-encoded binary format. Order: intra, non-intra, gray intra, gray non-intra
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsMatrixData { get; init; } //Format_Settings_Matrix_Data

        /// <summary>
        /// Whether CABAC support is required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsCABAC { get; init; } //Format_Settings_CABAC

        /// <summary>
        /// Whether CABAC support is  required for decoding MPEG (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsCABACString { get; init; } //Format_Settings_CABAC/String

        /// <summary>
        /// Whether reference frames settings are required for decoding AVC (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FormatSettingsRefFrames { get; init; } //Format_Settings_RefFrames

        /// <summary>
        /// Whether reference frames settings are required for decoding AVC (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsRefFramesString { get; init; } //Format_Settings_RefFrames/String

        /// <summary>
        /// Pulldown method (for film transferred to video)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsPulldown { get; init; } //Format_Settings_Pulldown

        /// <summary>
        /// Order of bytes required for decoding (Big, Little)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsEndianness { get; init; } //Format_Settings_Endianness

        /// <summary>
        /// Data packing method used in DPX frames (e.g. Packed, Filled A, Filled B)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsPacking { get; init; } //Format_Settings_Packing

        /// <summary>
        /// Frame mode for decoding (e.g. Frame doubling, Frame tripling)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsFrameMode { get; init; } //Format_Settings_FrameMode

        /// <summary>
        /// GOP method set for format (e.g. N=1, Variable)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsGOP { get; init; } //Format_Settings_GOP

        /// <summary>
        /// Picture structure method set for format (e.g. Frame, Field)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsPictureStructure { get; init; } //Format_Settings_PictureStructure

        /// <summary>
        /// Wrapping mode set for format (e.g. Frame, Clip)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsWrapping { get; init; } //Format_Settings_Wrapping

        /// <summary>
        /// Numer of slices per frame
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FormatSettingsSliceCount { get; init; } //Format_Settings_SliceCount

        /// <summary>
        /// Numer of slices per frame
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FormatSettingsSliceCountString { get; init; } //Format_Settings_SliceCount/String

        /// <summary>
        /// Internet Media Type a.k.a. MIME Type, Content-Type
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string InternetMediaType { get; init; } //InternetMediaType

        /// <summary>
        /// How this file is muxed in the container (e.g. Muxed in Video #1)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MuxingMode { get; init; } //MuxingMode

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
        /// Play time of the stream, in s (ms for text output)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan? Duration { get; init; } //Duration

        /// <summary>
        /// Duration of the first frame (if different than other frames), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan? DurationFirstFrame { get; init; } //Duration_FirstFrame

        /// <summary>
        /// Duration of the last frame (if different than other frames), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan? DurationLastFrame { get; init; } //Duration_LastFrame

        /// <summary>
        /// Duration of the file, of content stored in the file, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan? SourceDuration { get; init; } //Source_Duration

        /// <summary>
        /// Duration of the first frame, of content stored in the file, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan? SourceDurationFirstFrame { get; init; } //Source_Duration_FirstFrame

        /// <summary>
        /// Duration of the last frame, of content stored in the file, in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan? SourceDurationLastFrame { get; init; } //Source_Duration_LastFrame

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
        /// Width of frame (trimmed to clean aperture size if present) in pixels, as integer (e.g. 1920)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? Width { get; init; } //Width

        /// <summary>
        /// Offset between original width and displayed width, in pixels
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? WidthOffset { get; init; } //Width_Offset

        /// <summary>
        /// Width of frame (not including aperture size if present) in pixels, presented as integer (e.g. 1920)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? WidthOriginal { get; init; } //Width_Original

        /// <summary>
        /// Width of frame (trimmed to clean aperture size if present) in pixels, presented as integer (e.g. 1920)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? WidthCleanAperture { get; init; } //Width_CleanAperture

        /// <summary>
        /// Height of frame (including aperture size if present) in pixels, presented as integer (e.g. 1080)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? Height { get; init; } //Height

        /// <summary>
        /// Offset between original height and displayed height, in pixels
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? HeightOffset { get; init; } //Height_Offset

        /// <summary>
        /// Height of frame (not including aperture size if present) in pixels, presented as integer (e.g. 1080)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? HeightOriginal { get; init; } //Height_Original

        /// <summary>
        /// Height of frame (trimmed to clean aperture size if present) in pixels, presented as integer (e.g. 1080)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? HeightCleanAperture { get; init; } //Height_CleanAperture

        /// <summary>
        /// Width of frame, considering data stored in the codec
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StoredWidth { get; init; } //Stored_Width

        /// <summary>
        /// Height of frame, considering data stored in the codec
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? StoredHeight { get; init; } //Stored_Height

        /// <summary>
        /// Width of frame, from data derived from video stream
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SampledWidth { get; init; } //Sampled_Width

        /// <summary>
        /// Height of frame, from data derived from video stream
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SampledHeight { get; init; } //Sampled_Height

        /// <summary>
        /// Width of a pixel as compared to the height (e.g. 1.422)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public AspectRatio PixelAspectRatio { get; init; } //PixelAspectRatio

        /// <summary>
        /// Width of a pixel as compared to the height (e.g. 1.422). This field is only shown if the container and codec values are different
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public AspectRatio PixelAspectRatioOriginal { get; init; } //PixelAspectRatio_Original

        /// <summary>
        /// Width of a pixel as compared to the height, considering clean aperture dimensions (e.g. 1.422). This field is only shown if the values are different
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public AspectRatio PixelAspectRatioCleanAperture { get; init; } //PixelAspectRatio_CleanAperture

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
        /// The proportional relationship between the width and height of a frame, considering clean aperture dimensions (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public AspectRatio DisplayAspectRatioCleanAperture { get; init; } //DisplayAspectRatio_CleanAperture

        /// <summary>
        /// Active Format Description, as value code (e.g. 001)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ActiveFormatDescription { get; init; } //ActiveFormatDescription

        /// <summary>
        /// Active Format Description, as text (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ActiveFormatDescriptionString { get; init; } //ActiveFormatDescription/String

        /// <summary>
        /// Muxing mode used for Active Format Description (AFD value). Options are A/53 (for Raw) or SMPTE ST 2016-3 (for Ancillary)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ActiveFormatDescriptionMuxingMode { get; init; } //ActiveFormatDescription_MuxingMode

        /// <summary>
        /// Width of frame, not considering black bars
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? ActiveWidth { get; init; } //Active_Width

        /// <summary>
        /// Height of frame, not considering black bars
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? ActiveHeight { get; init; } //Active_Height

        /// <summary>
        /// The proportional relationship between the active width and active height of a frame (e.g. 4:3)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public AspectRatio ActiveDisplayAspectRatio { get; init; } //Active_DisplayAspectRatio

        /// <summary>
        /// Rotation of video, derived from track header data, in degrees
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public int? Rotation { get; init; } //Rotation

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
        /// Original frame rate mode, as acronym (e.g. CFR, VFR)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateModeOriginal { get; init; } //FrameRate_Mode_Original

        /// <summary>
        /// Original frame rate mode, as word (Constant, Variable)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FrameRateModeOriginalString { get; init; } //FrameRate_Mode_Original/String

        /// <summary>
        /// Minimum frames per second (e.g. 25.000)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateMinimum { get; init; } //FrameRate_Minimum

        /// <summary>
        /// Frames per second rounded to closest standard (e.g. 24.98)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateNominal { get; init; } //FrameRate_Nominal

        /// <summary>
        /// Maximum frames per second
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateMaximum { get; init; } //FrameRate_Maximum

        /// <summary>
        /// Real (capture) frames per second
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double? FrameRateReal { get; init; } //FrameRate_Real

        /// <summary>
        /// Numer of frames
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? FrameCount { get; init; } //FrameCount

        /// <summary>
        /// Number of frames according to media header (media/stts atom) data
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public long? SourceFrameCount { get; init; } //Source_FrameCount

        /// <summary>
        /// Either the NTSC or PAL color encoding system, as stored in the content
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Standard { get; init; } //Standard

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
        /// Ratio of chroma to luma in encoded image (e.g. 4:2:2)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ChromaSubsamplingString { get; init; } //ChromaSubsampling/String

        /// <summary>
        /// Position type of chroma subsampling
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ChromaSubsamplingPosition { get; init; } //ChromaSubsampling_Position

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
        /// Way in which lines of video are displayed (e.g. Progressive)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanType { get; init; } //ScanType

        /// <summary>
        /// Way in which lines of video are displayed (e.g. Progressive)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanTypeString { get; init; } //ScanType/String

        /// <summary>
        /// Way in which lines of video are encoded (e.g. Progressive)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanTypeOriginal { get; init; } //ScanType_Original

        /// <summary>
        /// Way in which lines of video are encoded (e.g. Progressive)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanTypeOriginalString { get; init; } //ScanType_Original/String

        /// <summary>
        /// Whether the video's ScanType is stored with fields separated or interleaved
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanTypeStoreMethod { get; init; } //ScanType_StoreMethod

        /// <summary>
        /// Count of fields per container block
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanTypeStoreMethodFieldsPerBlock { get; init; } //ScanType_StoreMethod_FieldsPerBlock

        /// <summary>
        /// Whether the video's ScanType is stored with fields separated or interleaved
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanTypeStoreMethodString { get; init; } //ScanType_StoreMethod/String

        /// <summary>
        /// Order in which lines are encoded, as acronym (e.g. TFF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanOrder { get; init; } //ScanOrder

        /// <summary>
        /// Order in which lines are encoded, as acronym (e.g. TFF)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanOrderString { get; init; } //ScanOrder/String

        /// <summary>
        /// Stored ScanOrder, displayed when the stored order is not same as the display order
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanOrderStored { get; init; } //ScanOrder_Stored

        /// <summary>
        /// Stored ScanOrder, displayed when the stored order is not same as the display order
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanOrderStoredString { get; init; } //ScanOrder_Stored/String

        /// <summary>
        /// Field is set to Yes when display and stored orders are inverted
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanOrderStoredDisplayedInverted { get; init; } //ScanOrder_StoredDisplayedInverted

        /// <summary>
        /// Whether the video's ScanType is stored with fields separated or interleaved
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanOrderOriginal { get; init; } //ScanOrder_Original

        /// <summary>
        /// Whether the video's ScanType is stored with fields separated or interleaved
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ScanOrderOriginalString { get; init; } //ScanOrder_Original/String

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
        /// Bits divided by Pixel multiplied by Frame
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double BitsPixelFrame { get; init; } //Bits-(Pixel*Frame)

        /// <summary>
        /// Delay fixed in the stream (relative), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan? Delay { get; init; } //Delay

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
        public TimeSpan? DelayOriginal { get; init; } //Delay_Original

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
        /// Timestamp fixed in the stream (relative), in ms
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public TimeSpan TimeStampFirstFrame { get; init; } //TimeStamp_FirstFrame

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
        /// Time code information about Open/Closed GOP
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string GopOpenClosed { get; init; } //Gop_OpenClosed

        /// <summary>
        /// Time code information about Open/Closed GOP
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string GopOpenClosedString { get; init; } //Gop_OpenClosed/String

        /// <summary>
        /// Time code information about Open/Closed of first frame if GOP is Open for the other GOPs
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string GopOpenClosedFirstFrame { get; init; } //Gop_OpenClosed_FirstFrame

        /// <summary>
        /// Time code information about Open/Closed of first frame if GOP is Open for the other GOPs
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string GopOpenClosedFirstFrameString { get; init; } //Gop_OpenClosed_FirstFrame/String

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
        public Language LanguageMore { get; init; } //Language_More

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
        /// Flag set if this stream should be used if no language found matches the user preference (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public bool? Default { get; init; } //Default

        /// <summary>
        /// Flag set if this stream should be used regardless of user preferences, often used for sparse subtitle dialogue in an otherwise unsubtitled movie (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public bool? Forced { get; init; } //Forced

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
        /// The minimum size of the buffer needed to decode the sequence
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string BufferSize { get; init; } //BufferSize

        /// <summary>
        /// Presence of color description (Yes, No)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public bool? ColourDescriptionPresent { get; init; } //colour_description_present

        /// <summary>
        /// Presence of colour description (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public bool? ColourDescriptionPresentSource { get; init; } //colour_description_present_Source

        /// <summary>
        /// Presence of colour description (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public bool? ColourDescriptionPresentOriginal { get; init; } //colour_description_present_Original

        /// <summary>
        /// Presence of colour description (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public bool? ColourDescriptionPresentOriginalSource { get; init; } //colour_description_present_Original_Source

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
        public string MaximumContentLightLevel { get; init; } //MaxCLL

        /// <summary>
        /// Maximum content light level, with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxCLLString { get; init; } //MaxCLL/String

        /// <summary>
        /// Maximum content light level (source)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaximumContentLightLevelSource { get; init; } //MaxCLL_Source

        /// <summary>
        /// Maximum content light level (if incoherencies), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaximumContentLightLevelOriginal { get; init; } //MaxCLL_Original

        /// <summary>
        /// Maximum content light level (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxCLLOriginalString { get; init; } //MaxCLL_Original/String

        /// <summary>
        /// Maximum content light level (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaximumContentLightLevelOriginalSource { get; init; } //MaxCLL_Original_Source

        /// <summary>
        /// Maximum frame average light level
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaximumFrameAverageLightLevel { get; init; } //MaxFALL

        /// <summary>
        /// Maximum frame average light level
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxFALLString { get; init; } //MaxFALL/String

        /// <summary>
        /// Maximum frame average light level (source), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaximumFrameAverageLightLevelSource { get; init; } //MaxFALL_Source

        /// <summary>
        /// Maximum frame average light level (if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaximumFrameAverageLightLevelOriginal { get; init; } //MaxFALL_Original

        /// <summary>
        /// Maximum frame average light level (if incoherencies), with measurement
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaxFALLOriginalString { get; init; } //MaxFALL_Original/String

        /// <summary>
        /// Maximum frame average light level (source if incoherencies)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MaximumFrameAverageLightLevelOriginalSource { get; init; } //MaxFALL_Original_Source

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
        public FrameRate? FrameRateOriginal { get; init; } //FrameRate_Original+FrameRate_Original_Num+FrameRate_Original_Den

    }
}

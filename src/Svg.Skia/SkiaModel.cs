#if !USE_SKIASHARP
using System;
using System.Collections.Generic;
using ShimSkiaSharp;
using SKCanvas = SkiaSharp.SKCanvas;

namespace Svg.Skia;

public class SkiaModel
{
    public SKSvgSettings Settings { get; }

    public SkiaModel(SKSvgSettings settings)
    {
        Settings = settings;
    }

    public SkiaSharp.SKPoint ToSKPoint(SKPoint point)
    {
        return new(point.X, point.Y);
    }

    public SkiaSharp.SKPoint3 ToSKPoint3(SKPoint3 point3)
    {
        return new(point3.X, point3.Y, point3.Z);
    }

    public SkiaSharp.SKPoint[] ToSKPoints(IList<SKPoint> points)
    {
        var skPoints = new SkiaSharp.SKPoint[points.Count];

        for (var i = 0; i < points.Count; i++)
        {
            skPoints[i] = ToSKPoint(points[i]);
        }

        return skPoints;
    }

    public SkiaSharp.SKPointI ToSKPointI(SKPointI pointI)
    {
        return new(pointI.X, pointI.Y);
    }

    public SkiaSharp.SKSize ToSKSize(SKSize size)
    {
        return new(size.Width, size.Height);
    }

    public SkiaSharp.SKSizeI ToSKSizeI(SKSizeI sizeI)
    {
        return new(sizeI.Width, sizeI.Height);
    }

    public SkiaSharp.SKRect ToSKRect(SKRect rect)
    {
        return new(rect.Left, rect.Top, rect.Right, rect.Bottom);
    }

    public SkiaSharp.SKMatrix ToSKMatrix(SKMatrix matrix)
    {
        return new(
            matrix.ScaleX,
            matrix.SkewX,
            matrix.TransX,
            matrix.SkewY,
            matrix.ScaleY,
            matrix.TransY,
            matrix.Persp0,
            matrix.Persp1,
            matrix.Persp2);
    }

    public SkiaSharp.SKImage ToSKImage(SKImage image)
    {
        return SkiaSharp.SKImage.FromEncodedData(image.Data);
    }

    public SkiaSharp.SKPaintStyle ToSKPaintStyle(SKPaintStyle paintStyle)
    {
        return paintStyle switch
        {
            SKPaintStyle.Fill => SkiaSharp.SKPaintStyle.Fill,
            SKPaintStyle.Stroke => SkiaSharp.SKPaintStyle.Stroke,
            SKPaintStyle.StrokeAndFill => SkiaSharp.SKPaintStyle.StrokeAndFill,
            _ => SkiaSharp.SKPaintStyle.Fill
        };
    }

    public SkiaSharp.SKStrokeCap ToSKStrokeCap(SKStrokeCap strokeCap)
    {
        return strokeCap switch
        {
            SKStrokeCap.Butt => SkiaSharp.SKStrokeCap.Butt,
            SKStrokeCap.Round => SkiaSharp.SKStrokeCap.Round,
            SKStrokeCap.Square => SkiaSharp.SKStrokeCap.Square,
            _ => SkiaSharp.SKStrokeCap.Butt
        };
    }

    public SkiaSharp.SKStrokeJoin ToSKStrokeJoin(SKStrokeJoin strokeJoin)
    {
        return strokeJoin switch
        {
            SKStrokeJoin.Miter => SkiaSharp.SKStrokeJoin.Miter,
            SKStrokeJoin.Round => SkiaSharp.SKStrokeJoin.Round,
            SKStrokeJoin.Bevel => SkiaSharp.SKStrokeJoin.Bevel,
            _ => SkiaSharp.SKStrokeJoin.Miter
        };
    }

    public SkiaSharp.SKTextAlign ToSKTextAlign(SKTextAlign textAlign)
    {
        return textAlign switch
        {
            SKTextAlign.Left => SkiaSharp.SKTextAlign.Left,
            SKTextAlign.Center => SkiaSharp.SKTextAlign.Center,
            SKTextAlign.Right => SkiaSharp.SKTextAlign.Right,
            _ => SkiaSharp.SKTextAlign.Left
        };
    }

    public SkiaSharp.SKTextEncoding ToSKTextEncoding(SKTextEncoding textEncoding)
    {
        return textEncoding switch
        {
            SKTextEncoding.Utf8 => SkiaSharp.SKTextEncoding.Utf8,
            SKTextEncoding.Utf16 => SkiaSharp.SKTextEncoding.Utf16,
            SKTextEncoding.Utf32 => SkiaSharp.SKTextEncoding.Utf32,
            SKTextEncoding.GlyphId => SkiaSharp.SKTextEncoding.GlyphId,
            _ => SkiaSharp.SKTextEncoding.Utf8
        };
    }

    public SkiaSharp.SKFontStyleWeight ToSKFontStyleWeight(SKFontStyleWeight fontStyleWeight)
    {
        return fontStyleWeight switch
        {
            SKFontStyleWeight.Invisible => SkiaSharp.SKFontStyleWeight.Invisible,
            SKFontStyleWeight.Thin => SkiaSharp.SKFontStyleWeight.Thin,
            SKFontStyleWeight.ExtraLight => SkiaSharp.SKFontStyleWeight.ExtraLight,
            SKFontStyleWeight.Light => SkiaSharp.SKFontStyleWeight.Light,
            SKFontStyleWeight.Normal => SkiaSharp.SKFontStyleWeight.Normal,
            SKFontStyleWeight.Medium => SkiaSharp.SKFontStyleWeight.Medium,
            SKFontStyleWeight.SemiBold => SkiaSharp.SKFontStyleWeight.SemiBold,
            SKFontStyleWeight.Bold => SkiaSharp.SKFontStyleWeight.Bold,
            SKFontStyleWeight.ExtraBold => SkiaSharp.SKFontStyleWeight.ExtraBold,
            SKFontStyleWeight.Black => SkiaSharp.SKFontStyleWeight.Black,
            SKFontStyleWeight.ExtraBlack => SkiaSharp.SKFontStyleWeight.ExtraBlack,
            _ => SkiaSharp.SKFontStyleWeight.Invisible
        };
    }

    public SkiaSharp.SKFontStyleWidth ToSKFontStyleWidth(SKFontStyleWidth fontStyleWidth)
    {
        return fontStyleWidth switch
        {
            SKFontStyleWidth.UltraCondensed => SkiaSharp.SKFontStyleWidth.UltraCondensed,
            SKFontStyleWidth.ExtraCondensed => SkiaSharp.SKFontStyleWidth.ExtraCondensed,
            SKFontStyleWidth.Condensed => SkiaSharp.SKFontStyleWidth.Condensed,
            SKFontStyleWidth.SemiCondensed => SkiaSharp.SKFontStyleWidth.SemiCondensed,
            SKFontStyleWidth.Normal => SkiaSharp.SKFontStyleWidth.Normal,
            SKFontStyleWidth.SemiExpanded => SkiaSharp.SKFontStyleWidth.SemiExpanded,
            SKFontStyleWidth.Expanded => SkiaSharp.SKFontStyleWidth.Expanded,
            SKFontStyleWidth.ExtraExpanded => SkiaSharp.SKFontStyleWidth.ExtraExpanded,
            SKFontStyleWidth.UltraExpanded => SkiaSharp.SKFontStyleWidth.UltraExpanded,
            _ => SkiaSharp.SKFontStyleWidth.UltraCondensed
        };
    }

    public SkiaSharp.SKFontStyleSlant ToSKFontStyleSlant(SKFontStyleSlant fontStyleSlant)
    {
        return fontStyleSlant switch
        {
            SKFontStyleSlant.Upright => SkiaSharp.SKFontStyleSlant.Upright,
            SKFontStyleSlant.Italic => SkiaSharp.SKFontStyleSlant.Italic,
            SKFontStyleSlant.Oblique => SkiaSharp.SKFontStyleSlant.Oblique,
            _ => SkiaSharp.SKFontStyleSlant.Upright
        };
    }

    public SkiaSharp.SKTypeface? ToSKTypeface(SKTypeface? typeface)
    {
        if (typeface is null || typeface.FamilyName is null) return SkiaSharp.SKTypeface.Default;

        var fontFamily = typeface.FamilyName;
        var fontWeight = ToSKFontStyleWeight(typeface.FontWeight);
        var fontWidth = ToSKFontStyleWidth(typeface.FontWidth);
        var fontStyle = ToSKFontStyleSlant(typeface.FontSlant);

        if (Settings.TypefaceProviders is { } && Settings.TypefaceProviders.Count > 0)
        {
            foreach (var typefaceProviders in Settings.TypefaceProviders)
            {
                var skTypeface = typefaceProviders.FromFamilyName(fontFamily, fontWeight, fontWidth, fontStyle);
                if (skTypeface is { })
                {
                    return skTypeface;
                }
            }
        }

        // Not the overload without a font style: it creates one that it does not keep alive.
        using var skFontStyle = new SkiaSharp.SKFontStyle(fontWeight, fontWidth, fontStyle);
        return SkiaSharp.SKTypeface.FromFamilyName(fontFamily, skFontStyle);
    }

    public SkiaSharp.SKColor ToSKColor(SKColor color)
    {
        return new(color.Red, color.Green, color.Blue, color.Alpha);
    }

    public SkiaSharp.SKColor[] ToSKColors(SKColor[] colors)
    {
        var skColors = new SkiaSharp.SKColor[colors.Length];

        for (var i = 0; i < colors.Length; i++)
        {
            skColors[i] = ToSKColor(colors[i]);
        }

        return skColors;
    }

    public SkiaSharp.SKColorF ToSKColor(SKColorF color)
    {
        return new(color.Red, color.Green, color.Blue, color.Alpha);
    }

    public SkiaSharp.SKColorF[] ToSKColors(SKColorF[] colors)
    {
        var skColors = new SkiaSharp.SKColorF[colors.Length];

        for (var i = 0; i < colors.Length; i++)
        {
            skColors[i] = ToSKColor(colors[i]);
        }

        return skColors;
    }

    public SkiaSharp.SKShaderTileMode ToSKShaderTileMode(SKShaderTileMode shaderTileMode)
    {
        return shaderTileMode switch
        {
            SKShaderTileMode.Clamp => SkiaSharp.SKShaderTileMode.Clamp,
            SKShaderTileMode.Repeat => SkiaSharp.SKShaderTileMode.Repeat,
            SKShaderTileMode.Mirror => SkiaSharp.SKShaderTileMode.Mirror,
            SKShaderTileMode.Decal => SkiaSharp.SKShaderTileMode.Decal,
            _ => SkiaSharp.SKShaderTileMode.Clamp
        };
    }

    public SkiaSharp.SKShader? ToSKShader(SKShader? shader)
    {
        switch (shader)
        {
            case ColorShader colorShader:
            {
#if COLORSHADER_SUPPORTCOLORSPACE
                return SkiaSharp.SKShader.CreateColor(
                    ToSKColor(colorShader.Color),
                    colorShader.ColorSpace == SKColorSpace.Srgb 
                        ? Settings.Srgb 
                        : Settings.SrgbLinear);
#else
                return SkiaSharp.SKShader.CreateColor(ToSKColor(colorShader.Color));
#endif
            }
            case LinearGradientShader linearGradientShader:
            {
                if (linearGradientShader.Colors is null || linearGradientShader.ColorPos is null)
                {
                    return null;
                }

                if (linearGradientShader.LocalMatrix is { })
                {
                    return SkiaSharp.SKShader.CreateLinearGradient(
                        ToSKPoint(linearGradientShader.Start),
                        ToSKPoint(linearGradientShader.End),
                        ToSKColors(linearGradientShader.Colors),
                        linearGradientShader.ColorSpace == SKColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        linearGradientShader.ColorPos,
                        ToSKShaderTileMode(linearGradientShader.Mode),
                        ToSKMatrix(linearGradientShader.LocalMatrix.Value));
                }

                return SkiaSharp.SKShader.CreateLinearGradient(
                    ToSKPoint(linearGradientShader.Start),
                    ToSKPoint(linearGradientShader.End),
                    ToSKColors(linearGradientShader.Colors),
                    linearGradientShader.ColorSpace == SKColorSpace.Srgb 
                        ? Settings.Srgb 
                        : Settings.SrgbLinear,
                    linearGradientShader.ColorPos,
                    ToSKShaderTileMode(linearGradientShader.Mode));
            }
            case RadialGradientShader radialGradientShader:
            {
                if (radialGradientShader.Colors is null || radialGradientShader.ColorPos is null)
                {
                    return null;
                }

                if (radialGradientShader.LocalMatrix is { })
                {
                    return SkiaSharp.SKShader.CreateRadialGradient(
                        ToSKPoint(radialGradientShader.Center),
                        radialGradientShader.Radius,
                        ToSKColors(radialGradientShader.Colors),
                        radialGradientShader.ColorSpace == SKColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        radialGradientShader.ColorPos,
                        ToSKShaderTileMode(radialGradientShader.Mode),
                        ToSKMatrix(radialGradientShader.LocalMatrix.Value));
                }

                return SkiaSharp.SKShader.CreateRadialGradient(
                    ToSKPoint(radialGradientShader.Center),
                    radialGradientShader.Radius,
                    ToSKColors(radialGradientShader.Colors),
                    radialGradientShader.ColorSpace == SKColorSpace.Srgb 
                        ? Settings.Srgb 
                        : Settings.SrgbLinear,
                    radialGradientShader.ColorPos,
                    ToSKShaderTileMode(radialGradientShader.Mode));
            }
            case TwoPointConicalGradientShader twoPointConicalGradientShader:
            {
                if (twoPointConicalGradientShader.Colors is null || twoPointConicalGradientShader.ColorPos is null)
                {
                    return null;
                }

                if (twoPointConicalGradientShader.LocalMatrix is { })
                {
                    return SkiaSharp.SKShader.CreateTwoPointConicalGradient(
                        ToSKPoint(twoPointConicalGradientShader.Start),
                        twoPointConicalGradientShader.StartRadius,
                        ToSKPoint(twoPointConicalGradientShader.End),
                        twoPointConicalGradientShader.EndRadius,
                        ToSKColors(twoPointConicalGradientShader.Colors),
                        twoPointConicalGradientShader.ColorSpace == SKColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        twoPointConicalGradientShader.ColorPos,
                        ToSKShaderTileMode(twoPointConicalGradientShader.Mode),
                        ToSKMatrix(twoPointConicalGradientShader.LocalMatrix.Value));
                }

                return SkiaSharp.SKShader.CreateTwoPointConicalGradient(
                    ToSKPoint(twoPointConicalGradientShader.Start),
                    twoPointConicalGradientShader.StartRadius,
                    ToSKPoint(twoPointConicalGradientShader.End),
                    twoPointConicalGradientShader.EndRadius,
                    ToSKColors(twoPointConicalGradientShader.Colors),
                    twoPointConicalGradientShader.ColorSpace == SKColorSpace.Srgb 
                        ? Settings.Srgb 
                        : Settings.SrgbLinear,
                    twoPointConicalGradientShader.ColorPos,
                    ToSKShaderTileMode(twoPointConicalGradientShader.Mode));
            }
            case PictureShader pictureShader:
            {
                if (pictureShader.Src is null)
                {
                    return null;
                }

                var skPicture = ToSKPicture(pictureShader.Src);
                return KeepAlive(
                    SkiaSharp.SKShader.CreatePicture(
                        skPicture,
                        SkiaSharp.SKShaderTileMode.Repeat,
                        SkiaSharp.SKShaderTileMode.Repeat,
                        ToSKMatrix(pictureShader.LocalMatrix),
                        ToSKRect(pictureShader.Tile)),
                    skPicture);
            }
            case PerlinNoiseFractalNoiseShader perlinNoiseFractalNoiseShader:
            {
                return SkiaSharp.SKShader.CreatePerlinNoiseFractalNoise(
                    perlinNoiseFractalNoiseShader.BaseFrequencyX,
                    perlinNoiseFractalNoiseShader.BaseFrequencyY,
                    perlinNoiseFractalNoiseShader.NumOctaves,
                    perlinNoiseFractalNoiseShader.Seed,
                    ToSKPointI(perlinNoiseFractalNoiseShader.TileSize));
            }
            case PerlinNoiseTurbulenceShader perlinNoiseTurbulenceShader:
            {
                return SkiaSharp.SKShader.CreatePerlinNoiseTurbulence(
                    perlinNoiseTurbulenceShader.BaseFrequencyX,
                    perlinNoiseTurbulenceShader.BaseFrequencyY,
                    perlinNoiseTurbulenceShader.NumOctaves,
                    perlinNoiseTurbulenceShader.Seed,
                    ToSKPointI(perlinNoiseTurbulenceShader.TileSize));
            }
            default:
                return null;
        }
    }

    public SkiaSharp.SKColorFilter? ToSKColorFilter(SKColorFilter? colorFilter)
    {
        switch (colorFilter)
        {
            case BlendModeColorFilter blendModeColorFilter:
            {
                return SkiaSharp.SKColorFilter.CreateBlendMode(
                    ToSKColor(blendModeColorFilter.Color),
                    ToSKBlendMode(blendModeColorFilter.Mode));
            }
            case ColorMatrixColorFilter colorMatrixColorFilter:
            {
                if (colorMatrixColorFilter.Matrix is null)
                {
                    return null;
                }
                return SkiaSharp.SKColorFilter.CreateColorMatrix(colorMatrixColorFilter.Matrix);
            }
            case LumaColorColorFilter _:
            {
                return SkiaSharp.SKColorFilter.CreateLumaColor();
            }
            case TableColorFilter tableColorFilter:
            {
                if (tableColorFilter.TableA is null
                    || tableColorFilter.TableR is null
                    || tableColorFilter.TableG is null
                    || tableColorFilter.TableB is null)
                    return null;
                {
                    return SkiaSharp.SKColorFilter.CreateTable(
                        tableColorFilter.TableA,
                        tableColorFilter.TableR,
                        tableColorFilter.TableG,
                        tableColorFilter.TableB);
                }
            }
            default:
            {
                return null;
            }
        }
    }

    public SkiaSharp.SKRect? ToCropRect(SKImageFilter.CropRect? cropRect)
    {
        return cropRect is null ? null : ToSKRect(cropRect.Rect);
    }

    public SkiaSharp.SKColorChannel ToSKColorChannel(SKColorChannel colorChannel)
    {
        return colorChannel switch
        {
            SKColorChannel.R => SkiaSharp.SKColorChannel.R,
            SKColorChannel.G => SkiaSharp.SKColorChannel.G,
            SKColorChannel.B => SkiaSharp.SKColorChannel.B,
            SKColorChannel.A => SkiaSharp.SKColorChannel.A,
            _ => SkiaSharp.SKColorChannel.R
        };
    }

    public SkiaSharp.SKImageFilter? ToSKImageFilter(SKImageFilter? imageFilter)
    {
        switch (imageFilter)
        {
            case ArithmeticImageFilter arithmeticImageFilter:
            {
                if (arithmeticImageFilter.Background is null)
                {
                    return null;
                }

                var background = ToSKImageFilter(arithmeticImageFilter.Background);
                var foreground = ToSKImageFilter(arithmeticImageFilter.Foreground);
                return KeepAlive(
                    arithmeticImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateArithmetic(
                            arithmeticImageFilter.K1,
                            arithmeticImageFilter.K2,
                            arithmeticImageFilter.K3,
                            arithmeticImageFilter.K4,
                            arithmeticImageFilter.EforcePMColor,
                            background,
                            foreground,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateArithmetic(
                            arithmeticImageFilter.K1,
                            arithmeticImageFilter.K2,
                            arithmeticImageFilter.K3,
                            arithmeticImageFilter.K4,
                            arithmeticImageFilter.EforcePMColor,
                            background,
                            foreground),
                    background, foreground);
            }
            case BlendModeImageFilter blendModeImageFilter:
            {
                if (blendModeImageFilter.Background is null)
                {
                    return null;
                }

                var background = ToSKImageFilter(blendModeImageFilter.Background);
                var foreground = ToSKImageFilter(blendModeImageFilter.Foreground);
                return KeepAlive(
                    blendModeImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateBlendMode(
                            ToSKBlendMode(blendModeImageFilter.Mode),
                            background,
                            foreground,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateBlendMode(
                            ToSKBlendMode(blendModeImageFilter.Mode),
                            background,
                            foreground),
                    background, foreground);
            }
            case BlurImageFilter blurImageFilter:
            {
                var input = ToSKImageFilter(blurImageFilter.Input);
                return KeepAlive(
                    blurImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateBlur(
                            blurImageFilter.SigmaX,
                            blurImageFilter.SigmaY,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateBlur(
                            blurImageFilter.SigmaX,
                            blurImageFilter.SigmaY,
                            input),
                    input);
            }
            case ColorFilterImageFilter colorFilterImageFilter:
            {
                if (colorFilterImageFilter.ColorFilter is null)
                {
                    return null;
                }

                var skColorFilter = ToSKColorFilter(colorFilterImageFilter.ColorFilter);
                var input = ToSKImageFilter(colorFilterImageFilter.Input);
                return KeepAlive(
                    colorFilterImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateColorFilter(
                            skColorFilter,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateColorFilter(
                            skColorFilter,
                            input),
                    skColorFilter, input);
            }
            case DilateImageFilter dilateImageFilter:
            {
                var input = ToSKImageFilter(dilateImageFilter.Input);
                return KeepAlive(
                    dilateImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateDilate(
                            dilateImageFilter.RadiusX,
                            dilateImageFilter.RadiusY,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateDilate(
                            dilateImageFilter.RadiusX,
                            dilateImageFilter.RadiusY,
                            input),
                    input);
            }
            case DisplacementMapEffectImageFilter displacementMapEffectImageFilter:
            {
                if (displacementMapEffectImageFilter.Displacement is null)
                {
                    return null;
                }

                var displacement = ToSKImageFilter(displacementMapEffectImageFilter.Displacement);
                var input = ToSKImageFilter(displacementMapEffectImageFilter.Input);
                return KeepAlive(
                    displacementMapEffectImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateDisplacementMapEffect(
                            ToSKColorChannel(displacementMapEffectImageFilter.XChannelSelector),
                            ToSKColorChannel(displacementMapEffectImageFilter.YChannelSelector),
                            displacementMapEffectImageFilter.Scale,
                            displacement,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateDisplacementMapEffect(
                            ToSKColorChannel(displacementMapEffectImageFilter.XChannelSelector),
                            ToSKColorChannel(displacementMapEffectImageFilter.YChannelSelector),
                            displacementMapEffectImageFilter.Scale,
                            displacement,
                            input),
                    displacement, input);
            }
            case DistantLitDiffuseImageFilter distantLitDiffuseImageFilter:
            {
                var input = ToSKImageFilter(distantLitDiffuseImageFilter.Input);
                return KeepAlive(
                    distantLitDiffuseImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateDistantLitDiffuse(
                            ToSKPoint3(distantLitDiffuseImageFilter.Direction),
                            ToSKColor(distantLitDiffuseImageFilter.LightColor),
                            distantLitDiffuseImageFilter.SurfaceScale,
                            distantLitDiffuseImageFilter.Kd,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateDistantLitDiffuse(
                            ToSKPoint3(distantLitDiffuseImageFilter.Direction),
                            ToSKColor(distantLitDiffuseImageFilter.LightColor),
                            distantLitDiffuseImageFilter.SurfaceScale,
                            distantLitDiffuseImageFilter.Kd,
                            input),
                    input);
            }
            case DistantLitSpecularImageFilter distantLitSpecularImageFilter:
            {
                var input = ToSKImageFilter(distantLitSpecularImageFilter.Input);
                return KeepAlive(
                    distantLitSpecularImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateDistantLitSpecular(
                            ToSKPoint3(distantLitSpecularImageFilter.Direction),
                            ToSKColor(distantLitSpecularImageFilter.LightColor),
                            distantLitSpecularImageFilter.SurfaceScale,
                            distantLitSpecularImageFilter.Ks,
                            distantLitSpecularImageFilter.Shininess,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateDistantLitSpecular(
                            ToSKPoint3(distantLitSpecularImageFilter.Direction),
                            ToSKColor(distantLitSpecularImageFilter.LightColor),
                            distantLitSpecularImageFilter.SurfaceScale,
                            distantLitSpecularImageFilter.Ks,
                            distantLitSpecularImageFilter.Shininess,
                            input),
                    input);
            }
            case ErodeImageFilter erodeImageFilter:
            {
                var input = ToSKImageFilter(erodeImageFilter.Input);
                return KeepAlive(
                    erodeImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateErode(
                            erodeImageFilter.RadiusX,
                            erodeImageFilter.RadiusY,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateErode(
                            erodeImageFilter.RadiusX,
                            erodeImageFilter.RadiusY,
                            input),
                    input);
            }
            case ImageImageFilter imageImageFilter:
            {
                if (imageImageFilter.Image is null)
                {
                    return null;
                }

                var skImage = ToSKImage(imageImageFilter.Image);
                return KeepAlive(
                    SkiaSharp.SKImageFilter.CreateImage(
                        skImage,
                        ToSKRect(imageImageFilter.Src),
                        ToSKRect(imageImageFilter.Dst),
                        new SkiaSharp.SKSamplingOptions(SkiaSharp.SKFilterMode.Linear, SkiaSharp.SKMipmapMode.Linear)),
                    skImage);
            }
            case MatrixConvolutionImageFilter matrixConvolutionImageFilter:
            {
                if (matrixConvolutionImageFilter.Kernel is null)
                {
                    return null;
                }

                var input = ToSKImageFilter(matrixConvolutionImageFilter.Input);
                return KeepAlive(
                    matrixConvolutionImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateMatrixConvolution(
                            ToSKSizeI(matrixConvolutionImageFilter.KernelSize),
                            matrixConvolutionImageFilter.Kernel,
                            matrixConvolutionImageFilter.Gain,
                            matrixConvolutionImageFilter.Bias,
                            ToSKPointI(matrixConvolutionImageFilter.KernelOffset),
                            ToSKShaderTileMode(matrixConvolutionImageFilter.TileMode),
                            matrixConvolutionImageFilter.ConvolveAlpha,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateMatrixConvolution(
                            ToSKSizeI(matrixConvolutionImageFilter.KernelSize),
                            matrixConvolutionImageFilter.Kernel,
                            matrixConvolutionImageFilter.Gain,
                            matrixConvolutionImageFilter.Bias,
                            ToSKPointI(matrixConvolutionImageFilter.KernelOffset),
                            ToSKShaderTileMode(matrixConvolutionImageFilter.TileMode),
                            matrixConvolutionImageFilter.ConvolveAlpha,
                            input),
                    input);
            }
            case MergeImageFilter mergeImageFilter:
            {
                if (mergeImageFilter.Filters is null)
                {
                    return null;
                }

                var skImageFilters = ToSKImageFilters(mergeImageFilter.Filters);
                return KeepAlive(
                    mergeImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateMerge(
                            skImageFilters,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateMerge(
                            skImageFilters),
                    skImageFilters);
            }
            case OffsetImageFilter offsetImageFilter:
            {
                var input = ToSKImageFilter(offsetImageFilter.Input);
                return KeepAlive(
                    offsetImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateOffset(
                            offsetImageFilter.Dx,
                            offsetImageFilter.Dy,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateOffset(
                            offsetImageFilter.Dx,
                            offsetImageFilter.Dy,
                            input),
                    input);
            }
            case PaintImageFilter paintImageFilter:
            {
                if (paintImageFilter.Paint is null)
                {
                    return null;
                }

                var skPaint = ToSKPaint(paintImageFilter.Paint);
                var skShader = skPaint.Shader ?? SkiaSharp.SKShader.CreateColor(skPaint.Color);
                return KeepAlive(
                    paintImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateShader(
                            skShader,
                            false,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateShader(skShader),
                    skShader);
            }
            case PictureImageFilter pictureImageFilter:
            {
                if (pictureImageFilter.Picture is null)
                {
                    return null;
                }

                var skPicture = ToSKPicture(pictureImageFilter.Picture);
                return KeepAlive(
                    SkiaSharp.SKImageFilter.CreatePicture(
                        skPicture,
                        ToSKRect(pictureImageFilter.Picture.CullRect)),
                    skPicture);
            }
            case PointLitDiffuseImageFilter pointLitDiffuseImageFilter:
            {
                var input = ToSKImageFilter(pointLitDiffuseImageFilter.Input);
                return KeepAlive(
                    pointLitDiffuseImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreatePointLitDiffuse(
                            ToSKPoint3(pointLitDiffuseImageFilter.Location),
                            ToSKColor(pointLitDiffuseImageFilter.LightColor),
                            pointLitDiffuseImageFilter.SurfaceScale,
                            pointLitDiffuseImageFilter.Kd,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreatePointLitDiffuse(
                            ToSKPoint3(pointLitDiffuseImageFilter.Location),
                            ToSKColor(pointLitDiffuseImageFilter.LightColor),
                            pointLitDiffuseImageFilter.SurfaceScale,
                            pointLitDiffuseImageFilter.Kd,
                            input),
                    input);
            }
            case PointLitSpecularImageFilter pointLitSpecularImageFilter:
            {
                var input = ToSKImageFilter(pointLitSpecularImageFilter.Input);
                return KeepAlive(
                    pointLitSpecularImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreatePointLitSpecular(
                            ToSKPoint3(pointLitSpecularImageFilter.Location),
                            ToSKColor(pointLitSpecularImageFilter.LightColor),
                            pointLitSpecularImageFilter.SurfaceScale,
                            pointLitSpecularImageFilter.Ks,
                            pointLitSpecularImageFilter.Shininess,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreatePointLitSpecular(
                            ToSKPoint3(pointLitSpecularImageFilter.Location),
                            ToSKColor(pointLitSpecularImageFilter.LightColor),
                            pointLitSpecularImageFilter.SurfaceScale,
                            pointLitSpecularImageFilter.Ks,
                            pointLitSpecularImageFilter.Shininess,
                            input),
                    input);
            }
            case SpotLitDiffuseImageFilter spotLitDiffuseImageFilter:
            {
                var input = ToSKImageFilter(spotLitDiffuseImageFilter.Input);
                return KeepAlive(
                    spotLitDiffuseImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateSpotLitDiffuse(
                            ToSKPoint3(spotLitDiffuseImageFilter.Location),
                            ToSKPoint3(spotLitDiffuseImageFilter.Target),
                            spotLitDiffuseImageFilter.SpecularExponent,
                            spotLitDiffuseImageFilter.CutoffAngle,
                            ToSKColor(spotLitDiffuseImageFilter.LightColor),
                            spotLitDiffuseImageFilter.SurfaceScale,
                            spotLitDiffuseImageFilter.Kd,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateSpotLitDiffuse(
                            ToSKPoint3(spotLitDiffuseImageFilter.Location),
                            ToSKPoint3(spotLitDiffuseImageFilter.Target),
                            spotLitDiffuseImageFilter.SpecularExponent,
                            spotLitDiffuseImageFilter.CutoffAngle,
                            ToSKColor(spotLitDiffuseImageFilter.LightColor),
                            spotLitDiffuseImageFilter.SurfaceScale,
                            spotLitDiffuseImageFilter.Kd,
                            input),
                    input);
            }
            case SpotLitSpecularImageFilter spotLitSpecularImageFilter:
            {
                var input = ToSKImageFilter(spotLitSpecularImageFilter.Input);
                return KeepAlive(
                    spotLitSpecularImageFilter.Clip is { } clip
                        ? SkiaSharp.SKImageFilter.CreateSpotLitSpecular(
                            ToSKPoint3(spotLitSpecularImageFilter.Location),
                            ToSKPoint3(spotLitSpecularImageFilter.Target),
                            spotLitSpecularImageFilter.SpecularExponent,
                            spotLitSpecularImageFilter.CutoffAngle,
                            ToSKColor(spotLitSpecularImageFilter.LightColor),
                            spotLitSpecularImageFilter.SurfaceScale,
                            spotLitSpecularImageFilter.Ks,
                            spotLitSpecularImageFilter.SpecularExponent,
                            input,
                            ToSKRect(clip.Rect))
                        : SkiaSharp.SKImageFilter.CreateSpotLitSpecular(
                            ToSKPoint3(spotLitSpecularImageFilter.Location),
                            ToSKPoint3(spotLitSpecularImageFilter.Target),
                            spotLitSpecularImageFilter.SpecularExponent,
                            spotLitSpecularImageFilter.CutoffAngle,
                            ToSKColor(spotLitSpecularImageFilter.LightColor),
                            spotLitSpecularImageFilter.SurfaceScale,
                            spotLitSpecularImageFilter.Ks,
                            spotLitSpecularImageFilter.SpecularExponent,
                            input),
                    input);
            }
            case TileImageFilter tileImageFilter:
            {
                var input = ToSKImageFilter(tileImageFilter.Input);
                return KeepAlive(
                    SkiaSharp.SKImageFilter.CreateTile(
                        ToSKRect(tileImageFilter.Src),
                        ToSKRect(tileImageFilter.Dst),
                        input),
                    input);
            }
            default:
            {
                return null;
            }
        }
    }

    public SkiaSharp.SKImageFilter[]? ToSKImageFilters(SKImageFilter[]? imageFilters)
    {
        if (imageFilters is null)
        {
            return null;
        }

        var skImageFilters = new SkiaSharp.SKImageFilter[imageFilters.Length];

        for (var i = 0; i < imageFilters.Length; i++)
        {
            var imageFilter = imageFilters[i];
            var skImageFilter = ToSKImageFilter(imageFilter);
            if (skImageFilter is { })
            {
                skImageFilters[i] = skImageFilter;
            }
        }

        return skImageFilters;
    }

    public SkiaSharp.SKPathEffect? ToSKPathEffect(SKPathEffect? pathEffect)
    {
        switch (pathEffect)
        {
            case DashPathEffect dashPathEffect:
            {
                return SkiaSharp.SKPathEffect.CreateDash(
                    dashPathEffect.Intervals,
                    dashPathEffect.Phase);
            }
            default:
            {
                return null;
            }
        }
    }

    public SkiaSharp.SKBlendMode ToSKBlendMode(SKBlendMode blendMode)
    {
        return blendMode switch
        {
            SKBlendMode.Clear => SkiaSharp.SKBlendMode.Clear,
            SKBlendMode.Src => SkiaSharp.SKBlendMode.Src,
            SKBlendMode.Dst => SkiaSharp.SKBlendMode.Dst,
            SKBlendMode.SrcOver => SkiaSharp.SKBlendMode.SrcOver,
            SKBlendMode.DstOver => SkiaSharp.SKBlendMode.DstOver,
            SKBlendMode.SrcIn => SkiaSharp.SKBlendMode.SrcIn,
            SKBlendMode.DstIn => SkiaSharp.SKBlendMode.DstIn,
            SKBlendMode.SrcOut => SkiaSharp.SKBlendMode.SrcOut,
            SKBlendMode.DstOut => SkiaSharp.SKBlendMode.DstOut,
            SKBlendMode.SrcATop => SkiaSharp.SKBlendMode.SrcATop,
            SKBlendMode.DstATop => SkiaSharp.SKBlendMode.DstATop,
            SKBlendMode.Xor => SkiaSharp.SKBlendMode.Xor,
            SKBlendMode.Plus => SkiaSharp.SKBlendMode.Plus,
            SKBlendMode.Modulate => SkiaSharp.SKBlendMode.Modulate,
            SKBlendMode.Screen => SkiaSharp.SKBlendMode.Screen,
            SKBlendMode.Overlay => SkiaSharp.SKBlendMode.Overlay,
            SKBlendMode.Darken => SkiaSharp.SKBlendMode.Darken,
            SKBlendMode.Lighten => SkiaSharp.SKBlendMode.Lighten,
            SKBlendMode.ColorDodge => SkiaSharp.SKBlendMode.ColorDodge,
            SKBlendMode.ColorBurn => SkiaSharp.SKBlendMode.ColorBurn,
            SKBlendMode.HardLight => SkiaSharp.SKBlendMode.HardLight,
            SKBlendMode.SoftLight => SkiaSharp.SKBlendMode.SoftLight,
            SKBlendMode.Difference => SkiaSharp.SKBlendMode.Difference,
            SKBlendMode.Exclusion => SkiaSharp.SKBlendMode.Exclusion,
            SKBlendMode.Multiply => SkiaSharp.SKBlendMode.Multiply,
            SKBlendMode.Hue => SkiaSharp.SKBlendMode.Hue,
            SKBlendMode.Saturation => SkiaSharp.SKBlendMode.Saturation,
            SKBlendMode.Color => SkiaSharp.SKBlendMode.Color,
            SKBlendMode.Luminosity => SkiaSharp.SKBlendMode.Luminosity,
            _ => SkiaSharp.SKBlendMode.Clear
        };
    }

    public SkiaSharp.SKFilterQuality ToSKFilterQuality(SKFilterQuality filterQuality)
    {
        return filterQuality switch
        {
            SKFilterQuality.None => SkiaSharp.SKFilterQuality.None,
            SKFilterQuality.Low => SkiaSharp.SKFilterQuality.Low,
            SKFilterQuality.Medium => SkiaSharp.SKFilterQuality.Medium,
            SKFilterQuality.High => SkiaSharp.SKFilterQuality.High,
            _ => SkiaSharp.SKFilterQuality.None
        };
    }

    public SkiaSharp.SKPaint? ToSKPaint(SKPaint? paint)
    {
        if (paint is null)
        {
            return null;
        }

        var style = ToSKPaintStyle(paint.Style);
        var strokeCap = ToSKStrokeCap(paint.StrokeCap);
        var strokeJoin = ToSKStrokeJoin(paint.StrokeJoin);
        var textAlign = ToSKTextAlign(paint.TextAlign);
        var typeface = ToSKTypeface(paint.Typeface);
        var textEncoding = ToSKTextEncoding(paint.TextEncoding);
        var color = paint.Color is null 
            ? SkiaSharp.SKColor.Empty : 
            ToSKColor(paint.Color.Value);
        var shader = ToSKShader(paint.Shader);
        var colorFilter = ToSKColorFilter(paint.ColorFilter);
        var imageFilter = ToSKImageFilter(paint.ImageFilter);
        var pathEffect = ToSKPathEffect(paint.PathEffect);
        var blendMode = ToSKBlendMode(paint.BlendMode);
        var filterQuality = ToSKFilterQuality(paint.FilterQuality);

        var skPaint = new SkiaSharp.SKPaint
        {
            Style = style,
            IsAntialias = paint.IsAntialias,
            StrokeWidth = paint.StrokeWidth,
            StrokeCap = strokeCap,
            StrokeJoin = strokeJoin,
            StrokeMiter = paint.StrokeMiter,
            TextSize = paint.TextSize,
            TextAlign = textAlign,
            Typeface = typeface,
            LcdRenderText = paint.LcdRenderText,
            SubpixelText = paint.SubpixelText,
            TextEncoding = textEncoding,
            Color = color,
            Shader = shader,
            ColorFilter = colorFilter,
            ImageFilter = imageFilter,
            PathEffect = pathEffect,
            BlendMode = blendMode,
            FilterQuality = filterQuality
        };

        GC.KeepAlive(typeface);
        GC.KeepAlive(shader);
        GC.KeepAlive(colorFilter);
        GC.KeepAlive(imageFilter);
        GC.KeepAlive(pathEffect);

        return skPaint;
    }

    public SkiaSharp.SKClipOperation ToSKClipOperation(SKClipOperation clipOperation)
    {
        return clipOperation switch
        {
            SKClipOperation.Difference => SkiaSharp.SKClipOperation.Difference,
            SKClipOperation.Intersect => SkiaSharp.SKClipOperation.Intersect,
            _ => SkiaSharp.SKClipOperation.Difference
        };
    }

    public SkiaSharp.SKPathFillType ToSKPathFillType(SKPathFillType pathFillType)
    {
        return pathFillType switch
        {
            SKPathFillType.Winding => SkiaSharp.SKPathFillType.Winding,
            SKPathFillType.EvenOdd => SkiaSharp.SKPathFillType.EvenOdd,
            _ => SkiaSharp.SKPathFillType.Winding
        };
    }

    public SkiaSharp.SKPathArcSize ToSKPathArcSize(SKPathArcSize pathArcSize)
    {
        return pathArcSize switch
        {
            SKPathArcSize.Small => SkiaSharp.SKPathArcSize.Small,
            SKPathArcSize.Large => SkiaSharp.SKPathArcSize.Large,
            _ => SkiaSharp.SKPathArcSize.Small
        };
    }

    public SkiaSharp.SKPathDirection ToSKPathDirection(SKPathDirection pathDirection)
    {
        return pathDirection switch
        {
            SKPathDirection.Clockwise => SkiaSharp.SKPathDirection.Clockwise,
            SKPathDirection.CounterClockwise => SkiaSharp.SKPathDirection.CounterClockwise,
            _ => SkiaSharp.SKPathDirection.Clockwise
        };
    }

    public void ToSKPath(PathCommand pathCommand, SkiaSharp.SKPath skPath)
    {
        switch (pathCommand)
        {
            case MoveToPathCommand moveToPathCommand:
            {
                var x = moveToPathCommand.X;
                var y = moveToPathCommand.Y;
                skPath.MoveTo(x, y);
                break;
            }
            case LineToPathCommand lineToPathCommand:
            {
                var x = lineToPathCommand.X;
                var y = lineToPathCommand.Y;
                skPath.LineTo(x, y);
                break;
            }
            case ArcToPathCommand arcToPathCommand:
            {
                var rx = arcToPathCommand.Rx;
                var ry = arcToPathCommand.Ry;
                var xAxisRotate = arcToPathCommand.XAxisRotate;
                var largeArc = ToSKPathArcSize(arcToPathCommand.LargeArc);
                var sweep = ToSKPathDirection(arcToPathCommand.Sweep);
                var x = arcToPathCommand.X;
                var y = arcToPathCommand.Y;
                skPath.ArcTo(rx, ry, xAxisRotate, largeArc, sweep, x, y);
                break;
            }
            case QuadToPathCommand quadToPathCommand:
            {
                var x0 = quadToPathCommand.X0;
                var y0 = quadToPathCommand.Y0;
                var x1 = quadToPathCommand.X1;
                var y1 = quadToPathCommand.Y1;
                skPath.QuadTo(x0, y0, x1, y1);
                break;
            }
            case CubicToPathCommand cubicToPathCommand:
            {
                var x0 = cubicToPathCommand.X0;
                var y0 = cubicToPathCommand.Y0;
                var x1 = cubicToPathCommand.X1;
                var y1 = cubicToPathCommand.Y1;
                var x2 = cubicToPathCommand.X2;
                var y2 = cubicToPathCommand.Y2;
                skPath.CubicTo(x0, y0, x1, y1, x2, y2);
                break;
            }
            case ClosePathCommand _:
            {
                skPath.Close();
                break;
            }
            case AddRectPathCommand addRectPathCommand:
            {
                var rect = ToSKRect(addRectPathCommand.Rect);
                skPath.AddRect(rect);
                break;
            }
            case AddRoundRectPathCommand addRoundRectPathCommand:
            {
                var rect = ToSKRect(addRoundRectPathCommand.Rect);
                var rx = addRoundRectPathCommand.Rx;
                var ry = addRoundRectPathCommand.Ry;
                skPath.AddRoundRect(rect, rx, ry);
                break;
            }
            case AddOvalPathCommand addOvalPathCommand:
            {
                var rect = ToSKRect(addOvalPathCommand.Rect);
                skPath.AddOval(rect);
                break;
            }
            case AddCirclePathCommand addCirclePathCommand:
            {
                var x = addCirclePathCommand.X;
                var y = addCirclePathCommand.Y;
                var radius = addCirclePathCommand.Radius;
                skPath.AddCircle(x, y, radius);
                break;
            }
            case AddPolyPathCommand addPolyPathCommand:
            {
                if (addPolyPathCommand.Points is { })
                {
                    var points = ToSKPoints(addPolyPathCommand.Points);
                    var close = addPolyPathCommand.Close;
                    skPath.AddPoly(points, close);
                }
                break;
            }
        }
    }

    public SkiaSharp.SKPath ToSKPath(SKPath path)
    {
        var skPath = new SkiaSharp.SKPath
        {
            FillType = ToSKPathFillType(path.FillType)
        };

        if (path.Commands is null)
        {
            return skPath;
        }

        foreach (var pathCommand in path.Commands)
        {
            ToSKPath(pathCommand, skPath);
        }

        return skPath;
    }

    public SkiaSharp.SKPath? ToSKPath(ClipPath? clipPath)
    {
        if (clipPath?.Clips is null)
        {
            return null;
        }

        var skPathResult = default(SkiaSharp.SKPath);

        foreach (var clip in clipPath.Clips)
        {
            if (clip.Path is null)
            {
                return null;
            }

            var skPath = ToSKPath(clip.Path);
            var skPathClip = ToSKPath(clip.Clip);
            if (skPathClip is { }) skPath = Op(skPath, skPathClip, SkiaSharp.SKPathOp.Intersect);

            if (clip.Transform is { })
            {
                var skMatrix = ToSKMatrix(clip.Transform.Value);
                skPath.Transform(skMatrix);
            }

            if (skPathResult is null)
            {
                skPathResult = skPath;
            }
            else
            {
                var result = Op(skPathResult, skPath, SkiaSharp.SKPathOp.Union);
                skPathResult = result;
            }
        }

        if (skPathResult is { })
        {
            if (clipPath.Clip?.Clips is { })
            {
                var skPathClip = ToSKPath(clipPath.Clip);
                if (skPathClip is { }) skPathResult = Op(skPathResult, skPathClip, SkiaSharp.SKPathOp.Intersect);
            }

            if (clipPath.Transform is { })
            {
                var skMatrix = ToSKMatrix(clipPath.Transform.Value);
                skPathResult.Transform(skMatrix);
            }
        }

        return skPathResult;
    }

    public SkiaSharp.SKPicture? ToSKPicture(SKPicture? picture, HairlineMode hairlineMode = HairlineMode.None)
    {
        if (picture is null)
        {
            return null;
        }

        var skRect = ToSKRect(picture.CullRect);
        using var skPictureRecorder = new SkiaSharp.SKPictureRecorder();
        using var skCanvas = skPictureRecorder.BeginRecording(skRect);

        Draw(picture, skCanvas, hairlineMode);

        return skPictureRecorder.EndRecording();
    }

    /// <summary>
    /// Returns <paramref name="result"/>, and keeps the arguments of the SkiaSharp call that made it alive until then.
    /// SkiaSharp passes only the native handle of an argument and does not keep the argument itself alive. Without this,
    /// the garbage collector can free a temporary argument while the native call still reads it, which ends the process
    /// with an access violation. The same holds for each GC.KeepAlive in this class.
    /// </summary>
    private static T KeepAlive<T>(T result, object? argument1, object? argument2 = null, object? argument3 = null)
    {
        GC.KeepAlive(argument1);
        GC.KeepAlive(argument2);
        GC.KeepAlive(argument3);
        return result;
    }

    private static SkiaSharp.SKPath Op(SkiaSharp.SKPath path, SkiaSharp.SKPath other, SkiaSharp.SKPathOp operation)
    {
        return KeepAlive(path.Op(other, operation), path, other);
    }

    public void Draw(CanvasCommand canvasCommand, SkiaSharp.SKCanvas skCanvas, HairlineMode hairlineMode = HairlineMode.None)
    {
        switch (canvasCommand)
        {
            case ClipPathCanvasCommand clipPathCanvasCommand:
            {
                if (clipPathCanvasCommand.ClipPath is { })
                {
                    var path = ToSKPath(clipPathCanvasCommand.ClipPath);
                    var operation = ToSKClipOperation(clipPathCanvasCommand.Operation);
                    var antialias = clipPathCanvasCommand.Antialias;
                    skCanvas.ClipPath(path, operation, antialias);
                    GC.KeepAlive(path);
                }
                break;
            }
            case ClipRectCanvasCommand clipRectCanvasCommand:
            {
                var rect = ToSKRect(clipRectCanvasCommand.Rect);
                var operation = ToSKClipOperation(clipRectCanvasCommand.Operation);
                var antialias = clipRectCanvasCommand.Antialias;
                skCanvas.ClipRect(rect, operation, antialias);
                break;
            }
            case SaveCanvasCommand _:
            {
                skCanvas.Save();
                break;
            }
            case RestoreCanvasCommand _:
            {
                skCanvas.Restore();
                break;
            }
            case SetMatrixCanvasCommand setMatrixCanvasCommand:
            {
                var matrix = ToSKMatrix(setMatrixCanvasCommand.Matrix);
                skCanvas.SetMatrix(matrix);
                break;
            }
            case SaveLayerCanvasCommand saveLayerCanvasCommand:
            {
                if (saveLayerCanvasCommand.Paint is { })
                {
                    var paint = ToSKPaint(saveLayerCanvasCommand.Paint);
                    skCanvas.SaveLayer(paint);
                    GC.KeepAlive(paint);
                }
                else
                {
                    skCanvas.SaveLayer();
                }
                break;
            }
            case DrawImageCanvasCommand drawImageCanvasCommand:
            {
                if (drawImageCanvasCommand.Image is { })
                {
                    var image = ToSKImage(drawImageCanvasCommand.Image);
                    var source = ToSKRect(drawImageCanvasCommand.Source);
                    var dest = ToSKRect(drawImageCanvasCommand.Dest);
                    var paint = ToSKPaint(drawImageCanvasCommand.Paint);
                    skCanvas.DrawImage(image, source, dest, paint);
                    GC.KeepAlive(image);
                    GC.KeepAlive(paint);
                }
                break;
            }
            case DrawPathCanvasCommand drawPathCanvasCommand:
            {
                if (drawPathCanvasCommand.Path is not null && drawPathCanvasCommand.Paint is not null)
                {
                    var path = ToSKPath(drawPathCanvasCommand.Path);
                    var paint = ToSKPaint(drawPathCanvasCommand.Paint);

                    if (paint != null && hairlineMode != HairlineMode.None)
                        ApplyHairlineForThinStrokes(skCanvas, paint, hairlineMode);

                    skCanvas.DrawPath(path, paint);
                    GC.KeepAlive(path);
                    GC.KeepAlive(paint);
                }
                break;
            }
            case DrawTextBlobCanvasCommand drawPositionedTextCanvasCommand:
            {
                if (drawPositionedTextCanvasCommand.TextBlob?.Points is { } && drawPositionedTextCanvasCommand.Paint is { })
                {
                    var text = drawPositionedTextCanvasCommand.TextBlob.Text;
                    var points = ToSKPoints(drawPositionedTextCanvasCommand.TextBlob.Points);
                    var paint = ToSKPaint(drawPositionedTextCanvasCommand.Paint);
                    var font = paint?.ToFont();
                    var textBlob = SkiaSharp.SKTextBlob.CreatePositioned(text, font, points);
                    skCanvas.DrawText(textBlob, 0, 0, paint);
                    GC.KeepAlive(font);
                    GC.KeepAlive(textBlob);
                    GC.KeepAlive(paint);
                }
                break;
            }
            case DrawTextCanvasCommand drawTextCanvasCommand:
            {
                if (drawTextCanvasCommand.Paint is { })
                {
                    var text = drawTextCanvasCommand.Text;
                    var x = drawTextCanvasCommand.X;
                    var y = drawTextCanvasCommand.Y;
                    var paint = ToSKPaint(drawTextCanvasCommand.Paint);
                    skCanvas.DrawText(text, x, y, paint);
                    GC.KeepAlive(paint);
                }
                break;
            }
            case DrawTextOnPathCanvasCommand drawTextOnPathCanvasCommand:
            {
                if (drawTextOnPathCanvasCommand.Path is { } && drawTextOnPathCanvasCommand.Paint is { })
                {
                    var text = drawTextOnPathCanvasCommand.Text;
                    var path = ToSKPath(drawTextOnPathCanvasCommand.Path);
                    var hOffset = drawTextOnPathCanvasCommand.HOffset;
                    var vOffset = drawTextOnPathCanvasCommand.VOffset;
                    var paint = ToSKPaint(drawTextOnPathCanvasCommand.Paint);
                    skCanvas.DrawTextOnPath(text, path, hOffset, vOffset, paint);
                    GC.KeepAlive(path);
                    GC.KeepAlive(paint);
                }
                break;
            }
        }
    }

    private void ApplyHairlineForThinStrokes(SKCanvas skCanvas, SkiaSharp.SKPaint paint, HairlineMode hairlineMode)
    {
        if (hairlineMode == HairlineMode.None)
            return;

        if (paint is not { StrokeWidth: > 0f, Style: SkiaSharp.SKPaintStyle.Stroke or SkiaSharp.SKPaintStyle.StrokeAndFill })
            return;

        if (hairlineMode == HairlineMode.Always)
        {
            paint.IsAntialias = true;
            paint.StrokeWidth = 0f;
            return;
        }

        var matrix = skCanvas.TotalMatrix;
        var scale = Math.Sqrt(
            Math.Min(matrix.ScaleX * matrix.ScaleX + matrix.SkewY * matrix.SkewY,
                matrix.SkewX * matrix.SkewX + matrix.ScaleY * matrix.ScaleY));

        if (scale <= 0f)
        {
            scale = 1f;
        }

        var scaledStrokeWidth = paint.StrokeWidth * scale;
        if (scaledStrokeWidth < 1f)
        {
            paint.IsAntialias = true;
            paint.StrokeWidth = 0f;
        }
    }

    public void Draw(SKPicture picture, SkiaSharp.SKCanvas skCanvas, HairlineMode hairlineMode = HairlineMode.None)
    {
        if (picture.Commands is null)
        {
            return;
        }

        foreach (var canvasCommand in picture.Commands)
        {
            Draw(canvasCommand, skCanvas, hairlineMode);
        }
    }
}
#endif

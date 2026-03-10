using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using Microsoft.Win32;

using Emgu.CV;
using Emgu.CV.Structure;

namespace AOCI_LAB_NO4;

/// <summary>
/// АОЦИ :: Лабораторная работа №4
/// </summary>
public partial class MainWindow {
    private Image<Bgr, byte>? _sourceImage, _previousResultImage, _appliedResultImage, _nextResultImage;

    private readonly byte[] _gammaLut = new byte[256];
    private readonly double[] _gammaValues = [0.25, 0.5, 1, 2.2, 4];

    private float _posterizeInterval = 64F;
    private int _posterizeLevels = 4;
    private double _currentGammaValue = 2.2;

    private double _scaleFactorX = 1.0, _scaleFactorY = 1.0;

    private double _translateX, _translateY;
    private double _inverseScaleX = 1.0, _inverseScaleY = 1.0;
    private double _skewKx, _skewKy;
    private double _rotateDegrees;

    private double _waveAmplitude, _waveFrequency = 0.05;
    private double _glassAmplitude, _glassFrequency = 0.05;

    public MainWindow() {
        InitializeComponent();
    }

    private void Initialize() {
        CalculateGammaLut(_currentGammaValue);
        _previousResultImage = _sourceImage;
        _appliedResultImage = _sourceImage;
        _nextResultImage = _sourceImage;
        InvertImageButton.IsEnabled = true;
        GrayscaleAverageButton.IsEnabled = true;
        GrayscaleLumaRecButton.IsEnabled = true;
        MainImage.Source = ToBitmapImage(_sourceImage!);
        SaveImageButton.IsEnabled = true;
        BrightnessSlider.IsEnabled = true;
        ContrastSlider.IsEnabled = true;
        RedChannelSlider.IsEnabled = true;
        GreenChannelSlider.IsEnabled = true;
        BlueChannelSlider.IsEnabled = true;
        SepiaFilterButton.IsEnabled = true;
        PosterizeLevelsSlider.IsEnabled = true;
        PosterizeFilterButton.IsEnabled = true;
        GammaCorrectionFilterButton.IsEnabled = true;
        GammaValuesComboBox.IsEnabled = true;
        GammaValuesComboBox.ItemsSource = _gammaValues;
        GammaValuesComboBox.SelectedItem = _currentGammaValue;
        SaturationSlider.IsEnabled = true;
        HueHsvImageSlider.IsEnabled = true;
        SaturationHsvImageSlider.IsEnabled = true;
        ValueHsvImageSlider.IsEnabled = true;
        TranslateXSlider.IsEnabled = true;
        TranslateYSlider.IsEnabled = true;
        ScaleXSlider.IsEnabled = true;
        ScaleYSlider.IsEnabled = true;
        SkewXSlider.IsEnabled = true;
        SkewYSlider.IsEnabled = true;
        RotateSlider.IsEnabled = true;
        AverageFilterButton.IsEnabled = true;
        PixelWideningButton.IsEnabled = true;
        InverseTranslateXSlider.IsEnabled = true;
        InverseTranslateYSlider.IsEnabled = true;
        InverseScaleXSlider.IsEnabled = true;
        InverseScaleYSlider.IsEnabled = true;
        InverseSkewXSlider.IsEnabled = true;
        InverseSkewYSlider.IsEnabled = true;
        InverseRotateSlider.IsEnabled = true;
        ApplyInverseNearestButton.IsEnabled = true;
        ApplyInverseBilinearButton.IsEnabled = true;
        WaveAmplitudeSlider.IsEnabled = true;
        WaveFrequencySlider.IsEnabled = true;
        ApplyWaveEffectButton.IsEnabled = true;
        GlassAmplitudeSlider.IsEnabled = true;
        GlassFrequencySlider.IsEnabled = true;
        ApplyGlassEffectButton.IsEnabled = true;
        UndoButton.IsEnabled = true;
        RedoButton.IsEnabled = true;
        ResetButton.IsEnabled = true;
        KernelCell00.IsEnabled = true;
        KernelCell01.IsEnabled = true;
        KernelCell02.IsEnabled = true;
        KernelCell10.IsEnabled = true;
        KernelCell11.IsEnabled = true;
        KernelCell12.IsEnabled = true;
        KernelCell20.IsEnabled = true;
        KernelCell21.IsEnabled = true;
        KernelCell22.IsEnabled = true;
        ApplyCustomKernelGrayButton.IsEnabled = true;
        ApplyCustomKernelColorButton.IsEnabled = true;
        ApplyBoxBlurGrayButton.IsEnabled = true;
        ApplyBoxBlurColorButton.IsEnabled = true;
        ApplyGaussianBlurGrayButton.IsEnabled = true;
        ApplyGaussianBlurColorButton.IsEnabled = true;
        ApplySharpenGrayButton.IsEnabled = true;
        ApplySharpenColorButton.IsEnabled = true;
        ApplyMedianFilterGrayButton.IsEnabled = true;
        ApplySobelHorizontalButton.IsEnabled = true;
        ApplySobelVerticalButton.IsEnabled = true;
        ApplySobelCombinedButton.IsEnabled = true;
    }

    private BitmapSource ToBitmapImage(Image<Bgr, byte> image)
        => BitmapSource.Create(image.Width, image.Height, 96, 96, PixelFormats.Bgr24, null, image.Mat.DataPointer, image.Mat.Step * image.Height, image.Mat.Step);

    private BitmapSource ToBitmapImage(Image<Gray, byte> image)
        => BitmapSource.Create(image.Width, image.Height, 96, 96, PixelFormats.Gray8, null, image.Mat.DataPointer, image.Mat.Step * image.Height, image.Mat.Step);

    private Image<Gray, byte> ConvertToGray(Image<Bgr, byte> image) {
        Image<Gray, byte> grayImage = new Image<Gray, byte>(image.Width, image.Height);
        for (int y = 0; y < image.Height; y++) {
            for (int x = 0; x < image.Width; x++) {
                byte b = image.Data[y, x, 0];
                byte g = image.Data[y, x, 1];
                byte r = image.Data[y, x, 2];
                grayImage.Data[y, x, 0] = (byte)(r * 0.299 + g * 0.587 + b * 0.114);
            }
        }
        return grayImage;
    }

    private Image<Bgr, byte> GrayToBgr(Image<Gray, byte> grayImage) {
        Image<Bgr, byte> bgrImage = new Image<Bgr, byte>(grayImage.Width, grayImage.Height);
        for (int y = 0; y < grayImage.Height; y++) {
            for (int x = 0; x < grayImage.Width; x++) {
                byte val = grayImage.Data[y, x, 0];
                bgrImage.Data[y, x, 0] = val;
                bgrImage.Data[y, x, 1] = val;
                bgrImage.Data[y, x, 2] = val;
            }
        }
        return bgrImage;
    }

    private Image<Bgr, byte> ToEmguImage(BitmapSource source) {
        FormatConvertedBitmap safeSource = new FormatConvertedBitmap();
        safeSource.BeginInit();
        safeSource.Source = source;
        safeSource.DestinationFormat = PixelFormats.Bgr24;
        safeSource.EndInit();
        Image<Bgr, byte> resultImage = new Image<Bgr, byte>(safeSource.PixelWidth, safeSource.PixelHeight);
        safeSource.CopyPixels(new Int32Rect(0, 0, safeSource.PixelWidth, safeSource.PixelHeight), resultImage.Mat.DataPointer, resultImage.Mat.Step * resultImage.Mat.Height, resultImage.Mat.Step);
        return resultImage;
    }

    private void CalculateGammaLut(double currentGamma) {
        double inverseGamma = 1 / currentGamma;
        for (int i = 0; i < 256; ++i) {
            _gammaLut[i] = (byte)Math.Min(255, Math.Max(0, Math.Pow(i / 255.0, inverseGamma) * 255));
        }
    }

    private double[,] ReadKernelFromUI() {
        double[,] kernel = new double[3, 3];
        try {
            kernel[0, 0] = double.Parse(KernelCell00.Text);
            kernel[0, 1] = double.Parse(KernelCell01.Text);
            kernel[0, 2] = double.Parse(KernelCell02.Text);
            kernel[1, 0] = double.Parse(KernelCell10.Text);
            kernel[1, 1] = double.Parse(KernelCell11.Text);
            kernel[1, 2] = double.Parse(KernelCell12.Text);
            kernel[2, 0] = double.Parse(KernelCell20.Text);
            kernel[2, 1] = double.Parse(KernelCell21.Text);
            kernel[2, 2] = double.Parse(KernelCell22.Text);
        }
        catch (Exception) {
            MessageBox.Show("Ошибка: введите корректные числовые значения во все ячейки ядра.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
            return null!;
        }
        return kernel;
    }

    #region Button Click Handlers

    private void OpenImageButton_OnClick(object sender, RoutedEventArgs e) {
        OpenFileDialog openFileDialog = new() { Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
        if (openFileDialog.ShowDialog() == true) {
            _sourceImage = new Image<Bgr, byte>(openFileDialog.FileName);
            Initialize();
        }
    }

    private void SaveImageButton_OnClick(object sender, RoutedEventArgs e) {
        SaveFileDialog saveFileDialog = new() { Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
        if (saveFileDialog.ShowDialog() == true) {
            try {
                BitmapSource currentResultImage = (BitmapSource)MainImage.Source;
                Image<Bgr, byte> imageToSave = ToEmguImage(currentResultImage);
                imageToSave.Save(saveFileDialog.FileName);
                MessageBox.Show("Изображение успешно сохранено!", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) {
                MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void InvertImageButton_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = InvertImage(_previousResultImage!);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void GrayscaleAverageButton_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = GrayscaleAverage(_previousResultImage!);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void GrayscaleLumaRec601Button_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = GrayscaleLumaRec601(_previousResultImage!);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void BrightnessSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        int brightnessFactor = (int)e.NewValue;
        _previousResultImage = _appliedResultImage;
        if (_sourceImage != null) {
            _appliedResultImage = AdjustBrightness(_appliedResultImage!, brightnessFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void ContrastSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double contrastFactor = e.NewValue;
        _previousResultImage = _appliedResultImage;
        if (_sourceImage != null) {
            _appliedResultImage = AdjustContrast(_appliedResultImage!, contrastFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void RedChannelSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        int redFactor = (int)e.NewValue;
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = AdjustRedChannel(_appliedResultImage!, redFactor);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void GreenChannelSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        int greenFactor = (int)e.NewValue;
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = AdjustGreenChannel(_appliedResultImage!, greenFactor);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void BlueChannelSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double blueFactor = e.NewValue;
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = AdjustBlueChannel(_appliedResultImage!, blueFactor);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void SepiaFilterButton_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplySepiaFilter(_appliedResultImage!);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void PosterizeLevelsSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _posterizeLevels = (int)e.NewValue;
        _posterizeInterval = 255F / (_posterizeLevels - 1);
        CurrentPosterizeLevelLabel.Content = _posterizeLevels.ToString();
    }

    private void PosterizeFilterButton_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = PosterizeImage(_appliedResultImage!);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void GammaCorrectionFilterButton_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplyGammaCorrection(_appliedResultImage!);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void GammaValuesComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e) {
        if (GammaValuesComboBox.SelectedItem is double selectedGamma) {
            _currentGammaValue = selectedGamma;
            CalculateGammaLut(_currentGammaValue);
        }
    }

    private void SaturationSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double saturationFactor = e.NewValue;
        if (_sourceImage != null) {
            _appliedResultImage = AdjustSaturation(_sourceImage, saturationFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void HueHsvImageSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double hueFactor = e.NewValue;
        if (_sourceImage != null) {
            _previousResultImage = _appliedResultImage;
            _appliedResultImage = AdjustHueInHsv(_appliedResultImage!, hueFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void SaturationHsvImageSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double saturationFactor = e.NewValue;
        if (_sourceImage != null) {
            _previousResultImage = _appliedResultImage;
            _appliedResultImage = AdjustSaturationInHsv(_appliedResultImage!, saturationFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void ValueHsvImageSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double valueFactor = e.NewValue;
        if (_sourceImage != null) {
            _previousResultImage = _appliedResultImage;
            _appliedResultImage = AdjustValueInHsv(_appliedResultImage!, valueFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void TranslateXSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double xOffsetFactor = e.NewValue;
        if (_appliedResultImage != null) {
            _appliedResultImage = TranslateX(_appliedResultImage, xOffsetFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
        }
    }

    private void TranslateYSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double yOffsetFactor = e.NewValue;
        if (_appliedResultImage != null) {
            _appliedResultImage = TranslateY(_appliedResultImage, yOffsetFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
        }
    }

    private void ScaleXSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _scaleFactorX = e.NewValue;
        if (_appliedResultImage != null) {
            _appliedResultImage = ScaleX(_appliedResultImage, _scaleFactorX);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
        }
    }

    private void ScaleYSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _scaleFactorY = e.NewValue;
        if (_appliedResultImage != null) {
            _appliedResultImage = ScaleY(_appliedResultImage, _scaleFactorY);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
        }
    }

    private void SkewXSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double xSkewFactor = e.NewValue;
        if (_appliedResultImage != null) {
            _appliedResultImage = SkewX(_appliedResultImage, xSkewFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
        }
    }

    private void SkewYSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double ySkewFactor = e.NewValue;
        if (_appliedResultImage != null) {
            _appliedResultImage = SkewY(_appliedResultImage, ySkewFactor);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
        }
    }

    private void RotateSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        double angleDegrees = e.NewValue;
        double angleRadians = angleDegrees * Math.PI / 180.0;
        if (_sourceImage != null) {
            _appliedResultImage = RotateByCenter(_sourceImage, angleRadians);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
        }
    }

    private void AverageFilterButton_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = AveragedFiltering(_appliedResultImage!);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void PixelWideningButton_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = PixelWideningFiltering(_appliedResultImage!);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void InverseTranslateXSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _translateX = e.NewValue;
    }

    private void InverseTranslateYSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _translateY = e.NewValue;
    }

    private void InverseScaleXSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _inverseScaleX = e.NewValue;
    }

    private void InverseScaleYSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _inverseScaleY = e.NewValue;
    }

    private void InverseSkewXSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _skewKx = e.NewValue;
    }

    private void InverseSkewYSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _skewKy = e.NewValue;
    }

    private void InverseRotateSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _rotateDegrees = e.NewValue;
    }

    private void ApplyInverseNearestButton_OnClick(object sender, RoutedEventArgs e) {
        if (_sourceImage != null) {
            _previousResultImage = _appliedResultImage;
            _appliedResultImage = InverseTransformNearest(_sourceImage, _translateX, _translateY, _inverseScaleX, _inverseScaleY, _skewKx, _skewKy, _rotateDegrees);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void ApplyInverseBilinearButton_OnClick(object sender, RoutedEventArgs e) {
        if (_sourceImage != null) {
            _previousResultImage = _appliedResultImage;
            _appliedResultImage = InverseTransformBilinear(_sourceImage, _translateX, _translateY, _inverseScaleX, _inverseScaleY, _skewKx, _skewKy, _rotateDegrees);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void WaveAmplitudeSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _waveAmplitude = e.NewValue;
    }

    private void WaveFrequencySlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _waveFrequency = e.NewValue;
    }

    private void ApplyWaveEffectButton_OnClick(object sender, RoutedEventArgs e) {
        if (_sourceImage != null) {
            _previousResultImage = _appliedResultImage;
            _appliedResultImage = ApplyWaveEffect(_sourceImage, _waveAmplitude, _waveFrequency);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }

    private void GlassAmplitudeSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _glassAmplitude = e.NewValue;
    }

    private void GlassFrequencySlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
        _glassFrequency = e.NewValue;
    }

    private void ApplyGlassEffectButton_OnClick(object sender, RoutedEventArgs e) {
        if (_sourceImage != null) {
            _previousResultImage = _appliedResultImage;
            _appliedResultImage = ApplyGlassEffect(_sourceImage, _glassAmplitude, _glassFrequency);
            MainImage.Source = ToBitmapImage(_appliedResultImage);
            _nextResultImage = _appliedResultImage;
        }
    }
    
    private void ApplyCustomKernelGrayButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        double[,] kernel = ReadKernelFromUI();
        if (kernel == null!) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplyCustomKernelGray(_appliedResultImage, kernel);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }
    
    private void ApplyCustomKernelColorButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        double[,] kernel = ReadKernelFromUI();
        if (kernel == null!) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplyCustomKernelColor(_appliedResultImage, kernel);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplyBoxBlurGrayButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplyBoxBlurGray(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplyBoxBlurColorButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplyBoxBlurColor(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplyGaussianBlurGrayButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplyGaussianBlurGray(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplyGaussianBlurColorButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplyGaussianBlurColor(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplySharpenGrayButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplySharpenGray(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplySharpenColorButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplySharpenColor(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplyMedianFilterGrayButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplyMedianFilterGray(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplySobelHorizontalButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplySobelHorizontal(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplySobelVerticalButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplySobelVertical(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void ApplySobelCombinedButton_OnClick(object sender, RoutedEventArgs e) {
        if (_appliedResultImage == null) {
            return;
        }
        _previousResultImage = _appliedResultImage;
        _appliedResultImage = ApplySobelCombined(_appliedResultImage);
        MainImage.Source = ToBitmapImage(_appliedResultImage);
        _nextResultImage = _appliedResultImage;
    }

    private void UndoFilterButton_OnClick(object sender, RoutedEventArgs e) {
        _appliedResultImage = _previousResultImage;
        MainImage.Source = ToBitmapImage(_appliedResultImage!);
    }

    private void RedoFilterButton_OnClick(object sender, RoutedEventArgs e) {
        _appliedResultImage = _nextResultImage;
        MainImage.Source = ToBitmapImage(_appliedResultImage!);
    }

    private void ResetFilterButton_OnClick(object sender, RoutedEventArgs e) {
        _previousResultImage = _sourceImage;
        _appliedResultImage = _sourceImage;
        _nextResultImage = _sourceImage;
        MainImage.Source = ToBitmapImage(_sourceImage!);
        BrightnessSlider.Value = 0;
        ContrastSlider.Value = 1;
        RedChannelSlider.Value = 0;
        GreenChannelSlider.Value = 0;
        BlueChannelSlider.Value = 0;
        PosterizeLevelsSlider.Value = 4;
        SaturationSlider.Value = 1;
        HueHsvImageSlider.Value = 179;
        SaturationHsvImageSlider.Value = 1;
        ValueHsvImageSlider.Value = 1;
        TranslateXSlider.Value = 0;
        TranslateYSlider.Value = 0;
        ScaleXSlider.Value = 1.0;
        ScaleYSlider.Value = 1.0;
        SkewXSlider.Value = 0;
        SkewYSlider.Value = 0;
        RotateSlider.Value = 0;
        InverseTranslateXSlider.Value = 0;
        InverseTranslateYSlider.Value = 0;
        InverseScaleXSlider.Value = 1.0;
        InverseScaleYSlider.Value = 1.0;
        InverseSkewXSlider.Value = 0;
        InverseSkewYSlider.Value = 0;
        InverseRotateSlider.Value = 0;
        WaveAmplitudeSlider.Value = 0;
        WaveFrequencySlider.Value = 0.05;
        GlassAmplitudeSlider.Value = 0;
        GlassFrequencySlider.Value = 0.05;
        KernelCell00.Text = "0";
        KernelCell01.Text = "0";
        KernelCell02.Text = "0";
        KernelCell10.Text = "0";
        KernelCell11.Text = "1";
        KernelCell12.Text = "0";
        KernelCell20.Text = "0";
        KernelCell21.Text = "0";
        KernelCell22.Text = "0";
    }

    #endregion

    #region Image Processing Methods

    private Image<Bgr, byte> InvertImage(Image<Bgr, byte> previousImage) {
        Image<Bgr, byte> invertedImage = previousImage.Clone();
        for (int y = 0; y < invertedImage.Rows; ++y) {
            for (int x = 0; x < invertedImage.Cols; ++x) {
                Bgr pixel = invertedImage[y, x];
                pixel.Blue = (byte)(255 - pixel.Blue);
                pixel.Green = (byte)(255 - pixel.Green);
                pixel.Red = (byte)(255 - pixel.Red);
                invertedImage[y, x] = pixel;
            }
        }
        return invertedImage;
    }

    private Image<Bgr, byte> GrayscaleAverage(Image<Bgr, byte> previousImage) {
        Image<Bgr, byte> grayscaleImage = previousImage.Clone();
        for (int y = 0; y < grayscaleImage.Rows; ++y) {
            for (int x = 0; x < grayscaleImage.Cols; ++x) {
                Bgr pixel = grayscaleImage[y, x];
                byte grayValue = (byte)((pixel.Red + pixel.Green + pixel.Blue) / 3);
                grayscaleImage[y, x] = new Bgr(grayValue, grayValue, grayValue);
            }
        }
        return grayscaleImage;
    }

    private Image<Bgr, byte> GrayscaleLumaRec601(Image<Bgr, byte> previousImage) {
        Image<Bgr, byte> grayscaleImage = previousImage.Clone();
        for (int y = 0; y < grayscaleImage.Rows; ++y) {
            for (int x = 0; x < grayscaleImage.Cols; ++x) {
                Bgr pixel = grayscaleImage[y, x];
                byte grayValue = (byte)(pixel.Red * 0.299 + pixel.Green * 0.587 + pixel.Blue * 0.114);
                grayscaleImage[y, x] = new Bgr(grayValue, grayValue, grayValue);
            }
        }
        return grayscaleImage;
    }

    private Image<Bgr, byte> AdjustBrightness(Image<Bgr, byte> previousImage, int brightnessFactor) {
        Image<Bgr, byte> brightenedImage = previousImage.Clone();
        for (int y = 0; y < brightenedImage.Rows; ++y) {
            for (int x = 0; x < brightenedImage.Cols; ++x) {
                Bgr pixel = brightenedImage[y, x];
                int b = (int)pixel.Blue + brightnessFactor;
                int g = (int)pixel.Green + brightnessFactor;
                int r = (int)pixel.Red + brightnessFactor;
                pixel.Blue = (byte)Math.Min(255, Math.Max(0, b));
                pixel.Green = (byte)Math.Min(255, Math.Max(0, g));
                pixel.Red = (byte)Math.Min(255, Math.Max(0, r));
                brightenedImage[y, x] = pixel;
            }
        }
        return brightenedImage;
    }

    private Image<Bgr, byte> AdjustContrast(Image<Bgr, byte> previousImage, double contrastFactor) {
        Image<Bgr, byte> contrastedImage = previousImage.Clone();
        for (int y = 0; y < contrastedImage.Rows; ++y) {
            for (int x = 0; x < contrastedImage.Cols; ++x) {
                Bgr pixel = contrastedImage[y, x];
                pixel.Blue = (byte)Math.Min(255, Math.Max(0, (pixel.Blue - 128) * contrastFactor + 128));
                pixel.Green = (byte)Math.Min(255, Math.Max(0, (pixel.Green - 128) * contrastFactor + 128));
                pixel.Red = (byte)Math.Min(255, Math.Max(0, (pixel.Red - 128) * contrastFactor + 128));
                contrastedImage[y, x] = pixel;
            }
        }
        return contrastedImage;
    }

    private Image<Bgr, byte> AdjustRedChannel(Image<Bgr, byte> previousImage, double redFactor) {
        Image<Bgr, byte> redAdjustedImage = previousImage.Clone();
        for (int y = 0; y < redAdjustedImage.Rows; ++y) {
            for (int x = 0; x < redAdjustedImage.Cols; ++x) {
                Bgr pixel = redAdjustedImage[y, x];
                pixel.Red = (byte)Math.Min(255, Math.Max(0, pixel.Red + redFactor));
                redAdjustedImage[y, x] = pixel;
            }
        }
        return redAdjustedImage;
    }

    private Image<Bgr, byte> AdjustGreenChannel(Image<Bgr, byte> previousImage, double greenFactor) {
        Image<Bgr, byte> greenAdjustedImage = previousImage.Clone();
        for (int y = 0; y < greenAdjustedImage.Rows; ++y) {
            for (int x = 0; x < greenAdjustedImage.Cols; ++x) {
                Bgr pixel = greenAdjustedImage[y, x];
                pixel.Green = (byte)Math.Min(255, Math.Max(0, pixel.Green + greenFactor));
                greenAdjustedImage[y, x] = pixel;
            }
        }
        return greenAdjustedImage;
    }

    private Image<Bgr, byte> AdjustBlueChannel(Image<Bgr, byte> previousImage, double blueFactor) {
        Image<Bgr, byte> blueAdjustedImage = previousImage.Clone();
        for (int y = 0; y < blueAdjustedImage.Rows; ++y) {
            for (int x = 0; x < blueAdjustedImage.Cols; ++x) {
                Bgr pixel = blueAdjustedImage[y, x];
                pixel.Blue = (byte)Math.Min(255, Math.Max(0, pixel.Blue + blueFactor));
                blueAdjustedImage[y, x] = pixel;
            }
        }
        return blueAdjustedImage;
    }

    private Image<Bgr, byte> ApplySepiaFilter(Image<Bgr, byte> previousImage) {
        Image<Bgr, byte> sepiaFilterImage = previousImage.Clone();
        for (int y = 0; y < sepiaFilterImage.Rows; ++y) {
            for (int x = 0; x < sepiaFilterImage.Cols; ++x) {
                Bgr pixel = sepiaFilterImage[y, x];
                pixel.Red = pixel.Red * 0.393 + pixel.Green * 0.769 + pixel.Blue * 0.189;
                pixel.Green = pixel.Red * 0.349 + pixel.Green * 0.686 + pixel.Blue * 0.168;
                pixel.Blue = pixel.Red * 0.272 + pixel.Green * 0.534 + pixel.Blue * 0.131;
                sepiaFilterImage[y, x] = pixel;
            }
        }
        return sepiaFilterImage;
    }

    private Image<Bgr, byte> PosterizeImage(Image<Bgr, byte> previousImage) {
        Image<Bgr, byte> posterizedImage = previousImage.Clone();
        for (int y = 0; y < posterizedImage.Rows; ++y) {
            for (int x = 0; x < posterizedImage.Cols; ++x) {
                Bgr pixel = posterizedImage[y, x];
                pixel.Red = (byte)(Math.Round(pixel.Red / _posterizeInterval) * _posterizeInterval);
                pixel.Green = (byte)(Math.Round(pixel.Green / _posterizeInterval) * _posterizeInterval);
                pixel.Blue = (byte)(Math.Round(pixel.Blue / _posterizeInterval) * _posterizeInterval);
                posterizedImage[y, x] = pixel;
            }
        }
        return posterizedImage;
    }

    private Image<Bgr, byte> ApplyGammaCorrection(Image<Bgr, byte> previousImage) {
        Image<Bgr, byte> gammaCorrectedImage = previousImage.Clone();
        for (int y = 0; y < gammaCorrectedImage.Rows; ++y) {
            for (int x = 0; x < gammaCorrectedImage.Cols; ++x) {
                Bgr pixel = gammaCorrectedImage[y, x];
                pixel.Red = _gammaLut[(byte)pixel.Red];
                pixel.Green = _gammaLut[(byte)pixel.Green];
                pixel.Blue = _gammaLut[(byte)pixel.Blue];
                gammaCorrectedImage[y, x] = pixel;
            }
        }
        return gammaCorrectedImage;
    }

    private Image<Bgr, byte> AdjustSaturation(Image<Bgr, byte> previousImage, double saturationFactor) {
        Image<Bgr, byte> saturationAdjustedImage = previousImage.Clone();
        for (int y = 0; y < saturationAdjustedImage.Rows; ++y) {
            for (int x = 0; x < saturationAdjustedImage.Cols; ++x) {
                Bgr pixel = saturationAdjustedImage[y, x];
                double grayValue = (pixel.Red * 0.299 + pixel.Green * 0.587 + pixel.Blue * 0.114);
                pixel.Red = (byte)Math.Min(255, Math.Max(0, grayValue + (pixel.Red - grayValue) * saturationFactor));
                pixel.Green = (byte)Math.Min(255, Math.Max(0, grayValue + (pixel.Green - grayValue) * saturationFactor));
                pixel.Blue = (byte)Math.Min(255, Math.Max(0, grayValue + (pixel.Blue - grayValue) * saturationFactor));
                saturationAdjustedImage[y, x] = pixel;
            }
        }
        return saturationAdjustedImage;
    }

    private Image<Bgr, byte> AdjustHueInHsv(Image<Bgr, byte> previousImage, double hueFactor) {
        Image<Hsv, byte> hsvImage = previousImage.Convert<Hsv, byte>();
        for (int y = 0; y < hsvImage.Rows; ++y) {
            for (int x = 0; x < hsvImage.Cols; ++x) {
                Hsv pixel = hsvImage[y, x];
                pixel.Hue = (byte)((pixel.Hue + hueFactor) % 180);
                hsvImage[y, x] = pixel;
            }
        }
        return hsvImage.Convert<Bgr, byte>();
    }

    private Image<Bgr, byte> AdjustSaturationInHsv(Image<Bgr, byte> previousImage, double saturationFactor) {
        Image<Hsv, byte> hsvImage = previousImage.Convert<Hsv, byte>();
        for (int y = 0; y < hsvImage.Rows; ++y) {
            for (int x = 0; x < hsvImage.Cols; ++x) {
                Hsv pixel = hsvImage[y, x];
                pixel.Satuation = Math.Min(255, Math.Max(0, pixel.Satuation + saturationFactor));
                hsvImage[y, x] = pixel;
            }
        }
        return hsvImage.Convert<Bgr, byte>();
    }

    private Image<Bgr, byte> AdjustValueInHsv(Image<Bgr, byte> previousImage, double valueFactor) {
        Image<Hsv, byte> hsvImage = previousImage.Convert<Hsv, byte>();
        for (int y = 0; y < hsvImage.Rows; ++y) {
            for (int x = 0; x < hsvImage.Cols; ++x) {
                Hsv pixel = hsvImage[y, x];
                pixel.Value = Math.Min(255, Math.Max(0, pixel.Value + valueFactor));
                hsvImage[y, x] = pixel;
            }
        }
        return hsvImage.Convert<Bgr, byte>();
    }

    private Image<Bgr, byte> TranslateX(Image<Bgr, byte> previousImage, double xOffset) {
        Image<Bgr, byte> translatedImage = previousImage.Clone();
        for (int y = 0; y < previousImage.Rows; ++y) {
            for (int x = 0; x < previousImage.Cols; ++x) {
                int sourceX = (int)(x - xOffset);
                if (sourceX >= 0 && sourceX < previousImage.Cols) {
                    translatedImage[y, x] = previousImage[y, sourceX];
                }
                else {
                    translatedImage[y, x] = new Bgr(0, 0, 0);
                }
            }
        }
        return translatedImage;
    }

    private Image<Bgr, byte> TranslateY(Image<Bgr, byte> previousImage, double yOffset) {
        Image<Bgr, byte> translatedImage = previousImage.Clone();
        for (int y = 0; y < previousImage.Rows; ++y) {
            for (int x = 0; x < previousImage.Cols; ++x) {
                int sourceY = (int)(y - yOffset);
                if (sourceY >= 0 && sourceY < previousImage.Rows) {
                    translatedImage[y, x] = previousImage[sourceY, x];
                }
                else {
                    translatedImage[y, x] = new Bgr(0, 0, 0);
                }
            }
        }
        return translatedImage;
    }

    private Image<Bgr, byte> ScaleX(Image<Bgr, byte> previousImage, double xScaleFactor) {
        int newWidth = (int)(previousImage.Width * xScaleFactor);
        if (newWidth <= 0) newWidth = 1;
        Image<Bgr, byte> scaledImage = new Image<Bgr, byte>(newWidth, previousImage.Height);
        for (int y = 0; y < previousImage.Rows; ++y) {
            for (int x = 0; x < newWidth; ++x) {
                int sourceX = (int)(x / xScaleFactor);
                if (sourceX >= 0 && sourceX < previousImage.Cols) {
                    scaledImage[y, x] = previousImage[y, sourceX];
                }
            }
        }
        return scaledImage;
    }

    private Image<Bgr, byte> ScaleY(Image<Bgr, byte> previousImage, double yScaleFactor) {
        int newHeight = (int)(previousImage.Height * yScaleFactor);
        if (newHeight <= 0) newHeight = 1;
        Image<Bgr, byte> scaledImage = new Image<Bgr, byte>(previousImage.Width, newHeight);
        for (int y = 0; y < newHeight; ++y) {
            for (int x = 0; x < previousImage.Cols; ++x) {
                int sourceY = (int)(y / yScaleFactor);
                if (sourceY >= 0 && sourceY < previousImage.Rows) {
                    scaledImage[y, x] = previousImage[sourceY, x];
                }
            }
        }
        return scaledImage;
    }

    private Image<Bgr, byte> SkewX(Image<Bgr, byte> previousImage, double xSkewFactor) {
        int newWidth = (int)(previousImage.Width + Math.Abs(xSkewFactor) * previousImage.Height);
        Image<Bgr, byte> skewedImage = new Image<Bgr, byte>(newWidth, previousImage.Height);
        for (int y = 0; y < previousImage.Rows; ++y) {
            for (int x = 0; x < previousImage.Cols; ++x) {
                int newSkewedXPosition = (int)(x + xSkewFactor * y);
                if (newSkewedXPosition >= 0 && newSkewedXPosition < newWidth) {
                    skewedImage[y, newSkewedXPosition] = previousImage[y, x];
                }
            }
        }
        return skewedImage;
    }

    private Image<Bgr, byte> SkewY(Image<Bgr, byte> previousImage, double ySkewFactor) {
        int newHeight = (int)(previousImage.Height + Math.Abs(ySkewFactor) * previousImage.Width);
        Image<Bgr, byte> skewedImage = new Image<Bgr, byte>(previousImage.Width, newHeight);
        for (int y = 0; y < previousImage.Rows; ++y) {
            for (int x = 0; x < previousImage.Cols; ++x) {
                int newSkewedYPosition = (int)(y + ySkewFactor * x);
                if (newSkewedYPosition >= 0 && newSkewedYPosition < newHeight) {
                    skewedImage[newSkewedYPosition, x] = previousImage[y, x];
                }
            }
        }
        return skewedImage;
    }

    private Image<Bgr, byte> RotateByCenter(Image<Bgr, byte> previousImage, double angle) {
        double cosA = Math.Cos(angle);
        double sinA = Math.Sin(angle);
        int currentWidth = previousImage.Width;
        int currentHeight = previousImage.Height;
        int newWidth = (int)(Math.Abs(currentWidth * cosA) + Math.Abs(currentHeight * sinA));
        int newHeight = (int)(Math.Abs(currentWidth * sinA) + Math.Abs(currentHeight * cosA));
        Image<Bgr, byte> rotatedImage = new Image<Bgr, byte>(newWidth, newHeight);
        double centerByX = currentWidth / 2.0;
        double centerByY = currentHeight / 2.0;
        double newCenterByX = newWidth / 2.0;
        double newCenterByY = newHeight / 2.0;
        for (int y = 0; y < newHeight; y++) {
            for (int x = 0; x < newWidth; x++) {
                double dx = x - newCenterByX;
                double dy = y - newCenterByY;
                double sx = dx * cosA + dy * sinA;
                double sy = -dx * sinA + dy * cosA;
                sx += centerByX;
                sy += centerByY;
                int ix = (int)sx;
                int iy = (int)sy;
                if (ix >= 0 && ix < currentWidth && iy >= 0 && iy < currentHeight) {
                    rotatedImage[y, x] = previousImage[iy, ix];
                }
                else {
                    rotatedImage[y, x] = new Bgr(0, 0, 0);
                }
            }
        }
        return rotatedImage;
    }

    private Image<Bgr, byte> AveragedFiltering(Image<Bgr, byte> previousImage, int neighborsTracingWindow = 3) {
        int currentWidth = previousImage.Width;
        int currentHeight = previousImage.Height;
        int r = neighborsTracingWindow / 2;
        Image<Bgr, byte> averagedFilteredImage = new Image<Bgr, byte>(currentWidth, currentHeight);
        for (int y = 0; y < currentHeight; y++) {
            for (int x = 0; x < currentWidth; x++) {
                double summaryBlue = 0, summaryGreen = 0, summaryRed = 0;
                int neighborsCount = 0;
                for (int dy = -r; dy <= r; dy++) {
                    for (int dx = -r; dx <= r; dx++) {
                        int neighborX = x + dx;
                        int neighborY = y + dy;
                        if (neighborX < 0 || neighborX >= currentWidth || neighborY < 0 || neighborY >= currentHeight) {
                            continue;
                        }
                        var pixel = previousImage[neighborY, neighborX];
                        summaryBlue += pixel.Blue;
                        summaryGreen += pixel.Green;
                        summaryRed += pixel.Red;
                        neighborsCount++;
                    }
                }
                averagedFilteredImage[y, x] = new Bgr(summaryBlue / neighborsCount, summaryGreen / neighborsCount, summaryRed / neighborsCount);
            }
        }
        return averagedFilteredImage;
    }

    private Image<Bgr, byte> PixelWideningFiltering(Image<Bgr, byte> previousImage) {
        int currentWidth = previousImage.Width;
        int currentHeight = previousImage.Height;
        int brushWidth = (int)Math.Ceiling(_scaleFactorX) + 1;
        if (brushWidth < 1) {
            brushWidth = 1;
        }
        int brushHeight = (int)Math.Ceiling(_scaleFactorY) + 1;
        if (brushHeight < 1) {
            brushHeight = 1;
        }
        int newWidth = (int)(_scaleFactorX * currentWidth);
        int newHeight = (int)(_scaleFactorY * currentHeight);
        Image<Bgr, byte> widenedImage = new Image<Bgr, byte>(newWidth, newHeight);
        for (int y = 0; y < currentHeight; y++) {
            for (int x = 0; x < currentWidth; x++) {
                Bgr color = previousImage[y, x];
                int newPixelX = (int)(x * _scaleFactorX);
                int newPixelY = (int)(y * _scaleFactorY);
                for (int dy = 0; dy < brushHeight; dy++) {
                    for (int dx = 0; dx < brushWidth; dx++) {
                        int px = newPixelX + dx;
                        int py = newPixelY + dy;
                        if (px >= 0 && px < newWidth && py >= 0 && py < newHeight) {
                            widenedImage[py, px] = color;
                        }
                    }
                }
            }
        }
        return widenedImage;
    }

    private Image<Bgr, byte> InverseTransformNearest(Image<Bgr, byte> previousImage, double dx, double dy, double sx, double sy, double kx, double ky, double angleDeg) {
        int currentWidth = previousImage.Width;
        int currentHeight = previousImage.Height;
        double angleRad = angleDeg * Math.PI / 180.0;
        double cosA = Math.Cos(-angleRad);
        double sinA = Math.Sin(-angleRad);
        double centerX = currentWidth / 2.0;
        double centerY = currentHeight / 2.0;
        Image<Bgr, byte> resultImage = new Image<Bgr, byte>(currentWidth, currentHeight);
        for (int yOut = 0; yOut < currentHeight; yOut++) {
            for (int xOut = 0; xOut < currentWidth; xOut++) {
                double x = xOut;
                double y = yOut;
                double rx = x - centerX;
                double ry = y - centerY;
                x = rx * cosA + ry * sinA + centerX;
                y = -rx * sinA + ry * cosA + centerY;
                double xAfterSkew = x - y * kx;
                double yAfterSkew = y - x * ky;
                x = xAfterSkew;
                y = yAfterSkew;
                x /= sx;
                y /= sy;
                x -= dx;
                y -= dy;
                int ix = (int)Math.Round(x);
                int iy = (int)Math.Round(y);
                if (ix >= 0 && ix < currentWidth && iy >= 0 && iy < currentHeight) {
                    resultImage[yOut, xOut] = previousImage[iy, ix];
                }
                else {
                    resultImage[yOut, xOut] = new Bgr(0, 0, 0);
                }
            }
        }
        return resultImage;
    }

    private Image<Bgr, byte> InverseTransformBilinear(Image<Bgr, byte> previousImage, double dx, double dy, double sx, double sy, double kx, double ky, double angleDeg) {
        int currentWidth = previousImage.Width;
        int currentHeight = previousImage.Height;
        double angleRad = angleDeg * Math.PI / 180.0;
        double cosA = Math.Cos(-angleRad);
        double sinA = Math.Sin(-angleRad);
        double centerX = currentWidth / 2.0;
        double centerY = currentHeight / 2.0;
        Image<Bgr, byte> resultImage = new Image<Bgr, byte>(currentWidth, currentHeight);
        for (int yOut = 0; yOut < currentHeight; yOut++) {
            for (int xOut = 0; xOut < currentWidth; xOut++) {
                double x = xOut;
                double y = yOut;
                double rx = x - centerX;
                double ry = y - centerY;
                x = rx * cosA + ry * sinA + centerX;
                y = -rx * sinA + ry * cosA + centerY;
                double xAfterSkew = x - y * kx;
                double yAfterSkew = y - x * ky;
                x = xAfterSkew;
                y = yAfterSkew;
                x /= sx;
                y /= sy;
                x -= dx;
                y -= dy;
                resultImage[yOut, xOut] = BilinearSample(previousImage, x, y, currentWidth, currentHeight);
            }
        }
        return resultImage;
    }

    private Bgr BilinearSample(Image<Bgr, byte> image, double x, double y, int width, int height) {
        int x1 = (int)Math.Floor(x);
        int y1 = (int)Math.Floor(y);
        int x2 = x1 + 1;
        int y2 = y1 + 1;
        if (x1 < 0 || y1 < 0 || x2 >= width || y2 >= height) {
            if (x1 < 0 || x1 >= width || y1 < 0 || y1 >= height) {
                return new Bgr(0, 0, 0);
            }
            int cx = Math.Min(Math.Max((int)Math.Round(x), 0), width - 1);
            int cy = Math.Min(Math.Max((int)Math.Round(y), 0), height - 1);
            return image[cy, cx];
        }
        double dxW = x - x1;
        double dyW = y - y1;
        Bgr q11 = image[y1, x1];
        Bgr q21 = image[y1, x2];
        Bgr q12 = image[y2, x1];
        Bgr q22 = image[y2, x2];
        double r1B = q11.Blue * (1 - dxW) + q21.Blue * dxW;
        double r1G = q11.Green * (1 - dxW) + q21.Green * dxW;
        double r1R = q11.Red * (1 - dxW) + q21.Red * dxW;
        double r2B = q12.Blue * (1 - dxW) + q22.Blue * dxW;
        double r2G = q12.Green * (1 - dxW) + q22.Green * dxW;
        double r2R = q12.Red * (1 - dxW) + q22.Red * dxW;
        double finalB = r1B * (1 - dyW) + r2B * dyW;
        double finalG = r1G * (1 - dyW) + r2G * dyW;
        double finalR = r1R * (1 - dyW) + r2R * dyW;
        return new Bgr(
            Math.Min(255, Math.Max(0, finalB)),
            Math.Min(255, Math.Max(0, finalG)),
            Math.Min(255, Math.Max(0, finalR))
        );
    }

    private Image<Bgr, byte> ApplyWaveEffect(Image<Bgr, byte> previousImage, double amplitude, double frequency) {
        int width = previousImage.Width;
        int height = previousImage.Height;
        Image<Bgr, byte> resultImage = new Image<Bgr, byte>(width, height);
        for (int yOut = 0; yOut < height; yOut++) {
            for (int xOut = 0; xOut < width; xOut++) {
                double srcX = xOut + amplitude * Math.Sin(yOut * frequency);
                double srcY = yOut;
                int ix = (int)Math.Round(srcX);
                int iy = (int)Math.Round(srcY);
                if (ix >= 0 && ix < width && iy >= 0 && iy < height) {
                    resultImage[yOut, xOut] = previousImage[iy, ix];
                }
                else {
                    resultImage[yOut, xOut] = new Bgr(0, 0, 0);
                }
            }
        }
        return resultImage;
    }

    private Image<Bgr, byte> ApplyGlassEffect(Image<Bgr, byte> previousImage, double amplitude, double frequency) {
        int width = previousImage.Width;
        int height = previousImage.Height;
        Image<Bgr, byte> resultImage = new Image<Bgr, byte>(width, height);
        for (int yOut = 0; yOut < height; yOut++) {
            for (int xOut = 0; xOut < width; xOut++) {
                double srcX = xOut + amplitude * Math.Sin(yOut * frequency);
                double srcY = yOut + amplitude * Math.Sin(xOut * frequency);
                int ix = (int)Math.Round(srcX);
                int iy = (int)Math.Round(srcY);
                if (ix >= 0 && ix < width && iy >= 0 && iy < height) {
                    resultImage[yOut, xOut] = previousImage[iy, ix];
                }
                else {
                    resultImage[yOut, xOut] = new Bgr(0, 0, 0);
                }
            }
        }
        return resultImage;
    }
    
    private Image<Gray, byte> ApplyConvolution(Image<Gray, byte> input, double[,] kernel) {
        int kernelSize = kernel.GetLength(0);
        int kernelRadius = kernelSize / 2;
        Image<Gray, byte> output = new Image<Gray, byte>(input.Size);
        for (int y = kernelRadius; y < input.Height - kernelRadius; y++) {
            for (int x = kernelRadius; x < input.Width - kernelRadius; x++) {
                double sum = 0;
                for (int ky = -kernelRadius; ky <= kernelRadius; ky++) {
                    for (int kx = -kernelRadius; kx <= kernelRadius; kx++) {
                        byte neighborPixel = input.Data[y + ky, x + kx, 0];
                        double kernelValue = kernel[ky + kernelRadius, kx + kernelRadius];
                        sum += neighborPixel * kernelValue;
                    }
                }
                output.Data[y, x, 0] = (byte)Math.Max(0, Math.Min(255, sum));
            }
        }
        return output;
    }
    
    private Image<Bgr, byte> ApplyConvolution(Image<Bgr, byte> input, double[,] kernel) {
        int kernelSize = kernel.GetLength(0);
        int kernelRadius = kernelSize / 2;
        Image<Bgr, byte> output = new Image<Bgr, byte>(input.Size);
        for (int y = kernelRadius; y < input.Height - kernelRadius; y++) {
            for (int x = kernelRadius; x < input.Width - kernelRadius; x++) {
                double sumBlue = 0, sumGreen = 0, sumRed = 0;
                for (int ky = -kernelRadius; ky <= kernelRadius; ky++) {
                    for (int kx = -kernelRadius; kx <= kernelRadius; kx++) {
                        byte neighborBlue = input.Data[y + ky, x + kx, 0];
                        byte neighborGreen = input.Data[y + ky, x + kx, 1];
                        byte neighborRed = input.Data[y + ky, x + kx, 2];
                        double kernelValue = kernel[ky + kernelRadius, kx + kernelRadius];
                        sumBlue += neighborBlue * kernelValue;
                        sumGreen += neighborGreen * kernelValue;
                        sumRed += neighborRed * kernelValue;
                    }
                }
                output.Data[y, x, 0] = (byte)Math.Max(0, Math.Min(255, sumBlue));
                output.Data[y, x, 1] = (byte)Math.Max(0, Math.Min(255, sumGreen));
                output.Data[y, x, 2] = (byte)Math.Max(0, Math.Min(255, sumRed));
            }
        }
        return output;
    }
    
    private Image<Bgr, byte> ApplyCustomKernelGray(Image<Bgr, byte> input, double[,] kernel) {
        Image<Gray, byte> grayImage = ConvertToGray(input);
        Image<Gray, byte> result = ApplyConvolution(grayImage, kernel);
        return GrayToBgr(result);
    }
    
    private Image<Bgr, byte> ApplyCustomKernelColor(Image<Bgr, byte> input, double[,] kernel) {
        return ApplyConvolution(input, kernel);
    }
    
    private Image<Bgr, byte> ApplyBoxBlurGray(Image<Bgr, byte> input) {
        double[,] kernel = {
            { 1.0 / 9, 1.0 / 9, 1.0 / 9 },
            { 1.0 / 9, 1.0 / 9, 1.0 / 9 },
            { 1.0 / 9, 1.0 / 9, 1.0 / 9 }
        };
        Image<Gray, byte> grayImage = ConvertToGray(input);
        Image<Gray, byte> result = ApplyConvolution(grayImage, kernel);
        return GrayToBgr(result);
    }
    
    private Image<Bgr, byte> ApplyBoxBlurColor(Image<Bgr, byte> input) {
        double[,] kernel = {
            { 1.0 / 9, 1.0 / 9, 1.0 / 9 },
            { 1.0 / 9, 1.0 / 9, 1.0 / 9 },
            { 1.0 / 9, 1.0 / 9, 1.0 / 9 }
        };
        return ApplyConvolution(input, kernel);
    }
    
    private Image<Bgr, byte> ApplyGaussianBlurGray(Image<Bgr, byte> input) {
        double[,] kernel = {
            { 1.0 / 16, 2.0 / 16, 1.0 / 16 },
            { 2.0 / 16, 4.0 / 16, 2.0 / 16 },
            { 1.0 / 16, 2.0 / 16, 1.0 / 16 }
        };
        Image<Gray, byte> grayImage = ConvertToGray(input);
        Image<Gray, byte> result = ApplyConvolution(grayImage, kernel);
        return GrayToBgr(result);
    }
    
    private Image<Bgr, byte> ApplyGaussianBlurColor(Image<Bgr, byte> input) {
        double[,] kernel = {
            { 1.0 / 16, 2.0 / 16, 1.0 / 16 },
            { 2.0 / 16, 4.0 / 16, 2.0 / 16 },
            { 1.0 / 16, 2.0 / 16, 1.0 / 16 }
        };
        return ApplyConvolution(input, kernel);
    }
    
    private Image<Bgr, byte> ApplySharpenGray(Image<Bgr, byte> input) {
        double[,] kernel = {
            { -1, -1, -1 },
            { -1, 9, -1 },
            { -1, -1, -1 }
        };
        Image<Gray, byte> grayImage = ConvertToGray(input);
        Image<Gray, byte> result = ApplyConvolution(grayImage, kernel);
        return GrayToBgr(result);
    }
    
    private Image<Bgr, byte> ApplySharpenColor(Image<Bgr, byte> input) {
        double[,] kernel = {
            { -1, -1, -1 },
            { -1, 9, -1 },
            { -1, -1, -1 }
        };
        return ApplyConvolution(input, kernel);
    }
    
    private Image<Bgr, byte> ApplyMedianFilterGray(Image<Bgr, byte> input, int windowSize = 3) {
        Image<Gray, byte> grayImage = ConvertToGray(input);
        int radius = windowSize / 2;
        Image<Gray, byte> output = new Image<Gray, byte>(grayImage.Size);
        int windowArea = windowSize * windowSize;
        for (int y = radius; y < grayImage.Height - radius; y++) {
            for (int x = radius; x < grayImage.Width - radius; x++) {
                byte[] neighbors = new byte[windowArea];
                int index = 0;
                for (int ky = -radius; ky <= radius; ky++) {
                    for (int kx = -radius; kx <= radius; kx++) {
                        neighbors[index++] = grayImage.Data[y + ky, x + kx, 0];
                    }
                }
                Array.Sort(neighbors);
                output.Data[y, x, 0] = neighbors[windowArea / 2];
            }
        }
        return GrayToBgr(output);
    }
    
    private Image<Gray, float> ApplyConvolutionForSobel(Image<Gray, byte> input, double[,] kernel) {
        int kernelSize = kernel.GetLength(0);
        int kernelRadius = kernelSize / 2;
        Image<Gray, float> output = new Image<Gray, float>(input.Size);
        for (int y = kernelRadius; y < input.Height - kernelRadius; y++) {
            for (int x = kernelRadius; x < input.Width - kernelRadius; x++) {
                double sum = 0;
                for (int ky = -kernelRadius; ky <= kernelRadius; ky++) {
                    for (int kx = -kernelRadius; kx <= kernelRadius; kx++) {
                        byte neighborPixel = input.Data[y + ky, x + kx, 0];
                        double kernelValue = kernel[ky + kernelRadius, kx + kernelRadius];
                        sum += neighborPixel * kernelValue;
                    }
                }
                output.Data[y, x, 0] = (float)sum;
            }
        }
        return output;
    }
    
    private Image<Gray, byte> NormalizeFloatImage(Image<Gray, float> floatImage) {
        double maxVal = 0;
        for (int y = 0; y < floatImage.Height; y++) {
            for (int x = 0; x < floatImage.Width; x++) {
                if (floatImage.Data[y, x, 0] > maxVal) {
                    maxVal = floatImage.Data[y, x, 0];
                }
            }
        }
        if (maxVal == 0) {
            maxVal = 1;
        }
        Image<Gray, byte> normalizedImage = floatImage.ConvertScale<byte>(255.0 / maxVal, 0);
        return normalizedImage;
    }
    
    private Image<Bgr, byte> ApplySobelHorizontal(Image<Bgr, byte> input) {
        double[,] kernelGy = {
            { -1, -2, -1 },
            { 0, 0, 0 },
            { 1, 2, 1 }
        };
        Image<Gray, byte> grayImage = ConvertToGray(input);
        Image<Gray, float> gy = ApplyConvolutionForSobel(grayImage, kernelGy);
        Image<Gray, float> g = new Image<Gray, float>(grayImage.Size);
        for (int y = 0; y < g.Height; y++) {
            for (int x = 0; x < g.Width; x++) {
                g.Data[y, x, 0] = Math.Abs(gy.Data[y, x, 0]);
            }
        }
        Image<Gray, byte> normalized = NormalizeFloatImage(g);
        return GrayToBgr(normalized);
    }
    
    private Image<Bgr, byte> ApplySobelVertical(Image<Bgr, byte> input) {
        double[,] kernelGx = {
            { -1, 0, 1 },
            { -2, 0, 2 },
            { -1, 0, 1 }
        };
        Image<Gray, byte> grayImage = ConvertToGray(input);
        Image<Gray, float> gx = ApplyConvolutionForSobel(grayImage, kernelGx);
        Image<Gray, float> g = new Image<Gray, float>(grayImage.Size);
        for (int y = 0; y < g.Height; y++) {
            for (int x = 0; x < g.Width; x++) {
                g.Data[y, x, 0] = Math.Abs(gx.Data[y, x, 0]);
            }
        }
        Image<Gray, byte> normalized = NormalizeFloatImage(g);
        return GrayToBgr(normalized);
    }
    
    private Image<Bgr, byte> ApplySobelCombined(Image<Bgr, byte> input) {
        double[,] kernelGx = {
            { -1, 0, 1 },
            { -2, 0, 2 },
            { -1, 0, 1 }
        };
        double[,] kernelGy = {
            { -1, -2, -1 },
            { 0, 0, 0 },
            { 1, 2, 1 }
        };
        Image<Gray, byte> grayImage = ConvertToGray(input);
        Image<Gray, float> gx = ApplyConvolutionForSobel(grayImage, kernelGx);
        Image<Gray, float> gy = ApplyConvolutionForSobel(grayImage, kernelGy);
        Image<Gray, float> g = new Image<Gray, float>(grayImage.Size);
        for (int y = 0; y < g.Height; y++) {
            for (int x = 0; x < g.Width; x++) {
                double gxVal = gx.Data[y, x, 0];
                double gyVal = gy.Data[y, x, 0];
                g.Data[y, x, 0] = (float)Math.Sqrt(gxVal * gxVal + gyVal * gyVal);
            }
        }
        Image<Gray, byte> normalized = NormalizeFloatImage(g);
        return GrayToBgr(normalized);
    }

    #endregion
}
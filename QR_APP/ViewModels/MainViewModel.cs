using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using QR_APP.DataBase;
using QR_APP.Model;
using QRCoder;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Input;

namespace QR_APP.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        [Reactive] public UserControl UserView { get; set; }
        [Reactive] public ICommand Login { get; set; }
        [Reactive] public ICommand CaptchaVerified { get; set; }
        [Reactive] public ICommand OpenExpander { get; set; }
        [Reactive] public ICommand AddProduct { get; set; }
        [Reactive] public ICommand DeleteProduct { get; set; }
        [Reactive] public ICommand ReProduct { get; set; }
        [Reactive] public ICommand Exit { get; set; }
        [Reactive] public ICommand ReCaptcha { get; set; }
        [Reactive] public ICommand ToCart { get; set; }
        [Reactive] public ICommand ToBack { get; set; }
        [Reactive] public string LoginInput { get; set; }
        [Reactive] public string NoElements { get; set; } = string.Empty;
        [Reactive] public string NameProduct { get; set; }
        [Reactive] public string DescriptionProduct { get; set; }
        [Reactive] public int PriceProduct { get; set; }
        [Reactive] public int CostProduct { get; set; }
        [Reactive] public int Num { get; set; } = 0;
        [Reactive] public string CaptchaCode { get; set; }
        [Reactive] public string CaptchaInput { get; set; }
        [Reactive] public string ErrorText { get; set; }
        [Reactive] public Prod SelItem { get; set; }
        [Reactive] public bool CaptchaVisible { get; set; } = false;
        [Reactive] public bool IsDarkMode { get; set; }
        [Reactive] public bool LoginEnebled { get; set; } = true;
        [Reactive] public bool Open { get; set; } = false;

        [Reactive] public IBrush ErrorData { get; set; } = new SolidColorBrush(Colors.Black);
        [Reactive] public string PasswordInput { get; set; }
        [Reactive] public ObservableCollection<Prod> ListProducts { get; set; }
        [Reactive] public ObservableCollection<Prod> CartList { get; set; }
        [Reactive] public ObservableCollection<Users> ListUser { get; set; }

        [Reactive] public Bitmap QrImage1 { get; set; }
        [Reactive] public Bitmap QrImage2 { get; set; }

        public int Attempt = 3;
        public MainViewModel()
        {
            this.WhenAnyValue(x => x.IsDarkMode).Subscribe(x =>
            {
                if (IsDarkMode == true)
                {
                    Application.Current.RequestedThemeVariant = ThemeVariant.Dark;
                    Debug.WriteLine($"ON {IsDarkMode}");
                }
                else
                {
                    Application.Current.RequestedThemeVariant = ThemeVariant.Light;
                    Debug.WriteLine($"OFF {IsDarkMode}");
                }
            });

            Exit = ReactiveCommand.Create(() =>
            {
                UserView = new LogView();
            });

            ReCaptcha = ReactiveCommand.Create(() =>
            {
                GenerateCaptcha();
            });

            OpenExpander = ReactiveCommand.Create(() =>
            {
                Open = !Open;
            });

            ToCart = ReactiveCommand.Create(() =>
            {
                UserView = new CartView();
            });

            ToBack = ReactiveCommand.Create(() =>
            {
                UserView = new ProductsView();
            });

            this.WhenAnyValue(x => x.SelItem).Subscribe(x =>
            {
                if (SelItem != null)
                {
                    using (AppBase db = new AppBase())
                    {
                        NameProduct = SelItem.Name; DescriptionProduct = SelItem.Description; PriceProduct = SelItem.Price; CostProduct = SelItem.Cost;
                    }
                }
            });

            CreateQR();

            ErrorData = Brushes.Black;

            UserView = new LogView();

            try
            {
                using (AppBase db = new AppBase())
                {
                    ListProducts = new ObservableCollection<Prod>(db.Prod.ToList());
                    ListUser = new ObservableCollection<Users>(db.Users.ToList());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ОШИБКА!!!:{ex} ");
            }

            Login = ReactiveCommand.Create(() =>
            {
                try
                {
                    var user = ListUser.FirstOrDefault(u => u?.Username == LoginInput && u?.Password == PasswordInput);


                    if (user != null)
                    {
                        ErrorData = Brushes.Black;
                        UserView = new ProductsView();
                        LoginInput = String.Empty;
                        PasswordInput = String.Empty;

                    }
                    else
                    {
                        GenerateCaptcha();
                        CaptchaVisible = true;
                        ErrorText = "Неверный логин или пароль попробуйте ещё раз";
                        ErrorData = Brushes.Red;
                        LoginEnebled = false;
                        LoginInput = String.Empty;
                        PasswordInput = String.Empty;
                    }


                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
            });

            CaptchaVerified = ReactiveCommand.Create(() =>
            {
                Verified(CaptchaInput);
            });

            AddProduct = ReactiveCommand.Create(() =>
            {
                if (NameProduct == null || DescriptionProduct == null || PriceProduct == 0 || CostProduct == 0)
                {
                    ErrorData = Brushes.Red;
                    NoElements = "Заполните все поля";
                }
                else
                {
                    using (AppBase db = new AppBase())
                    {
                        var product = new Prod { Name = NameProduct, Description = DescriptionProduct, Price = PriceProduct, Cost = CostProduct };
                        db.Prod.Add(product);
                        db.SaveChanges();
                        ListProducts = new ObservableCollection<Prod>(db.Prod.ToList());
                        ErrorData = Brushes.Black;
                    }

                }
            });

            DeleteProduct = ReactiveCommand.Create(() =>
            {


                using (AppBase db = new AppBase())
                {

                    var prod = db.Prod.Find(SelItem.Id);
                    db.Prod.Remove(prod);
                    db.SaveChanges();
                    ListProducts = new ObservableCollection<Prod>(db.Prod.ToList());

                }


            });

            ReProduct = ReactiveCommand.Create(() =>
            {
                using (AppBase db = new AppBase())
                {
                    var prod = db.Prod.Find(SelItem.Id);
                    prod.Name = NameProduct; prod.Description = DescriptionProduct; prod.Price = PriceProduct; prod.Cost = CostProduct;
                    db.SaveChanges();
                    ListProducts = new ObservableCollection<Prod>(db.Prod.ToList());
                    ErrorData = Brushes.Black;
                }

            });


        }
        public void Verified(string result_captcha)
        {

            if (result_captcha == CaptchaCode)
            {
                ErrorText = "Каптча пройдена";
                LoginEnebled = true;
                ErrorData = Brushes.Black;
            }
            else
            {
                Attempt--;
                ErrorText = $"Попробуйте ещё раз количество попыток: {Attempt}";

                if (Attempt == 0)
                {
                    ErrorText = "Вход заблокирован";
                    LoginEnebled = false;
                }
            }
        }
        private void GenerateCaptcha()
        {
            var random = new Random();
            CaptchaCode = random.Next(1000, 9999).ToString();
        }

        public void CreateQR()
        {
            var reference = new PayloadGenerator.Url("https://github.com/Doomr40068/CYBERIA");
            var reference2 = new PayloadGenerator.Url("https://avatars.mds.yandex.net/i?id=97f14e914e0f9fcdc8752882895ef0e0_l-12845769-images-thumbs&n=13");
            using var qrCodeData = QRCodeGenerator.GenerateQrCode(reference);
            using var qrCodeData2 = QRCodeGenerator.GenerateQrCode(reference2, QRCodeGenerator.ECCLevel.H);
            using var pngRenderer = new PngByteQRCode(qrCodeData);
            using var pngRenderer2 = new PngByteQRCode(qrCodeData2);
            byte[] qrCodeImage = pngRenderer.GetGraphic(20);
            QrImage1 = ByteQR(qrCodeImage);
            byte[] qrCodeImage2 = pngRenderer2.GetGraphic(20);
            QrImage2 = ByteQR(qrCodeImage2);
        }

        private Bitmap ByteQR(byte[] code)
        {
            using (var stream = new MemoryStream(code))
            {
                return new Bitmap(stream);
            }
        }
    }
}

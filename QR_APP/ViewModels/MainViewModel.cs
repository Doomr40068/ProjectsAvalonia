
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using QR_APP.DataBase;
using QR_APP.Model;
using QR_APP.Views;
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
        [Reactive] public string LoginInput { get; set; }
        [Reactive] public string CaptchaCode { get; set; }
        [Reactive] public string CaptchaInput { get; set; }
        [Reactive] public string ErrorText { get; set; }
        [Reactive] public bool CaptchaVisible { get; set; } = false;
        [Reactive] public bool LoginEnebled { get; set; } = true;
        [Reactive] public IBrush ErrorData { get; set; } = new SolidColorBrush(Colors.Black);
        [Reactive] public string PasswordInput { get; set; }
        [Reactive] public ObservableCollection<Prod> ListProducts { get; set; }
        [Reactive] public ObservableCollection<Users> ListUser { get; set; }

        [Reactive] public Bitmap QrImage1 { get; set; }
        [Reactive] public Bitmap QrImage2 { get; set; }

        public int Attempt = 3;
        public MainViewModel()
        {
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

                for(int i=0; i<ListProducts.Count; i++)
                {
                    Debug.WriteLine(ListProducts[i].Name);
                }
                for (int i = 0; i < ListUser.Count; i++)
                {
                    Debug.WriteLine(ListUser[i].Username);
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

                    }
                    else
                    {
                        GenerateCaptcha();
                        CaptchaVisible = true;
                        ErrorText = "Неверный логин или пароль попробуйте ещё раз";
                        ErrorData = Brushes.Red;
                        LoginEnebled = false;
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


        }
        public void Verified(string result_captcha)
        {

            if (result_captcha == CaptchaCode)
            {
                ErrorText = "Каптча пройдена";
                LoginEnebled = true;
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
            using(var stream =  new MemoryStream(code))
            {
                return new Bitmap(stream);
            }
        }
    }
}
